# Giao thức mạng Pentagon Launcher

Tài liệu mô tả định dạng gói tin và vòng đời kết nối của Pentagon Launcher tại bản `c4f356a`, gồm launcher WinForms, backend .NET và dedicated server Godot của Ultimate Tic-Tac-Toe và CrossFire.

## 1. Các kênh giao tiếp

| Kênh | Giao thức | Cổng mặc định trên host | Dữ liệu |
| --- | --- | --- | --- |
| Launcher ↔ backend | TCP, frame nhị phân | `12345/TCP` | Tài khoản, OTP, lobby, chat và bảng xếp hạng |
| Backend ↔ Tic-Tac-Toe Server | TCP loopback, JSON trong frame nhị phân | `12346/TCP` | Chuẩn bị trận, trả kết quả và đóng phiên |
| Backend ↔ CrossFire Server | TCP loopback, JSON trong frame nhị phân | `12347/TCP` | Chuẩn bị trận, trả kết quả và đóng phiên |
| Tic-Tac-Toe Client ↔ Tic-Tac-Toe Server | Godot RPC qua ENet/UDP | `7777/UDP` | Bàn cờ, đồng hồ, kết quả ván và chơi lại |
| CrossFire Client ↔ CrossFire Server | Godot RPC qua ENet/UDP | `7778/UDP` | Input, snapshot, phát bắn, trạng thái trận và chơi lại |

Các cổng công khai của Playit.gg có thể khác cổng trên máy host. Backend lắng nghe kết nối launcher và giữ hai kênh điều khiển game trên `127.0.0.1`. Sau khi mở game, game client gửi dữ liệu gameplay trực tiếp tới dedicated server.

## 2. Định dạng frame TCP

```text
Offset   0                         4                  6
         +-------------------------+------------------+------------------+
         | totalLength : i32       | opcode : u16     | payload          |
         +-------------------------+------------------+------------------+
                      4 byte                2 byte       totalLength - 6
```

- Header dài đúng **6 byte**. `totalLength` tính cả header và payload, từ **6** đến **65.536 byte**.
- Các số nhiều byte dùng **little-endian**.
- TCP truyền luồng byte. `PacketStreamReader` gom đủ header và payload cho từng frame. EOF trước byte đầu là kết nối đã đóng. EOF giữa frame là dữ liệu bị cắt.
- Bộ đọc đặt thời hạn **10 giây** cho phần còn lại của frame sau khi nhận byte đầu. Serializer đọc đúng thứ tự trường, kiểm tra opcode và từ chối byte dư ngoài các trường tùy chọn được khai báo.

### Kiểu dữ liệu

| Ký hiệu | Biểu diễn trên đường truyền |
| --- | --- |
| `u8` | 1 byte không dấu |
| `bool` | 1 byte, `00` là false và `01` là true |
| `u16` | 2 byte không dấu |
| `i32` | 4 byte có dấu |
| `str` | `byteLength:u16` theo sau bởi đúng `byteLength` byte UTF-8. Chuỗi rỗng dùng `00 00`. |
| `∅` | Payload rỗng |

Giới hạn đọc của các trường chuỗi thường dùng, tính theo **byte UTF-8**.

| Trường | Số byte tối đa |
| --- | ---: |
| Username | 80 |
| Email | 1.024 |
| Mật khẩu | 512 |
| Chuỗi mã OTP | 24 |
| Thông báo kết quả hoặc lỗi | 2.048 |
| Tin nhắn lobby | 500 |
| Match ID, host và vé trong `GameReady` | Lần lượt 64, 255 và 128 |
| Tên game trong một mục leaderboard | 80 |

Kiểm tra nghiệp vụ áp dụng thêm quy tắc riêng. Ví dụ, mã OTP được xác minh phải có đúng 6 chữ số ASCII.

### Ví dụ frame hợp lệ

```text
S2C_Ping (2000)           06 00 00 00  D0 07
C2S_Pong (1000)           06 00 00 00  E8 03
C2S_LobbyChat (1104, Hi)  0A 00 00 00  50 04  02 00 48 69
```

Ở ví dụ chat, `02 00` là độ dài chuỗi theo byte và `48 69` là UTF-8 của `Hi`.

## 3. Launcher ↔ backend

Trong phần này, **C → S** là launcher gửi backend và **S → C** là backend gửi launcher. Các trường được liệt kê theo đúng thứ tự ghi vào payload.

### Kết nối, tài khoản và OTP

| Mã | Hướng | Tên opcode | Payload |
| ---: | --- | --- | --- |
| 1000 | C → S | `C2S_Pong` | `∅` |
| 2000 | S → C | `S2C_Ping` | `∅` |
| 1001 | C → S | `C2S_LoginRequest` | `username:str, password:str` |
| 2001 | S → C | `S2C_LoginResult` | `success:bool, message:str, userId:i32, username:str` |
| 1002 | C → S | `C2S_RegisterRequest` | `username:str, email:str, password:str` |
| 2002 | S → C | `S2C_RegisterResult` | `success:bool, message:str` |
| 1003 | C → S | `C2S_ForgotPasswordRequest` | `email:str` |
| 2003 | S → C | `S2C_ForgotPasswordResult` | `success:bool, message:str` |
| 1004 | C → S | `C2S_ResetPasswordRequest` | `email:str, newPassword:str` |
| 2004 | S → C | `S2C_ResetPasswordResult` | `success:bool, message:str` |
| 1005 | C → S | `C2S_RegisterOTPRequest` | `purpose:u8, email:str` |
| 2005 | S → C | `S2C_RegisterOTPResult` | `success:bool, message:str` |
| 1006 | C → S | `C2S_RegisterOTPVerificationRequest` | `email:str, otpCode:str, purpose:u8` |
| 2006 | S → C | `S2C_RegisterOTPVerificationResult` | `success:bool, message:str` |
| 1007 | C → S | `C2S_ResetPassOTPVerificationRequest` | `email:str, otpCode:str, purpose:u8` |
| 2007 | S → C | `S2C_ResetPassOTPVerificationResult` | `success:bool, message:str` |
| 9000 | S → C | `S2C_ErrorResponse` | `success:bool, message:str` |

- **Đăng nhập:** backend gắn danh tính vào kết nối TCP. Khi tài khoản còn phiên hoạt động, lượt đăng nhập mới bị từ chối. Đăng xuất đóng kết nối và backend dọn phiên cùng trạng thái lobby.
- **Đăng ký:** `1005 → 2005` cấp mã, `1006 → 2006` xác minh mã, `1002 → 2002` tạo tài khoản. `purpose = 1`.
- **Đặt lại mật khẩu:** `1003 → 2003` cấp mã, `1007 → 2007` xác minh mã, `1004 → 2004` đổi mật khẩu. `purpose = 2`. Mã OTP đi trong bước xác minh. Backend kiểm tra quyền đã lưu cho email trên cùng kết nối khi xử lý đăng ký hoặc đổi mật khẩu.
- `2001` luôn mang đủ bốn trường, kể cả khi `success = false`.
- Backend gửi Ping mỗi **15 giây**. Vòng đọc launcher tự trả Pong và tiếp tục nhận phản hồi nghiệp vụ.

### Lobby và khởi chạy game

| Mã | Hướng | Tên opcode | Payload |
| ---: | --- | --- | --- |
| 1101 | C → S | `C2S_JoinLobbyRequest` | `lobbyId:i32` |
| 1102 | C → S | `C2S_LeaveLobbyRequest` | `∅` |
| 1103 | C → S | `C2S_SetReadyStateRequest` | `isReady:bool` |
| 1104 | C → S | `C2S_LobbyChat` | `message:str` |
| 1105 | C → S | `C2S_CreateLobbyRequest` | `[gameId:u8]` |
| 1106 | C → S | `C2S_QuickPlayRequest` | `[gameId:u8]` |
| 2101 | S → C | `S2C_JoinLobbyResponse` | `success:bool, lobbyId:i32, playerCount:i32, message:str, localSlot:u8, [gameId:u8]` |
| 2102 | S → C | `S2C_LobbyStateUpdate` | `lobbyId:i32, playerCount:i32, playerSlot:u8, isReady:bool, username:str` |
| 2103 | S → C | `S2C_LobbyChat` | `username:str, message:str` |
| 2104 | S → C | `S2C_GameReady` | `lobbyId:i32, matchId:str, host:str, port:i32, ticket:str, [gameId:u8]` |

- Trường trong `[ ]` là tùy chọn. `gameId = 0` là Ultimate Tic-Tac-Toe, `gameId = 1` là CrossFire. Serializer bỏ trường khi ghi Tic-Tac-Toe và mặc định về Tic-Tac-Toe khi đọc payload thiếu trường đó.
- `2101` là phản hồi dùng chung cho các thao tác lobby `1101–1106`. `localSlot` là `0` hoặc `1` trong phòng, và có giá trị `255` khi phản hồi không gắn với phòng.
- `2102`, `2103` và `2104` là gói push. Backend phát `2102` riêng cho từng slot, dùng username rỗng cho slot trống. Client cần xử lý push xen giữa yêu cầu và phản hồi.
- Chơi nhanh tìm phòng cùng game còn một chỗ và chưa bắt đầu. Nếu chưa có phòng phù hợp, backend tạo phòng mới. Khi hai thành viên đều Ready, backend gửi `prepare` cho dedicated server rồi mới phát `2104` với vé riêng cho từng người.
- Nếu bước chuẩn bị trận thất bại, backend xóa Ready, phát thông báo hệ thống qua chat và cập nhật trạng thái phòng.

### Bảng xếp hạng

| Mã | Hướng | Tên opcode | Payload |
| ---: | --- | --- | --- |
| 1201 | C → S | `C2S_LeaderboardRequest` | `[gameId:u8]` |
| 2201 | S → C | `S2C_LeaderboardResponse` | `count:u8`, theo sau bởi `count` phần tử |

Mỗi phần tử có cấu trúc `username:str, game:str, wins:i32, losses:i32`. `count` nằm trong khoảng `0–10`. `count = 0` biểu thị bảng rỗng. Cả hai thao tác lobby và truy vấn bảng xếp hạng yêu cầu kết nối đã đăng nhập.

Backend tính tỷ lệ theo `wins / (wins + losses)`, rồi sắp xếp theo thời điểm chơi gần nhất giảm dần và `userId` tăng dần. Trận hòa có thể cập nhật mốc chơi gần nhất. Trận hòa và trận hủy đều không cộng thắng hoặc thua.

### Phản hồi, timeout và giới hạn

Launcher xếp hàng để mỗi kết nối chỉ có **một yêu cầu đang chờ phản hồi**. Frame hiện tại không có request ID. Ping và gói push được vòng đọc phân luồng trước khi chuyển phản hồi cho yêu cầu đang chờ.

| Thao tác | Giá trị hiện tại |
| --- | --- |
| Thử kết nối TCP đến từng địa chỉ | 5 giây |
| Chờ phản hồi thông thường | 10 giây |
| Chờ phản hồi yêu cầu gửi OTP `1003` hoặc `1005` | 45 giây |
| Tổng packet vào backend | 60 packet/giây/kết nối |
| Đăng nhập | 30 lần/phút/IP và 5 lần/phút/cặp IP–username |
| Yêu cầu gửi OTP | 5 lần/phút/IP và 1 lần/phút/cặp email–mục đích |
| Xác minh OTP | 30 lần/phút/IP. OTP bị vô hiệu sau 5 lần nhập sai. |
| Chat, bảng xếp hạng, thao tác tạo/vào/chơi nhanh/Ready | 5 lần trong 5 giây/kết nối cho từng nhóm hạn mức |

Lỗi nghiệp vụ có thể đi trong phản hồi riêng với `success = false`. Lỗi chung hoặc vượt hạn mức thao tác có thể dùng `9000`. Với lỗi giao thức, backend cố gửi thông báo rồi đóng kết nối. Khi hết thời hạn chờ phản hồi, launcher đóng kết nối vì kết quả thao tác có thể chưa xác định.

## 4. Backend ↔ dedicated server

Dedicated server chủ động mở TCP loopback đến backend và gửi `hello`. Kênh dùng chung header 6 byte, opcode **3000** và payload là **một `str` chứa JSON UTF-8**. JSON dài tối đa **16.000 byte**, nên frame dài tối đa **16.008 byte**. Phiên bản handshake hiện tại là **2**.

| `type` | Hướng | Trường JSON ngoài `type` | Ý nghĩa |
| --- | --- | --- | --- |
| `hello` | Game server → backend | `version: 2`, `matches: string[]` | Đăng ký kết nối và khai báo các phiên còn giữ |
| `hello_ok` | Backend → game server | `matches: string[]` | Xác nhận và đồng bộ danh sách phiên còn hợp lệ |
| `prepare` | Backend → game server | `match: string`, `tickets: string[2]`, `users: int[2]` | Tạo phiên. Vé và user ID ghép cặp theo cùng chỉ số. |
| `prepared` | Game server → backend | `match: string` | Phiên đã sẵn sàng nhận người chơi |
| `rejected` | Game server → backend | `match: string` | Game server từ chối chuẩn bị phiên |
| `cancel` | Backend → game server | `match: string` | Hủy phiên chuẩn bị thất bại hoặc hết hạn chờ |
| `result` | Game server → backend | `match: string`, `round: int`, `winner: int`, `result: string`, `reason: string` | Ghi nhận kết quả ván Tic-Tac-Toe hoặc series CrossFire |
| `result_ack` | Backend → game server | `match: string`, `round: int` | Xác nhận sau khi thao tác lưu kết quả thành công |
| `ended` | Game server → backend | `match: string` | Đóng phiên game và cho phép backend mở lại trạng thái Ready của lobby |

Backend chờ `prepared` tối đa **8 giây** sau khi gửi lệnh chuẩn bị. Hai game server giữ cửa sổ vào trận khoảng **30 giây**. Khi game server kết nối lại kênh điều khiển, `hello` và `hello_ok` đối chiếu các phiên hai bên còn giữ.

`match` là ID chuỗi do backend tạo. `round` là số ván hoặc số series đã thi đấu trong phiên. `winner` là **UserId**, dùng `0` khi không có người thắng. Các giá trị `result` được backend chấp nhận là `Win`, `Draw` và `Aborted`. Game server giữ kết quả chưa có ACK để gửi lại. Backend chống ghi trùng bằng khóa ghép `(match_id, round_number)` trong bảng kết quả của từng game.

## 5. Khởi chạy game và fallback LAN

1. Launcher kết nối TCP theo `serverHost` và `serverPort` trong `launcher.json`. Khi kết nối thất bại hoặc hết thời hạn, launcher thử `backend.host` và `backend.port` trong `lan.json` nếu đã cấu hình.
2. Launcher nhận `2104` rồi truyền endpoint UDP chính và vé cho tiến trình game bằng launch parameters.
3. Game mở phiên ENet tới endpoint chính. Khi lần kết nối đầu thất bại hoặc hết khoảng **6 giây** chờ, game thử endpoint LAN của chính game đó nếu có cấu hình. Vé và match ID được dùng lại cho lần kết nối LAN.
4. Sau khi ENet kết nối, game gọi RPC vào trận. Dedicated server kiểm tra vé thuộc đúng phiên và tiêu thụ vé khi nhận người chơi.

| Launch parameter | Nguồn |
| --- | --- |
| `--server-ip`, `--server-port` | `host` và `port` của `2104` |
| `--match-id`, `--join-ticket` | `matchId` và `ticket` của `2104` |
| `--player-name`, `--opponent-name` | Tên người chơi từ phiên launcher và lobby |
| `--character-id` | Nhân vật đã chọn trong lobby CrossFire |
| `--lan-server-ip`, `--lan-server-port` | Mục `ticTacToe` hoặc `crossFire` trong `lan.json`, nếu có host |

Fallback LAN của game chỉ áp dụng ở bước **kết nối ENet ban đầu**. Nếu kênh điều khiển TCP chưa chuẩn bị được trận, launcher chưa nhận `2104` và lobby báo lỗi. Sau khi đã vào trận, ngắt kết nối được xử lý theo vòng đời của game.

## 6. RPC gameplay qua ENet

Client gọi RPC tới peer server có ID `1`. Server dùng danh tính peer do Godot cung cấp để xác định người gửi. Dedicated server quyết định trạng thái bàn cờ, thời gian, sát thương và kết quả.

### Ultimate Tic-Tac-Toe

| RPC | Hướng | Chế độ | Tham số |
| --- | --- | --- | --- |
| `request_entry` | Client → server | Reliable | `match_id, ticket` |
| `request_move` | Client → server | Reliable | `macro_index, cell_index, revision, round_id` |
| `request_rematch` | Client → server | Reliable | `accept, round_id` |
| `assign_mark` | Server → client | Reliable | `mark` |
| `sync_board` | Server → client | Reliable | `cells, boards, active_board, current_player, outcome, revision, phase, round_id, x_ms, o_ms, finish_reason` |
| `sync_clock` | Server → client | Unreliable ordered | `x_ms, o_ms, revision, round_id` |
| `rematch_vote_status` | Server → client | Reliable | `x_vote, o_vote, round_id` |
| `move_rejected` | Server → client | Reliable | `message` |
| `close_session` | Server → client | Reliable | `reason` |

`macro_index` và `cell_index` chạy từ `0` đến `8`. Server kiểm tra người gửi, lượt, đích đến, `revision` và `round_id` trước khi cập nhật bảng. Snapshot bàn cờ truyền bằng `PackedInt32Array` cho các ô và bàn con. Đồng hồ được phát định kỳ khoảng **250 ms**. Khi hai bên chọn chơi lại, máy chủ đổi X/O và tăng `round_id`.

### CrossFire

| RPC | Hướng | Kênh / chế độ | Tham số |
| --- | --- | --- | --- |
| `enter_series` | Client → server | Mặc định / reliable | `match_key, ticket, skin, username` |
| `input_state` | Client → server | 1 / unreliable ordered | `epoch, commands` |
| `snapshot` | Server → client | 2 / unreliable ordered | `server_tick, rows` |
| `shot` | Server → client | 3 / reliable | `epoch, shooter, weapon_id, traces, impacts` |
| `match_state` | Server → client | 4 / reliable | `state` |
| `vote_rematch` | Client → server | Mặc định / reliable | `accept` |
| `return_to_launcher` | Server → client | Mặc định / reliable | `∅` |

- `epoch` là `Vector2i` gồm ID series nội bộ và số round. Mỗi RPC input chứa tối đa **4** lệnh, mỗi lệnh có thứ tự `[tick, direction:Vector2, aimAngle:float, fire:bool]`.
- Server xử lý input theo tick mô phỏng và phát snapshot sau mỗi **3 physics tick**. `server_tick` giúp client bỏ snapshot cũ. `last_processed_tick` trong từng dòng snapshot là tick input mới nhất đã xử lý của người chơi đó.
- Thứ tự trường trong một dòng snapshot hiện tại là `[peerId, position, velocity, aimAngle, hp, weaponId, seriesId, roundNumber, ammo, magazineSize, reloadLeft, skin, username, lastProcessedTick]`.
- Client local so vị trí dự đoán tại `last_processed_tick` với vị trí server. Khi cần sửa, client lấy trạng thái server rồi chạy lại các input chưa được xác nhận. Client dùng nội suy để hiển thị đối thủ.

## 7. Vị trí mã nguồn và phạm vi hiện tại

| Thành phần | Mã nguồn |
| --- | --- |
| Header, primitive và đọc stream | [Protocol](../PentagonLauncher.Shared/Protocol/) |
| Opcode | [Opcode.cs](../PentagonLauncher.Shared/Protocol/Opcode.cs) |
| Layout của từng payload | [Serializers](../PentagonLauncher.Shared/Protocol/Serializers/) |
| Nhận packet, định tuyến và quản lý phiên | [LauncherTcpServer.cs](../PentagonLauncher.Backend/Networking/LauncherTcpServer.cs), [SessionManager.cs](../PentagonLauncher.Backend/Networking/SessionManager.cs) |
| Lobby và kênh điều khiển | [LobbyService.cs](../PentagonLauncher.Backend/Services/LobbyService.cs), [GameSessionService.cs](../PentagonLauncher.Backend/Services/GameSessionService.cs) |
| Launcher TCP và tham số chạy game | [Networking](../PentagonLauncher.Launcher/Networking/), [GameService.cs](../PentagonLauncher.Launcher/Services/GameService.cs) |
| Ultimate Tic-Tac-Toe | [RPC phía client](../Godot/TicTacToe/Client/scripts/network/network_manager.gd), [RPC phía server](../Godot/TicTacToe/Server/scripts/network/network_manager.gd), [TCP bridge](../Godot/TicTacToe/Server/scripts/network/backend_bridge.gd) |
| CrossFire | [RPC phía client](../Godot/CrossFire/Client/Scripts/Network.gd), [RPC phía server](../Godot/CrossFire/Server/Scripts/Network.gd), [TCP bridge](../Godot/CrossFire/Server/Scripts/BackendBridge.gd), [mô phỏng trận](../Godot/CrossFire/Server/Scripts/World.gd) |

Kênh TCP launcher hiện đọc và ghi trực tiếp qua `NetworkStream`, chưa bọc TLS ở lớp ứng dụng. Mật khẩu và OTP là các trường chuỗi trong payload. Việc băm mật khẩu khi lưu do backend thực hiện ở tầng xác thực và lưu trữ.
