using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using PentagonLauncher.Backend.Networking;
using PentagonLauncher.Backend.Services;
using PentagonLauncher.Backend.Configuration;
using PentagonLauncher.Shared.Configuration;
namespace PentagonLauncher.Backend
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            try { await RunAsync(); }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Không thể khởi động/tiếp tục backend ({ex.GetType().Name}). Kiểm tra MySQL, schema, cấu hình .env và cổng TCP.");
                Environment.ExitCode = 1;
            }
        }

        private static async Task RunAsync()
        {
            EnvironmentFile.Load();
            // Đọc cấu hình SMTP
            string smtpHost = EnvironmentSettings.GetRequiredValue("SMTP_HOST");
            int smtpPort = EnvironmentSettings.GetRequiredPort("SMTP_PORT");
            string smtpUsername = EnvironmentSettings.GetRequiredValue("SMTP_USERNAME");
            string smtpPassword = EnvironmentSettings.GetRequiredValue("SMTP_PASSWORD");
            string smtpFromEmail = EnvironmentSettings.GetRequiredValue("SMTP_FROM_EMAIL");
            // Tạo dịch vụ gửi email
            IEmailSender emailSender = new SmtpEmailSender(smtpHost, smtpPort, smtpUsername, smtpPassword, smtpFromEmail);

            int port = EnvironmentSettings.GetPort("SERVER_PORT", 12345);
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine($"[*] BACKEND SERVER KHỞI ĐỘNG TRÊN CỔNG: {port}");
            Console.WriteLine("_________________________________");

            // Khởi tạo các Service bên Long
            var databaseService = new DatabaseService(EnvironmentSettings.GetDatabaseConnectionString());
            //var otpService = new OTPService(databaseService);
            var otpService = new OTPService(databaseService, emailSender);
            var authService = new AuthService(databaseService, otpService);


            // Khởi tạo quản lý phiên và bộ xử lý gói tin bên Khôi
            var sessionManager = new SessionManager();
            var games = new GameSessionService(
                EnvironmentSettings.GetDatabaseConnectionString(),
                "tictactoe.fxtv-backend.playit.plus", 33706);
            _ = games.RunAsync().ContinueWith(task => Console.Error.WriteLine($"[Game] Không mở được kênh điều khiển TCP 12346: {task.Exception?.GetBaseException().Message}"), TaskContinuationOptions.OnlyOnFaulted);
            var crossFire = new GameSessionService(EnvironmentSettings.GetDatabaseConnectionString(),
                Environment.GetEnvironmentVariable("CROSSFIRE_PUBLIC_HOST") ?? "127.0.0.1",
                EnvironmentSettings.GetPort("CROSSFIRE_PUBLIC_PORT", 7778), PentagonLauncher.Shared.Models.Lobby.GameId.CrossFire);
            _ = crossFire.RunAsync().ContinueWith(task => Console.Error.WriteLine(task.Exception), TaskContinuationOptions.OnlyOnFaulted);
            var tcpServer = new LauncherTcpServer(sessionManager, authService, otpService, games, crossFire, databaseService);

            // Khôi khởi động TCP Listener lắng nghe kết nối
            TcpListener server = new TcpListener(IPAddress.Any, port);
            server.Start();
            Console.WriteLine("[*] Đang chờ client WinForms kết nối tới...");

            // Vòng lặp nhận client liên tục (của Khôi)
            while (true)
            {
                TcpClient client = await server.AcceptTcpClientAsync();
                Console.WriteLine($"[+] Có client mới kết nối từ: {client.Client.RemoteEndPoint}");

                // Khôi bọc client này thành một ClientPeer và xử lý trong luồng riêng
                var peer = new ClientPeer(client);
                sessionManager.AddPeer(peer);
                _ = Task.Run(() => tcpServer.ReceiveLoopAsync(peer, CancellationToken.None));
            }
        }
    }
}
