using System;
using System.Net.Sockets;
using System.Threading.Tasks;
using PentagonLauncher.Shared.Protocol;

namespace PentagonLauncher.Backend.Networking
{
    public enum ClientState
    {
        Connected,
        Authenticated,
        Disconnected
    }

    public class ClientPeer
    {
        private readonly SemaphoreSlim _sendLock = new(1);
        public Dictionary<byte, (string Email, DateTime Expires, string Code)> OtpPermissions { get; } = new();

        public bool HasOtpPermission(byte purpose, string email) =>
            OtpPermissions.TryGetValue(purpose, out var permission) &&
            permission.Expires > DateTime.UtcNow &&
            string.Equals(permission.Email, email.Trim(), StringComparison.OrdinalIgnoreCase);
        public Guid ConnectionId { get; } = Guid.NewGuid();
        public TcpClient TcpClient { get; }
        public NetworkStream Stream => TcpClient.GetStream();

        // Thông tin phiên đăng nhập (Session)
        public int? UserId { get; set; }
        public string? Username { get; set; }
        public ClientState State { get; set; } = ClientState.Connected;

        public ClientPeer(TcpClient tcpClient)
        {
            TcpClient = tcpClient;
        }

        // Gửi mảng byte hoàn chỉnh được tạo từ PacketWriter.Build() của Minh Hiếu
        public async Task SendPacketAsync(byte[] packetBytes)
        {
            using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(3));
            await _sendLock.WaitAsync(timeout.Token);
            try { await Stream.WriteAsync(packetBytes, timeout.Token); }
            finally { _sendLock.Release(); }
        }

        public void Disconnect()
        {
            State = ClientState.Disconnected;
            try
            {
                TcpClient.Close();
            }
            catch { /* Bỏ qua lỗi khi đóng socket */ }
        }
    }
}
