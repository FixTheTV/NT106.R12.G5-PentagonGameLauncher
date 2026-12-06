
# Pentagon Launcher

Pentagon là launcher Windows cho đồ án **NT106 – Lập trình mạng căn bản**. Người chơi có thể đăng ký bằng OTP email, đăng nhập, tạo hoặc tìm phòng, chat và chơi hai game 1v1 qua dedicated server. Kết quả được lưu trên máy chủ và hiển thị trên bảng xếp hạng của từng game.

## Tính năng

- **Tài khoản** — Đăng ký, đăng nhập, xác minh email và đặt lại mật khẩu bằng OTP. Khi tài khoản đang có phiên hoạt động, hệ thống từ chối lượt đăng nhập mới và giữ phiên hiện tại.
- **Phòng chơi** — Tạo phòng, nhập mã phòng, chơi nhanh theo game, chat và xác nhận sẵn sàng. Đóng game sẽ quay lại lobby.
- **Ultimate Tic-Tac-Toe** — Chín bàn cờ con, đồng hồ theo lượt, chơi lại và xếp hạng.
- **CrossFire** — Đấu súng top-down 1v1 theo BO5, ba loại súng, chọn nhân vật, dự đoán chuyển động phía client, đối soát với server và nội suy đối thủ.
- **Bảng xếp hạng** — Top 10 riêng cho từng game. Xếp theo tỷ lệ thắng, sau đó theo thời điểm chơi gần nhất.

## Chơi bằng bản release, qua Internet

1. Giải nén toàn bộ gói **Windows x64** do nhóm cung cấp.
2. Giữ `launcher.json`, `lan.json` và thư mục `Games/` cạnh `PentagonLauncher.Launcher.exe`. Trong mỗi thư mục game, giữ cặp `.exe` và `.pck` cạnh nhau.
3. Mở `PentagonLauncher.Launcher.exe`, đăng nhập rồi chọn **Chơi nhanh** hoặc **Phòng chơi**.

Bản release tự chứa .NET và đi kèm hai game client. Máy chơi có thể mở trực tiếp sau khi giải nén. Khi chơi qua Internet, máy host cần chạy backend, dedicated server của game được chọn và tunnel Playit.gg.

## Chơi qua LAN

Launcher ưu tiên địa chỉ chính trong `launcher.json`. Nếu kết nối TCP tới địa chỉ đó thất bại hoặc hết thời gian chờ, launcher thử mục `backend` trong `lan.json`. Sau khi cả hai người sẵn sàng, game thử địa chỉ UDP chính do backend cấp rồi mới thử mục LAN tương ứng nếu chưa kết nối được. Hai bước chọn đường kết nối diễn ra độc lập.

### Trên máy host

1. Kết nối máy host và các máy chơi vào cùng mạng LAN, chẳng hạn cùng Wi-Fi.
2. Mở Command Prompt hoặc PowerShell, chạy `ipconfig` và lấy **IPv4 Address** của adapter Wi-Fi hoặc Ethernet đang dùng. Gửi địa chỉ này cho người chơi.
3. Mở backend và dedicated server của game muốn chơi. Nếu muốn chơi cả hai game, mở cả hai dedicated server.
4. Cho phép kết nối đến các cổng cần dùng qua Windows Firewall trên mạng LAN.

| Dịch vụ | Cổng mặc định |
| --- | --- |
| Backend của launcher | TCP `12345` |
| Ultimate Tic-Tac-Toe | UDP `7777` |
| CrossFire | UDP `7778` |

### Trên máy chơi

Thoát launcher, mở `lan.json` cạnh file `.exe` rồi điền IPv4 của máy host. Ví dụ dưới đây dùng `192.168.1.50` làm địa chỉ minh họa.

```json
{
  "backend": { "host": "192.168.1.50", "port": 12345 },
  "ticTacToe": { "host": "192.168.1.50", "port": 7777 },
  "crossFire": { "host": "192.168.1.50", "port": 7778 }
}
```

- Thay `192.168.1.50` bằng IP hiện tại mà máy host gửi. Điền địa chỉ vào `host` và số cổng vào `port`.
- Nếu máy host dùng cổng khác, điền đúng cổng đang lắng nghe. Có thể để `host` trống ở mục LAN không dùng.
- Mở lại launcher, đăng nhập rồi tạo phòng, vào phòng bằng mã hoặc chơi nhanh. Khi cả hai bấm **Sẵn sàng**, launcher tự mở game.
- Nếu IP của host đổi, chạy lại `ipconfig` trên máy host và cập nhật `lan.json` trên máy chơi.

Nếu lobby báo game server chưa sẵn sàng, kiểm tra dedicated server trên máy host trước. Backend phải chuẩn bị được trận và cấp vé thì game client mới có thể thử kết nối qua Playit.gg hoặc LAN.

## Kiến trúc

| Kênh | Giao thức | Vai trò |
| --- | --- | --- |
| Launcher ↔ backend | TCP, packet nhị phân | Tài khoản, OTP, phòng, chat và xếp hạng |
| Backend ↔ game server | TCP loopback, JSON trong frame | Chuẩn bị trận, xác nhận kết quả và kết thúc phiên |
| Game client ↔ game server | ENet trên UDP | Bàn cờ, đồng hồ, input, snapshot và sự kiện trận |
| Backend ↔ MySQL / SMTP | MySQL / SMTP | Lưu tài khoản và kết quả, gửi OTP qua email |

Backend quản lý tài khoản, phiên và lobby. Dedicated server quản lý trạng thái trận. Khi cả hai người sẵn sàng, backend yêu cầu dedicated server chuẩn bị trận rồi cấp một vé riêng cho mỗi launcher. Launcher mở game tương ứng và truyền địa chỉ, cổng, mã trận và vé qua launch parameters. Khi có cấu hình LAN, launcher gửi kèm địa chỉ UDP dự phòng cho game client.

## Cấu trúc repo

- [PentagonLauncher.Launcher](PentagonLauncher.Launcher/) — Ứng dụng WinForms, TCP client, giao diện lobby và khởi chạy game.
- [PentagonLauncher.Backend](PentagonLauncher.Backend/) — TCP server, quản lý phiên, xác thực, OTP/SMTP, MySQL, giới hạn yêu cầu và điều phối trận.
- [PentagonLauncher.Shared](PentagonLauncher.Shared/) — Model, opcode, packet reader/writer, serializer và cấu hình dùng chung.
- [PentagonLauncher.slnx](PentagonLauncher.slnx) — Solution .NET.

Mã nguồn Godot client và server nằm trong các project riêng. Thư mục `Games/` chứa bản export và được Git bỏ qua. Để chạy đầy đủ từ source, cần lấy bản export của hai game client và hai dedicated server từ nhóm.

## Build và chạy cho dev

**Yêu cầu** — Windows, .NET 10 SDK và MySQL. Cài Godot 4 và export template Windows nếu tự export game. Tạo database theo `DB_NAME` trước khi chạy backend. Backend sẽ tạo hoặc cập nhật các bảng cần dùng.

1. Tạo `.env` trên máy backend với các biến cấu hình sau.

   | Nhóm | Biến |
   | --- | --- |
   | MySQL | `DB_HOST`, `DB_PORT`, `DB_NAME`, `DB_USER`, `DB_PASSWORD` |
   | SMTP | `SMTP_HOST`, `SMTP_PORT`, `SMTP_USERNAME`, `SMTP_PASSWORD`, `SMTP_FROM_EMAIL` |
   | Listener và endpoint CrossFire | `SERVER_PORT`, `CROSSFIRE_PUBLIC_HOST`, `CROSSFIRE_PUBLIC_PORT` |

2. Chỉnh [launcher.json](PentagonLauncher.Launcher/launcher.json) cho đúng địa chỉ TCP chính của backend. Khi chạy backend trên cùng máy, có thể dùng `serverHost` là `127.0.0.1` và `serverPort` là `12345` nếu giữ cổng mặc định. Chỉnh [lan.json](PentagonLauncher.Launcher/lan.json) nếu muốn cấu hình đường LAN dự phòng.
3. Endpoint UDP công khai của Ultimate Tic-Tac-Toe được khai báo trong [Program.cs](PentagonLauncher.Backend/Program.cs). CrossFire lấy endpoint công khai từ môi trường backend. Khi chỉ thêm địa chỉ LAN dự phòng, người chơi có thể điền trực tiếp trong `lan.json`.
4. Đặt bản export hai game client vào `Games/TicTacToe/Client/` và `Games/CrossFire/Client/`. Tên executable tương ứng là `TicTacToe.exe` và `CrossFire.exe`.
5. Build solution và chạy backend.

   ```powershell
   dotnet build PentagonLauncher.slnx -c Release
   dotnet run --project PentagonLauncher.Backend -c Release
   ```

6. Mở hai dedicated server trong các tiến trình riêng, sau đó chạy launcher.

   ```powershell
   dotnet run --project PentagonLauncher.Launcher -c Release
   ```

### Cổng mặc định trên host

| Dịch vụ | Cổng |
| --- | --- |
| Launcher backend | TCP `12345` |
| Ultimate Tic-Tac-Toe gameplay | UDP `7777` |
| CrossFire gameplay | UDP `7778` |
| Backend ↔ Ultimate Tic-Tac-Toe Server | TCP loopback `12346` |
| Backend ↔ CrossFire Server | TCP loopback `12347` |

Khi chơi từ xa, chuyển tiếp cổng TCP của launcher và hai cổng UDP gameplay qua tunnel. Hai cổng điều khiển game dùng loopback trên máy host. Giữ `.env`, mật khẩu database và thông tin SMTP trên máy host.

### Publish launcher Windows x64

```powershell
dotnet publish PentagonLauncher.Launcher/PentagonLauncher.Launcher.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o ./artifacts/launcher-win-x64
```

Zip toàn bộ thư mục `artifacts/launcher-win-x64` để gửi cho người chơi. Gói launcher gồm executable, `launcher.json`, `lan.json` và các game client trong `Games/`. Bộ backend và dedicated server được đóng gói riêng cho máy host.

## Phân công

| Phần | Trách nhiệm | Tên | Mã số sinh viên |
| --- | --- | --- | --- |
| UI | Màn hình và tương tác WinForms | Cao Thanh Hiền | 25520522 |
| Database | Tài khoản, OTP, kết quả và truy vấn xếp hạng | Võ Nguyễn Chí Long | 25521056 |
| Connection | Vòng đời TCP, đọc/ghi và phiên kết nối | Hồ Minh Khôi | 25520892 |
| Packet | Framing, opcode và serializer | Đào Minh Hiếu | 25524186 |
| Lobby, Game và tích hợp | Phòng, điều phối trận, launcher, hai game và vận hành | Trần Thanh Quân | 25521508 |
