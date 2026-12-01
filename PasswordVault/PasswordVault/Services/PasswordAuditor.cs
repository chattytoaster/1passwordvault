using System.Text.RegularExpressions;
using PasswordVault.Models;

namespace PasswordVault.Services;

public static class PasswordAuditor
{
    public static (PasswordStrength Strength, int Score, string Description) Evaluate(string password)
    {
        if (string.IsNullOrEmpty(password))
            return (PasswordStrength.VeryWeak, 0, "Пароль пустой");

        int score = 0;

        if (password.Length >= 8) score += 20;
        if (password.Length >= 12) score += 15;
        if (password.Length >= 16) score += 15;

        bool hasLower = Regex.IsMatch(password, "[a-zа-я]");
        bool hasUpper = Regex.IsMatch(password, "[A-ZА-Я]");
        bool hasDigits = Regex.IsMatch(password, "[0-9]");
        bool hasSpecial = Regex.IsMatch(password, @"[!@#$%^&*()_+\-=\[\]{}|;:,.<>?/\\~`]");

        if (hasLower) score += 12;
        if (hasUpper) score += 13;
        if (hasDigits) score += 12;
        if (hasSpecial) score += 13;

        score = Math.Clamp(score, 0, 100);

        PasswordStrength strength = score switch
        {
            < 30 => PasswordStrength.VeryWeak,
            < 50 => PasswordStrength.Weak,
            < 70 => PasswordStrength.Medium,
            < 88 => PasswordStrength.Strong,
            _ => PasswordStrength.VeryStrong
        };

        string description = strength switch
        {
            PasswordStrength.VeryWeak => "Очень слабый",
            PasswordStrength.Weak => "Слабый",
            PasswordStrength.Medium => "Средний",
            PasswordStrength.Strong => "Надёжный",
            PasswordStrength.VeryStrong => "Очень надёжный",
            _ => "Неизвестно"
        };

        return (strength, score, description);
    }
}
