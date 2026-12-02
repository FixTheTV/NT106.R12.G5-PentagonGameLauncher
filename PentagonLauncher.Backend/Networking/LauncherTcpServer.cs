using System;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using PentagonLauncher.Shared.Protocol;
using PentagonLauncher.Shared.Protocol.Serializers;
using PentagonLauncher.Shared.Models.Authentication;
using PentagonLauncher.Backend.Services;
using MySqlConnector;
namespace PentagonLauncher.Backend.Networking
{
    public class LauncherTcpServer
    {
        private readonly LobbyService _lobbies = new();
        private readonly SessionManager _sessionManager;
        private readonly AuthService _authService;

        private readonly OTPService _otpService;
        public LauncherTcpServer(SessionManager sessionManager, AuthService authService, OTPService otpService)
        {
            _sessionManager = sessionManager;
            _authService = authService;
            _otpService = otpService;
        }

        // HÃ m bá»c trá»±c tiáº¿p TcpClient thÃ nh ClientPeer vÃ  cháº¡y vÃ²ng láº·p nháº­n dá»¯ liá»‡u (khá»›p vá»›i Program.cs cá»§a Long)
        public async Task HandleClientAsync(TcpClient tcpClient, CancellationToken token = default)
        {
            var peer = new ClientPeer(tcpClient);
            _sessionManager.AddPeer(peer);
            await ReceiveLoopAsync(peer, token);
        }

        // XÃ¢y dá»±ng vÃ²ng láº·p nháº­n dá»¯ liá»‡u & Xá»­ lÃ½ lá»—i káº¿t ná»‘i (Public Ä‘á»ƒ gá»i trá»±c tiáº¿p tá»« Program.cs)
        public async Task ReceiveLoopAsync(ClientPeer peer, CancellationToken token = default)
        {
            NetworkStream stream = peer.Stream;

            try
            {
                while (!token.IsCancellationRequested && peer.TcpClient.Connected)
                {
                    Packet? packet = await PacketStreamReader.ReadPacketOrNullAsync(stream, token);
                    if (packet is null) break;
                    await HandlePacketAsync(peer, packet);
                }
            }
            catch (ProtocolException pEx)
            {
                Console.WriteLine($"[Protocol Error] GÃ³i tin khÃ´ng há»£p lá»‡ tá»« {peer.ConnectionId}: {pEx.Message}");
                // Gá»­i gÃ³i lá»—i 9000 (S2C_ErrorResponse) vá» cho Client trÆ°á»›c khi ngáº¯t káº¿t ná»‘i
                try
                {
                    byte[] errorPacket = ErrorPacketSerializer.CreateErrorResponsePacket(false, pEx.Message);
                    await peer.SendPacketAsync(errorPacket);
                }
                catch { /* Bá» qua náº¿u socket Ä‘Ã£ há»ng */ }
            }
            catch (IOException ioEx)
            {
                Console.WriteLine($"[Network Error] Äá»©t káº¿t ná»‘i vá»›i Client {peer.ConnectionId}: {ioEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Server Error] Lá»—i xá»­ lÃ½ táº¡i Client {peer.ConnectionId}: {ex.Message}");
                try
                {
                    await peer.SendPacketAsync(ErrorPacketSerializer.CreateErrorResponsePacket(false,
                        "MÃ¡y chá»§ gáº·p lá»—i xá»­ lÃ½. Náº¿u vá»«a thay Ä‘á»•i tÃ i khoáº£n, hÃ£y kiá»ƒm tra káº¿t quáº£ trÆ°á»›c khi thá»­ láº¡i."));
                }
                catch (Exception sendError) { Console.WriteLine($"[Error response] {sendError.GetType().Name}"); }
            }
            finally
            {
                // XÃ¢y dá»±ng xá»­ lÃ½ máº¥t káº¿t ná»‘i ngÆ°á»i dÃ¹ng & Ngáº¯t káº¿t ná»‘i
                Console.WriteLine($"[Disconnected] Client {peer.ConnectionId} (User: {peer.Username ?? "Unauthenticated"}) Ä‘Ã£ ngáº¯t káº¿t ná»‘i.");
                await _lobbies.DisconnectAsync(peer);
                _sessionManager.RemoveDisconnectedPeer(peer);
            }
        }

        // Serializer Ä‘á»c/ghi payload; handler Ä‘iá»u phá»‘i service vÃ  phiÃªn káº¿t ná»‘i.
        private async Task HandlePacketAsync(ClientPeer peer, Packet packet)
        {
            if (packet.Opcode is Opcode.C2S_CreateLobbyRequest or Opcode.C2S_JoinLobbyRequest or Opcode.C2S_LeaveLobbyRequest or Opcode.C2S_LobbyChat or Opcode.C2S_SetReadyStateRequest)
            { await _lobbies.HandleAsync(peer, packet); return; }
            switch (packet.Opcode)
            {
                case Opcode.C2S_Pong: // 1000
                    {
                        ConnectionPacketSerializer.ReadPongPacket(packet);
                        break;
                    }

                case Opcode.C2S_LoginRequest: // 1001
                    {
                        await _lobbies.DisconnectAsync(peer);
                        _sessionManager.LogoutPeer(peer);
                        LoginRequest request = AuthPacketSerializer.ReadLoginRequest(packet);
                        var result = await _authService.LoginAsync(request);

                        if (result.Success)
                        {
                            // LÆ°u thÃ´ng tin vÃ o Ä‘á»‘i tÆ°á»£ng phiÃªn & Ä‘á»•i tráº¡ng thÃ¡i sang Authenticated
                            _sessionManager.AuthenticatePeer(peer, result.UserId, result.Username);
                            Console.WriteLine($"[Auth] ÄÄƒng nháº­p thÃ nh cÃ´ng: {result.Username} (ID: {result.UserId})");
                        }
                        else
                        {
                            // ÄÄƒng nháº­p tháº¥t báº¡i: Giá»¯ nguyÃªn State = Connected
                            peer.State = ClientState.Connected;
                            Console.WriteLine($"[Auth] ÄÄƒng nháº­p tháº¥t báº¡i ({request.Username}): {result.Message}");
                        }

                        // Gá»­i gÃ³i 2001 (S2C_LoginResult) vá» cho Thanh Hiá»n
                        byte[] responsePacket = AuthPacketSerializer.CreateLoginResultPacket(result);
                        await peer.SendPacketAsync(responsePacket);
                        break;
                    }

                case Opcode.C2S_RegisterRequest: // 1002
                    {
                        RegisterRequest request = AuthPacketSerializer.ReadRegisterRequest(packet);
                        if (!peer.HasOtpPermission(1, request.Email) || !await _authService.IsVerifiedCodeAsync(request.Email, 1, peer.OtpPermissions[1].Code))
                        {
                            await peer.SendPacketAsync(AuthPacketSerializer.CreateRegisterResultPacker(new RegisterResult { Success = false, Message = "HÃ£y xÃ¡c minh OTP Ä‘Äƒng kÃ½ trÃªn káº¿t ná»‘i nÃ y." }));
                            break;
                        }
                        var result = await _authService.RegisterAsync(request);
                        if (result.Success) peer.OtpPermissions.Remove(1);

                        // Gá»­i gÃ³i 2002 (S2C_RegisterResult)
                        byte[] responsePacket = AuthPacketSerializer.CreateRegisterResultPacker(result);
                        await peer.SendPacketAsync(responsePacket);
                        break;
                    }

                case Opcode.C2S_ForgotPasswordRequest: // 1003
                    {
                        ForgotPasswordRequest request = AuthPacketSerializer.ReadForgotPasswordRequest(packet);
                        var result = await _authService.RequestPasswordResetAsync(request);

                        // Gá»­i gÃ³i 2003 (S2C_ForgotPasswordResult)
                        byte[] responsePacket = AuthPacketSerializer.CreateForgotPasswordResultPacket(result);
                        await peer.SendPacketAsync(responsePacket);
                        break;
                    }

                case Opcode.C2S_ResetPasswordRequest: // 1004
                    {
                        ResetPasswordRequest request = AuthPacketSerializer.ReadResetPasswordRequest(packet);
                        if (!peer.HasOtpPermission(2, request.Email) || !await _authService.IsVerifiedCodeAsync(request.Email, 2, peer.OtpPermissions[2].Code))
                        {
                            await peer.SendPacketAsync(AuthPacketSerializer.CreateResetPasswordResultPacket(new ResetPasswordResult { Success = false, Message = "HÃ£y xÃ¡c minh OTP reset trÃªn káº¿t ná»‘i nÃ y." }));
                            break;
                        }
                        var result = await _authService.ResetPasswordAsync(request);
                        if (result.Success) peer.OtpPermissions.Remove(2);

                        // Gá»­i gÃ³i 2004 (S2C_ResetPasswordResult)
                        byte[] responsePacket = AuthPacketSerializer.CreateResetPasswordResultPacket(result);
                        await peer.SendPacketAsync(responsePacket);
                        break;
                    }

                case Opcode.C2S_RegisterOTPRequest: //1005
                    {
                        // RegisterOTPRequest request = OtpPacketSerializer.ReadRegisterRequest(packet);
                        // await _otpService.CreateRegistrationOTP(request.Email, OTP.OtpPurpose.Registration);
                        // await peer.SendPacketAsync(OtpPacketSerializer.CreateResult(
                        //     Opcode.S2C_RegisterOTPResult,
                        //     new OtpResult { Success = true, Message = "ÄÃ£ táº¡o OTP. Kiá»ƒm tra console backend (demo)." }));
                        // break;

                        RegisterOTPRequest request = OtpPacketSerializer.ReadRegisterRequest(packet);
                        OtpResult result;

                        try
                        {
                            await _otpService.CreateRegistrationOTP(request.Email, OTP.OtpPurpose.Registration);
                            result = new OtpResult
                            {
                                Success = true,
                                Message = "Yêu cầu gửi mã được tiếp nhận. Vui lòng kiểm tra trong mail (kể cả spam)."
                            };
                        }
                        catch (Exception ex)
                        {
                            // không ghi OTP, mật khảu hoặc cấu hình SMTP vào log
                            Console.WriteLine($"[OTP] không thể xử lý yêu cầu đăng ký {ex.GetType().Name}");
                            result = new OtpResult
                            {
                                Success = false,
                                Message = "Không gửi được email, hãy thử lại."
                            };
                        }
                        byte[] responePacket = OtpPacketSerializer.CreateResult(Opcode.S2C_RegisterOTPResult, result);
                        await peer.SendPacketAsync(responePacket);
                        break;
                    }

                case Opcode.C2S_RegisterOTPVerificationRequest: //1006
                    {
                        RegisterOTPVerificationRequest request = OtpPacketSerializer.ReadVerificationRequest(
                            packet, Opcode.C2S_RegisterOTPVerificationRequest);
                        var res = await _authService.VerifyRegisterOTP(request.Email, request.OTPCode, request.Purpose);
                        if (res.Success)
                            peer.OtpPermissions[1] = (request.Email.Trim(), DateTime.UtcNow.AddMinutes(5), request.OTPCode);

                        await peer.SendPacketAsync(OtpPacketSerializer.CreateResult(
                            Opcode.S2C_RegisterOTPVerificationResult,
                            new OtpResult
                            {
                                Success = res.Success,
                                Message = res.Success ? "ÄÃ£ xÃ¡c thá»±c OTP thÃ nh cÃ´ng" : "ÄÃ£ xÃ¡c thá»±c OTP tháº¥t báº¡i"
                            }));
                        break;
                    }
                case Opcode.C2S_ResetPassOTPVerificationRequest: //1007
                    {
                        RegisterOTPVerificationRequest request = OtpPacketSerializer.ReadVerificationRequest(
                            packet, Opcode.C2S_ResetPassOTPVerificationRequest);
                        var res = await _authService.VerifyResetPassOTP(request.Email, request.OTPCode, request.Purpose);
                        if (res.Success)
                            peer.OtpPermissions[2] = (request.Email.Trim(), DateTime.UtcNow.AddMinutes(5), request.OTPCode);

                        await peer.SendPacketAsync(OtpPacketSerializer.CreateResult(
                            Opcode.S2C_ResetPassOTPVerificationResult,
                            new OtpResult
                            {
                                Success = res.Success,
                                Message = res.Success ? "ÄÃ£ xÃ¡c thá»±c OTP thÃ nh cÃ´ng" : "ÄÃ£ xÃ¡c thá»±c OTP tháº¥t báº¡i"
                            }));
                        break;
                    }

                default:
                    Console.WriteLine($"[Warning] Opcode chÆ°a Ä‘Æ°á»£c há»— trá»£ á»Ÿ Sprint 1: {packet.Opcode}");
                    break;
            }
        }

    }
}
