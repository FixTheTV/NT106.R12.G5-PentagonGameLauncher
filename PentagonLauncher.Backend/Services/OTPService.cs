using System;
using System.Collections.Generic;
using System.Text;
using PentagonLauncher.Shared.Models.Authentication;
using System.Collections.Concurrent;
using System.Net.Mail;
using System.Security.Cryptography;
namespace PentagonLauncher.Backend.Services
{
    public class OTPService
    {
        // private readonly DatabaseService _databaseService;
        // public OTPService(DatabaseService databaseService)
        //  {
        //     _databaseService = databaseService;
        // }

        private readonly DatabaseService _databaseService;
        private readonly IEmailSender _emailSender;
        private static readonly SemaphoreSlim[] Otplocks = Enumerable.Range(0, 64).Select(_ => new SemaphoreSlim(1, 1)).ToArray();
        public OTPService(DatabaseService databaseService, IEmailSender emailSender)
        {
            ArgumentNullException.ThrowIfNull(databaseService);
            ArgumentNullException.ThrowIfNull(emailSender);

            _databaseService = databaseService;
            _emailSender = emailSender;
        }


        public Task<OTP> CreateRegistrationOTP(string email, OTP.OtpPurpose purpose)
        {
            /* OTP otp = new OTP(System.Security.Cryptography.RandomNumberGenerator.GetInt32(100000, 1000000).ToString(), purpose);
             await _databaseService.SaveOTPAsync(email, otp);
             Console.WriteLine($"[DEMO OTP] {email} / {purpose}: {otp.Code} (5 phút)");
             return otp;
            */
            if (purpose != OTP.OtpPurpose.Registration)
            {
                throw new ArgumentException("Purpose phải là Registration.", nameof(purpose));
            }
            return CreateAndSendOtpAsync(email, purpose);

        }

        public Task<OTP> CreatePasswordResetOTP(string email, OTP.OtpPurpose purpose)
        {
            //OTP otp = new OTP(System.Security.Cryptography.RandomNumberGenerator.GetInt32(100000, 1000000).ToString(), purpose);
            //await _databaseService.SaveOTPAsync(email, otp);
            //Console.WriteLine($"[DEMO OTP] {email} / {purpose}: {otp.Code} (5 phút)");
            //return otp;

            if (purpose != OTP.OtpPurpose.PasswordReset)
            {
                throw new ArgumentException("Purpose phải là PasswordReset.", nameof(purpose));
            }
            return CreateAndSendOtpAsync(email, purpose);
        }
        private async Task<OTP> CreateAndSendOtpAsync(string email, OTP.OtpPurpose purpose)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Email không được để trống.", nameof(email));
            }
            string normalizedEmail = email.Trim().ToLowerInvariant();
            if (!MailAddress.TryCreate(normalizedEmail, out var address) || address.Address != normalizedEmail)
            {
                throw new ArgumentException("Định dạng email không hợp lệ.", nameof(email));
            }
            // Cùng email và purpose sẽ dùng cùng một khóa trong tiến trình Backend
            string lockKey = $"{(byte)purpose} : {normalizedEmail}";
            SemaphoreSlim otplock = Otplocks[(uint)StringComparer.Ordinal.GetHashCode(lockKey) % (uint)Otplocks.Length];
            if (!await otplock.WaitAsync(TimeSpan.FromSeconds(5))) throw new InvalidOperationException("Dịch vụ OTP đang bận. Vui lòng thử lại sau.");

            try
            {
                // Tạo mã code 6 chữ số
                string otpCode = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
                OTP otp = new OTP(otpCode, purpose);
                // Lưu mã ở trạng thái chưa kích hoạt
                int otpID = await _databaseService.SavePendingOtpAsync(normalizedEmail, otp);
                // Tạo nội dung email theo mục đích.
                var content = CreateOtpEmailContent(otpCode, purpose);
                // Gửi email. Nếu lỗi, mã vẫn chưa được kích hoạt.
                await _emailSender.SendAsync(normalizedEmail, content.Subject, content.Body);
                // chỉ kích hoạt khi dịch vụ mail không báo lỗi.
                bool activated = await _databaseService.ActivateOtpAsync(otpID);
                if (!activated)
                {
                    throw new InvalidOperationException("Không thể kích hoạt OTP sau khi gửi email");
                }
                return otp;
            }
            finally
            {
                otplock.Release();
            }
        }

        private static (string Subject, string Body) CreateOtpEmailContent(string otpCode, OTP.OtpPurpose purpose)
        {
            string subject;
            string purposeText;
            switch (purpose)
            {
                case OTP.OtpPurpose.Registration:
                    subject = "Pentagon Launcher - xác minh đăng ký  ";
                    purposeText = "Xác minh địa chỉ email khi đăng ký .";
                    break;
                case OTP.OtpPurpose.PasswordReset:
                    subject = "Pentagon Launcher - Đặt lại mật khẩu ";
                    purposeText = "đặt lại mật khẩu";
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(purpose), "Mục đích sử dụng OTP không được hỗ trợ.");
            }

            string body =
                "Xin chào! \n\n" +
                $" Mã OTP {purposeText} của bạn là: {otpCode}\n\n" +
                "Mã có hiệu lực 5 phút kể từ khi được tạo \n\n" +
                "Vui lòng không chia sẻ mã này cho người khác \n\n" +
                "Nếu bạn không thực hiện yêu cầu này, vui lòng bỏ qua email này .\n\n";
            return (subject, body);
        }
    }
}
