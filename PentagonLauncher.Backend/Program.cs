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
                Console.Error.WriteLine($"KhÃ´ng thá»ƒ khá»Ÿi Ä‘á»™ng/tiáº¿p tá»¥c backend ({ex.GetType().Name}). Kiá»ƒm tra MySQL, schema, cáº¥u hÃ¬nh .env vÃ  cá»•ng TCP.");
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
            Console.WriteLine($"[*] BACKEND SERVER KHá»žI Äá»˜NG TRÃŠN Cá»”NG: {port}");
            Console.WriteLine("_________________________________");

            // Khá»Ÿi táº¡o cÃ¡c Service bÃªn Long
            var databaseService = new DatabaseService(EnvironmentSettings.GetDatabaseConnectionString());
            //var otpService = new OTPService(databaseService);
            var otpService = new OTPService(databaseService, emailSender);
            var authService = new AuthService(databaseService, otpService);


            // Khá»Ÿi táº¡o quáº£n lÃ½ phiÃªn vÃ  bá»™ xá»­ lÃ½ gÃ³i tin bÃªn KhÃ´i
            var sessionManager = new SessionManager();
            var tcpServer = new LauncherTcpServer(sessionManager, authService, otpService);

            // KhÃ´i khá»Ÿi Ä‘á»™ng TCP Listener láº¯ng nghe káº¿t ná»‘i
            TcpListener server = new TcpListener(IPAddress.Any, port);
            server.Start();
            Console.WriteLine("[*] Äang chá» client WinForms káº¿t ná»‘i tá»›i...");

            // VÃ²ng láº·p nháº­n client liÃªn tá»¥c (cá»§a KhÃ´i)
            while (true)
            {
                TcpClient client = await server.AcceptTcpClientAsync();
                Console.WriteLine($"[+] CÃ³ client má»›i káº¿t ná»‘i tá»«: {client.Client.RemoteEndPoint}");

                // KhÃ´i bá»c client nÃ y thÃ nh má»™t ClientPeer vÃ  xá»­ lÃ½ trong luá»“ng riÃªng
                var peer = new ClientPeer(client);
                sessionManager.AddPeer(peer);
                _ = Task.Run(() => tcpServer.ReceiveLoopAsync(peer, CancellationToken.None));
            }
        }
    }
}
