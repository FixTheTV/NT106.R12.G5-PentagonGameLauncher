using System.Net;
using PentagonLauncher.Backend.Networking;
using PentagonLauncher.Shared.Protocol;
using PentagonLauncher.Shared.Protocol.Serializers;
namespace PentagonLauncher.Backend.Services;

public sealed class RequestLimits
{
    private readonly Dictionary<string, Queue<long>> windows = new();
    private readonly object gate = new();
    private long nextCleanup;
    public bool Allow(string key, int count, int seconds)
    {
        lock (gate)
        {
            long now = Environment.TickCount64;
            if (now >= nextCleanup)
            {
                foreach (var k in windows.Where(x => x.Value.Count == 0 || now - x.Value.Last() >= 60000).Select(x => x.Key).ToArray()) windows.Remove(k);
                nextCleanup = now + 60000;
            }
            if (!windows.TryGetValue(key, out var q))
            {
                if (windows.Count >= 10000) return false;
                windows[key] = q = new();
            }
            while (q.Count > 0 && now - q.Peek() >= seconds * 1000L) q.Dequeue();
            if (q.Count >= count) return false;
            q.Enqueue(now); return true;
        }
    }
    public string? Check(ClientPeer peer, Packet p)
    {
        string ip = ((IPEndPoint)peer.TcpClient.Client.RemoteEndPoint!).Address.ToString();
        string connection = peer.ConnectionId.ToString();
        if (!Allow("all:" + connection, 60, 1)) throw new ProtocolException("Gửi quá nhiều packet. Kết nối đã đóng.");
        bool ok = true;
        switch (p.Opcode)
        {
            case Opcode.C2S_LeaderboardRequest: ok = Allow("leaderboard:" + connection, 5, 5); break;
            case Opcode.C2S_LoginRequest:
                var login = AuthPacketSerializer.ReadLoginRequest(p);
                ok = Allow("login-ip:" + ip, 30, 60) && Allow("login:" + ip + ":" + login.Username.Trim().ToLowerInvariant(), 5, 60);
                break;
            case Opcode.C2S_RegisterOTPRequest:
                var otp = OtpPacketSerializer.ReadRegisterRequest(p);
                if ((byte)otp.Purpose != 1) throw new ProtocolException("Sai mục đích OTP đăng ký.");
                ok = Mail(ip, otp.Email, 1); break;
            case Opcode.C2S_ForgotPasswordRequest:
                ok = Mail(ip, AuthPacketSerializer.ReadForgotPasswordRequest(p).Email, 2); break;
            case Opcode.C2S_RegisterOTPVerificationRequest:
            case Opcode.C2S_ResetPassOTPVerificationRequest:
                var verify = OtpPacketSerializer.ReadVerificationRequest(p, p.Opcode);
                int expected = p.Opcode == Opcode.C2S_RegisterOTPVerificationRequest ? 1 : 2;
                if ((byte)verify.Purpose != expected || verify.OTPCode.Length != 6 || verify.OTPCode.Any(c => c < '0' || c > '9')) throw new ProtocolException("Mục đích hoặc định dạng OTP không hợp lệ.");
                ok = Allow("verify-ip:" + ip, 30, 60); break;
            case Opcode.C2S_LobbyChat: ok = Allow("chat:" + connection, 5, 5); break;
            case Opcode.C2S_CreateLobbyRequest:
            case Opcode.C2S_QuickPlayRequest:
            case Opcode.C2S_JoinLobbyRequest:
            case Opcode.C2S_SetReadyStateRequest: ok = Allow("lobby:" + connection, 5, 5); break;
        }
        return ok ? null : "Thao tác quá nhanh. Chat/phòng: chờ 5 giây; đăng nhập/OTP: chờ 60 giây rồi thử lại.";
    }
    private bool Mail(string ip, string email, int purpose) => Allow("mail-ip:" + ip, 5, 60) && Allow("mail:" + purpose + ":" + email.Trim().ToLowerInvariant(), 1, 60);
}
