# Pentagon Launcher

Pentagon là launcher Windows cho đồ án **NT106 – Lập trình mạng**. Người chơi có thể đăng ký bằng OTP email, đăng nhập, tạo hoặc tìm phòng, chat và chơi hai game 1v1 qua dedicated server. Kết quả được lưu trên máy chủ và hiển thị theo từng game.

## Tính năng

- **Tài khoản:** đăng ký, đăng nhập, đặt lại mật khẩu bằng OTP và chặn đăng nhập trùng mà vẫn giữ phiên đang chơi.
- **Phòng chơi:** tạo phòng, nhập mã phòng, chơi nhanh theo game, chat và xác nhận sẵn sàng. Đóng game sẽ quay lại lobby.
- **Ultimate Tic Tac Toe:** chín bàn cờ con, đồng hồ theo lượt, chơi lại và xếp hạng.
- **CrossFire:** đấu súng top-down 1v1 theo BO5, ba súng, chọn skin, client-side prediction, server reconciliation và nội suy đối thủ.
- **Bảng xếp hạng:** Top 10 riêng cho từng game, theo tỷ lệ thắng và mốc chơi gần nhất.

## Chơi bằng bản release

1. Giải nén toàn bộ gói **Windows x64** do nhóm cung cấp.
2. Chạy `PentagonLauncher.Launcher.exe`, đăng nhập và chọn **Chơi nhanh** hoặc **Phòng chơi**.
3. Giữ `launcher.json` và thư mục `Games/` đi cùng launcher. Trong mỗi thư mục game, giữ cặp `.exe` và `.pck` cạnh nhau.

Bản release tự chứa .NET, máy chơi không cần cài .NET hay Godot riêng. Máy host phải bật backend, dedicated server của game đang chơi và tunnel nếu truy cập từ xa.

## Kiến trúc

| Kênh | Giao thức | Vai trò |
| --- | --- | --- |
| Launcher ↔ backend | TCP, packet nhị phân | Tài khoản, OTP, phòng, chat và xếp hạng |
| Backend ↔ game server | TCP loopback, JSON trong frame | Chuẩn bị trận, cấp vé, lưu kết quả và kết thúc phiên |
| Game client ↔ game server | ENet trên UDP | Bàn cờ, đồng hồ, input, snapshot và sự kiện trận |
| Backend ↔ MySQL / SMTP | MySQL / SMTP | Dữ liệu tài khoản, kết quả và gửi OTP |

Backend là nguồn trạng thái lobby và danh tính. Dedicated server là nguồn trạng thái trận. Hai người sẵn sàng thì backend yêu cầu game server chuẩn bị trận, gửi cho mỗi launcher một vé, rồi launcher mở game tương ứng.

## Cấu trúc repo

- [PentagonLauncher.Launcher](PentagonLauncher.Launcher/) — ứng dụng WinForms, TCP client, lobby UI và mở game.
- [PentagonLauncher.Backend](PentagonLauncher.Backend/) — TCP server, phiên, auth, OTP/SMTP, MySQL, rate limit và điều phối trận.
- [PentagonLauncher.Shared](PentagonLauncher.Shared/) — model, opcode, packet reader/writer, serializer và cấu hình dùng chung.
- [PentagonLauncher.slnx](PentagonLauncher.slnx) — solution .NET.

Mã nguồn Godot client/server là các project riêng. Thư mục `Games/` chứa bản export và được Git bỏ qua. Muốn chạy đầy đủ từ source, cần bản export hai game và hai game server từ nhóm.

## Build và chạy cho dev

**Yêu cầu:** Windows, .NET 10 SDK và MySQL. Cần Godot 4 cùng export template Windows nếu tự xuất game. Tạo trước database theo `DB_NAME`; backend tạo/cập nhật các bảng khi chạy.

1. Tạo `.env` riêng ở máy backend. Các nhóm biến cần cấu hình:

   | Nhóm | Biến |
   | --- | --- |
   | MySQL | `DB_HOST`, `DB_PORT`, `DB_NAME`, `DB_USER`, `DB_PASSWORD` |
   | SMTP | `SMTP_HOST`, `SMTP_PORT`, `SMTP_USERNAME`, `SMTP_PASSWORD`, `SMTP_FROM_EMAIL` |
   | Listener và endpoint CrossFire | `SERVER_PORT`, `CROSSFIRE_PUBLIC_HOST`, `CROSSFIRE_PUBLIC_PORT` |

2. Chỉnh `PentagonLauncher.Launcher/launcher.json` cho đúng endpoint backend. Khi chạy backend cùng máy, có thể dùng `127.0.0.1:12345` nếu giữ cổng mặc định. Endpoint Tic Tac Toe hiện khai báo trong [Program.cs](PentagonLauncher.Backend/Program.cs); đổi tunnel hoặc chạy qua một địa chỉ LAN khác thì cập nhật tại đây và build lại backend. CrossFire lấy endpoint gửi cho game client từ môi trường backend.
3. Export hai game client vào `Games/TicTacToe/Client/` và `Games/CrossFire/Client/`. Tên exe tương ứng là `TicTacToe.exe` và `CrossFire.exe`.
4. Build và chạy:

   ```powershell
   dotnet build PentagonLauncher.slnx -c Release
   dotnet run --project PentagonLauncher.Backend -c Release
   ```

   Mở hai game server trong các tiến trình riêng, rồi chạy:

   ```powershell
   dotnet run --project PentagonLauncher.Launcher -c Release
   ```

### Cổng mặc định trên host

| Dịch vụ | Cổng |
| --- | --- |
| Launcher backend | TCP 12345 |
| Tic Tac Toe gameplay | UDP 7777 |
| CrossFire gameplay | UDP 7778 |
| Điều khiển game từ backend | TCP loopback 12346 / 12347 |

Để chơi từ xa, chuyển tiếp cổng TCP launcher và hai cổng UDP gameplay qua tunnel phù hợp. Hai cổng điều khiển giữ trên loopback. Không commit `.env`, mật khẩu DB hoặc thông tin SMTP.

### Publish launcher Windows x64

```powershell
dotnet publish PentagonLauncher.Launcher/PentagonLauncher.Launcher.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o ./artifacts/launcher-win-x64
```

Gửi toàn bộ thư mục publish, gồm file cấu hình và game. Bộ server dành cho máy host được đóng gói riêng.

## Phân công

| Phần | Trách nhiệm |Tên | Mã số sinh viên|
| --- | --- | ---- | --- |
| UI | Màn hình và tương tác WinForms |Cao Thanh Hiền|25520522|
| Database | Tài khoản, OTP, kết quả và truy vấn xếp hạng |Võ Nguyễn Chí Long|25521056|
| Connection | Vòng đời TCP, đọc/ghi và phiên kết nối |Hồ Minh Khôi|25520892|
| Packet | Framing, opcode và serializer |Đào Minh Hiếu|25520541|
| Lobby + Game + tích hợp | Phòng, điều phối trận, launcher, hai game và vận hành |Trần Thanh Quân| 25521508|
