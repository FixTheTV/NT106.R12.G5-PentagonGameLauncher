using System;
using System.Collections.Generic;
using System.Net.Mail;

namespace PentagonLauncher.Launcher.Validation;

public static class EmailAddressValidator
{
    // Những domain dễ gõ nhầm và domain được đề xuất.
    private static readonly Dictionary<string, string> CommonDomainTypos =
        new(StringComparer.OrdinalIgnoreCase)
        {
            { "gmal.com", "gmail.com" },
            { "gmai.com", "gmail.com" },
            { "gmial.com", "gmail.com" },
            { "gamil.com", "gmail.com" },
            { "gmail.con", "gmail.com" },
            { "gmail.co", "gmail.com" },

            { "outlok.com", "outlook.com" },
            { "outlook.con", "outlook.com" },

            { "yaho.com", "yahoo.com" },
            { "yahoo.con", "yahoo.com" }
        };

    public static bool IsValid(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return false;
        }

        string trimmedEmail = email.Trim();

        // Kiểm tra email có thể được phân tích thành địa chỉ mail hay không.
        if (!MailAddress.TryCreate(trimmedEmail, out var address))
        {
            return false;
        }

        // Không cho phép dạng có tên hiển thị:
        // Ví dụ: "Hieu <hieu@example.com>"
        if (!string.Equals(address.Address, trimmedEmail, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        // Chính sách của project: domain email phải có ít nhất một dấu chấm,
        // ví dụ gmail.com
        string domain = address.Host;

        if (!domain.Contains('.') || domain.StartsWith('.') || domain.EndsWith('.'))
        {
            return false;
        }

        return true;
    }

    public static string? GetSuggestedEmail(string? email)
    {
        if (!IsValid(email))
        {
            return null;
        }

        string trimmedEmail = email!.Trim();

        if (!MailAddress.TryCreate(trimmedEmail, out var address))
        {
            return null;
        }

        if (!CommonDomainTypos.TryGetValue(address.Host, out string? suggestedDomain))
        {
            return null;
        }

        // Giữ nguyên phần trước @; chỉ gợi ý thay domain.
        return $"{address.User}@{suggestedDomain}";
    }
}