using BCrypt.Net;  //thÆ° viá»‡n Ä‘á»ƒ bÄƒm máº­t kháº©u 1 chiá»u(HashPassword khi táº¡o, Verify khi Ä‘á»‘i chiáº¿u)
using PentagonLauncher.Shared.Interfaces;
using PentagonLauncher.Shared.Models.Authentication;//de láº¥y Ä‘Æ°á»£c file LoginResult.cs va file Longin Result.cs bÃªn .Shared.Models.authentcation , Ä‘á»ƒ bá»• sung 2 hÃ m overload (hÃ m cÃ¹ng tÃªn nhÆ°ng nháº­n model ) 
using System;
using System.Security.Cryptography;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PentagonLauncher.Backend.Services;

public class AuthService : IBackendAuthService
{
    public async Task<bool> IsVerifiedCodeAsync(string email, byte purpose, string code) =>
        await _db.GetValidOtpIdAsync(email, (OTP.OtpPurpose)purpose, code) is not null;
    private readonly DatabaseService _db;
    private readonly OTPService _otpService;
    // Biá»ƒu thá»©c chÃ­nh quy: Username chá»‰ gá»“m chá»¯ cÃ¡i, sá»‘, gáº¡ch dÆ°á»›i, tá»« 3 - 20 kÃ½ tá»±
    private static readonly Regex UsernameRegex = new Regex("^[a-zA-Z0-9_]{3,20}$", RegexOptions.Compiled);

    public AuthService(DatabaseService db, OTPService otpService)
    {
        _db = db;
        _otpService = otpService;
    }


    // Task: XÃ¢y dá»±ng kiá»ƒm tra dá»¯ liá»‡u Ä‘áº§u vÃ o (Validate Input)
    public (bool IsValid, string Message) ValidateRegistrationInput(string username, string email, string password)
    {
        if (string.IsNullOrWhiteSpace(username) || !UsernameRegex.IsMatch(username.Trim()))
            return (false, "Username pháº£i tá»« 3 Ä‘áº¿n 20 kÃ½ tá»± (chá»‰ gá»“m chá»¯ cÃ¡i, sá»‘, dáº¥u gáº¡ch dÆ°á»›i).");

        if (string.IsNullOrWhiteSpace(email) || !email.Contains("@") || !email.Contains("."))
            return (false, "Äá»‹nh dáº¡ng email khÃ´ng há»£p lá»‡.");

        if (string.IsNullOrEmpty(password) || password.Length < 6)
            return (false, "Máº­t kháº©u tá»‘i thiá»ƒu pháº£i tá»« 6 kÃ½ tá»± trá»Ÿ lÃªn.");

        return (true, string.Empty);
    }

    // Task: XÃ¢y dá»±ng chá»©c nÄƒng Ä‘Äƒng kÃ½
    public async Task<(bool Success, string Message)> RegisterAsync(string username, string email, string password)
    {
        username = username.Trim();
        email = email.Trim().ToLower();

        // Kiá»ƒm tra dá»¯ liá»‡u há»£p lá»‡
        var validation = ValidateRegistrationInput(username, email, password);
        if (!validation.IsValid)
            return (false, validation.Message);

        // Kiá»ƒm tra trÃ¹ng láº·p trong CSDL
        if (await _db.IsUsernameExistsAsync(username))
            return (false, "TÃªn tÃ i khoáº£n nÃ y Ä‘Ã£ tá»“n táº¡i.");

        if (await _db.IsEmailExistsAsync(email))
            return (false, "Äá»‹a chá»‰ email nÃ y Ä‘Ã£ Ä‘Æ°á»£c sá»­ dá»¥ng.");

        int? verifiedOtpId = await _db.GetVerifiedRegistrationOtpIdAsync(email);

        if (verifiedOtpId is null)
        {
            return (false, "Email chÆ°a Ä‘Æ°á»£c xÃ¡c minh OTP hoáº·c mÃ£ Ä‘Ã£ háº¿t háº¡n.");
        }

        // BÄƒm máº­t kháº©u báº±ng BCrypt
        string hash = BCrypt.Net.BCrypt.HashPassword(password);
        bool created = await _db.CompleteOtpAsync(verifiedOtpId.Value, email, hash, username);

        if (!created)
        {
            return (false, "KhÃ´ng táº¡o Ä‘Æ°á»£c tÃ i khoáº£n: tÃªn/email cÃ³ thá»ƒ vá»«a Ä‘Æ°á»£c sá»­ dá»¥ng hoáº·c OTP khÃ´ng cÃ²n hiá»‡u lá»±c. Vui lÃ²ng kiá»ƒm tra vÃ  xÃ¡c minh láº¡i.");
        }


        return (true, "ÄÄƒng kÃ½ tÃ i khoáº£n thÃ nh cÃ´ng.");
    }

    //hÃ m overload(hÃ m cÃ¹ng tÃªn-RegisterAsync nhÆ°ng nháº­n Model): CÃ¹ng gá»i hÃ m RegisterAsync, nhÆ°ng ko truyá»n vÃ o 3 biáº¿n nhÆ° á»Ÿ bÃªn trÃªn, mÃ  truyá»n vÃ o Ä‘á»‘i tÆ°á»£ng kiá»ƒu LoginRequest, thÃ¬ nÃ³ sáº½ cháº¡y  hÃ m nÃ y, chá»©u ko pháº£i hÃ m trÃªn 
    public async Task<RegisterResult> RegisterAsync(RegisterRequest request)
    {
        var res = await RegisterAsync(request.Username, request.Email, request.Password);
        return new RegisterResult
        {
            Success = res.Success,
            Message = res.Message
        };
    }

    // Task: XÃ¢y dá»±ng chá»©c nÄƒng Ä‘Äƒng nháº­p
    public async Task<(bool Success, string Message, int UserId, string Username)> LoginAsync(string username, string password)
    {
        username = username.Trim();
        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            return (false, "Vui lÃ²ng nháº­p Ä‘áº§y Ä‘á»§ tÃ i khoáº£n vÃ  máº­t kháº©u.", 0, string.Empty);

        // TÃ¬m trong DB
        var user = await _db.GetUserByUsernameAsync(username);
        if (user == null)
        {
            // Task: Xá»­ lÃ½ trÆ°á»ng há»£p tÃ i khoáº£n khÃ´ng tá»“n táº¡i
            return (false, "TÃ i khoáº£n khÃ´ng tá»“n táº¡i.", 0, string.Empty);
        }

        // Kiá»ƒm tra máº­t kháº©u khá»›p vá»›i hash báº±ng BCrypt
        bool isPasswordCorrect = BCrypt.Net.BCrypt.Verify(password, user.Value.PasswordHash);
        if (!isPasswordCorrect)
            return (false, "Máº­t kháº©u khÃ´ng chÃ­nh xÃ¡c.", 0, string.Empty);

        return (true, "ÄÄƒng nháº­p thÃ nh cÃ´ng.", user.Value.Id, user.Value.Username);
    }
    //HÃ m overload-LoginAsync
    public async Task<LoginResult> LoginAsync(LoginRequest request)
    {
        var res = await LoginAsync(request.Username, request.Password);
        return new LoginResult
        {
            Success = res.Success,
            Message = res.Message,
            UserId = res.UserId,
            Username = res.Username
        };
    }

    // Task: XÃ¢y dá»±ng chá»©c nÄƒng Ä‘Äƒng xuáº¥t
    public (bool Success, string Message) Logout(string username)
    {
        // Táº§ng nghiá»‡p vá»¥ ghi nháº­n phiÃªn Ä‘Äƒng xuáº¥t thÃ nh cÃ´ng
        return (true, $"TÃ i khoáº£n {username} Ä‘Ã£ Ä‘Äƒng xuáº¥t thÃ nh cÃ´ng.");
    }




    // Task: XÃ¢y dá»±ng chá»©c nÄƒng yÃªu cáº§u Ä‘áº·t láº¡i máº­t kháº©u & Gá»­i mÃ£ xÃ¡c nháº­n
    public async Task<(bool Success, string Message)> RequestPasswordResetAsync(string email)
    {
        // email = email.Trim().ToLower();

        //  int? userId = await _db.GetUserIdByEmailAsync(email);

        // if (userId == null)
        // {
        //     return (false, "Email nÃ y khÃ´ng tá»“n táº¡i trong há»‡ thá»‘ng.");
        // }
        // else
        // {
        //    var result = await _otpService.CreatePasswordResetOTP(email, OTP.OtpPurpose.PasswordReset);/

        // }



        // return (true, "YÃªu cáº§u thÃ nh cÃ´ng");

        email = email.Trim().ToLowerInvariant();
        int? usedId = await _db.GetUserIdByEmailAsync(email);
        if (usedId == null)
        {
            return (false, "Email này không tồn tại trên hệ thống.");
        }
        try
        {
            await _otpService.CreatePasswordResetOTP(email, OTP.OtpPurpose.PasswordReset);
            return (true, "Yêu cầu gửi mã đã được tiếp nhận. Vui lòng kiểm tra trong mail(kể cả spam).");
        }
        catch (Exception ex)
        {
            //Không ghi OTP, mật khẩu hoặc cấu hình SMTP vào log.
            Console.WriteLine($"[OTP] không thể xử lý yêu cầu đặt lại mật khẩu. {ex.GetType().Name}");
            return (false, "Không gửi được email, hãy thử lại.");
        }
    }
    // HÃ m overload RequestPasswordResetAsync: Nháº­n Model ForgotPasswordRequest
    public async Task<ForgotPasswordResult> RequestPasswordResetAsync(ForgotPasswordRequest request)
    {
        var res = await RequestPasswordResetAsync(request.Email);
        return new ForgotPasswordResult
        {
            Success = res.Success,
            Message = res.Message
        };
    }

    // Task: XÃ¢y dá»±ng kiá»ƒm tra mÃ£ xÃ¡c nháº­n, háº¡n mÃ£ & Ä‘áº·t láº¡i máº­t kháº©u
    public async Task<(bool Success, string Message)> ResetPasswordAsync(string email, string newPassword)
    {
        email = email.Trim().ToLower();
        if (string.IsNullOrEmpty(newPassword) || newPassword.Length < 6)
            return (false, "Máº­t kháº©u cáº§n Ã­t nháº¥t 6 kÃ½ tá»±.");

        int? otpId = await _db.GetVerifiedOtpIdAsync(email, OTP.OtpPurpose.PasswordReset);
        if (otpId is null)
            return (false, "Vui lÃ²ng xÃ¡c minh OTP Ä‘áº·t láº¡i máº­t kháº©u cÃ²n hiá»‡u lá»±c.");

        int? userId = await _db.GetUserIdByEmailAsync(email);
        if (userId == null)
            return (false, "TÃ i khoáº£n khÃ´ng tá»“n táº¡i.");


        string newHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
        if (!await _db.CompleteOtpAsync(otpId.Value, email, newHash))
            return (false, "KhÃ´ng cáº­p nháº­t Ä‘Æ°á»£c máº­t kháº©u.");


        return (true, "Äáº·t láº¡i máº­t kháº©u thÃ nh cÃ´ng! Báº¡n cÃ³ thá»ƒ Ä‘Äƒng nháº­p ngay.");
    }

    // HÃ m overload ResetPasswordAsync: Nháº­n Model ResetPasswordRequest
    public async Task<ResetPasswordResult> ResetPasswordAsync(ResetPasswordRequest request)
    {
        var res = await ResetPasswordAsync(request.Email, request.NewPassword);
        return new ResetPasswordResult
        {
            Success = res.Success,
            Message = res.Message
        };
    }


    public async Task<OtpResult> VerifyRegisterOTP(string email, string otpCode, OTP.OtpPurpose purpose)
    {
        if (purpose != OTP.OtpPurpose.Registration) return new OtpResult { Success = false };
        var otpID = await _db.GetValidOtpIdAsync(email, purpose, otpCode);

        if (otpID != null)
        {
            var markVerified = await _db.MarkOtpVerifiedAsync(otpID);
            if (markVerified)
            {
                return new OtpResult { Success = true };
            }
        }
        else
        {
            return new OtpResult { Success = false };
        }

        return new OtpResult { Success = false };

    }


    public async Task<OtpResult> VerifyResetPassOTP(string email, string otpCode, OTP.OtpPurpose purpose)
    {
        if (purpose != OTP.OtpPurpose.PasswordReset) return new OtpResult { Success = false };
        var otpID = await _db.GetValidOtpIdAsync(email, purpose, otpCode);

        if (otpID != null)
        {
            var markVerified = await _db.MarkOtpVerifiedAsync(otpID);
            if (markVerified)
            {
                return new OtpResult { Success = true };
            }
        }
        else
        {
            return new OtpResult { Success = false };
        }

        return new OtpResult { Success = false };

    }



}



//BÄƒm máº­t kháº©u má»™t chiá»u báº±ng thÆ° viá»‡n chuáº©n BCrypt.Net (HashPassword khi táº¡o, Verify khi Ä‘á»‘i chiáº¿u).
//Kiá»ƒm tra cháº·t cháº½ Ä‘á»™ dÃ i, Ä‘á»‹nh dáº¡ng regex tÃªn ngÆ°á»i dÃ¹ng (^[a-zA-Z0-9_]{3,20}$) vÃ  email há»£p lá»‡.   
//Luá»“ng OTP: sinh ngáº«u nhiÃªn 6 chá»¯ sá»‘, quy Ä‘á»‹nh thá»i háº¡n hiá»‡u lá»±c Ä‘Ãºng 5 phÃºt (DateTime.UtcNow.AddMinutes(5)) vÃ  in ra console rÃµ rÃ ng Ä‘á»ƒ phá»¥c vá»¥ demo.
