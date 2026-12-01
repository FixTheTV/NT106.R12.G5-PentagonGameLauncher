# Tích hợp UI Final

Lấy layout Designer/resx và ba custom control từ bản Desktop/PentagonGameLauncher_Final. Giữ code auth, TCP, backend và Shared của project chính. Bỏ event click nhãn OTP trống không có handler tương ứng.

Launcher: Vào phòng mở JoinRoomForm. Tạo phòng mở LobbyForm để xem trước UI; chưa tạo phòng trên server. Lobby có đúng hai slot, tên/trạng thái từng người, lịch sử chat read-only, input, Gửi, Sẵn sàng/Hủy sẵn sàng và Rời phòng. Không tạo người chơi/tin nhắn giả.

## Điểm nối dành cho networking

- JoinRoomForm.JoinRequested(int): yêu cầu join; SetStatus để hiển thị lỗi. Sau khi server xác nhận, caller mở LobbyForm.
- LobbyForm.ChatSendRequested(string): click Gửi hoặc Enter; chặn trống và quá 500 byte UTF-8 theo Shared. Chưa tự ghi vào history hay xóa input để không giả vờ gửi thành công.
- AppendChat(username, text): gọi khi nhận chat; ClearChatInput khi gửi thành công.
- ReadyChangeRequested(bool): yêu cầu đổi trạng thái; SetPlayer(slot, username, ready) để áp trạng thái được xác nhận.
- SetLocalSlot(0 hoặc 1): xác định người dùng hiện tại; SetPlayer chỉ nhận slot 0/1, null username xóa slot.
- SetStatus(text): trạng thái hoặc lỗi phòng.
- LeaveRequested: phát khi đóng form bằng nút hoặc X; caller chịu trách nhiệm gửi leave/cleanup.

Các hàm cập nhật control cần gọi trên UI thread (BeginInvoke nếu nhận từ vòng TCP). Đăng ký event trước ShowDialog. Không import ILobbyUiGateway cùng các model riêng của bản Final; không đổi opcode hoặc tự triển khai chat/backend.

Lưu ý: giới hạn hai slot ở UI không thay thế kiểm tra sức chứa phòng trên server. Chưa có giao thức tạo phòng hoặc vào phòng hoạt động trong lần tích hợp UI này.
