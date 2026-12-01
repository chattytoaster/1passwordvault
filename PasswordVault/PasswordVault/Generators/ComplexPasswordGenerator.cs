using System.Security.Cryptography;
using System.Text;

namespace PasswordVault.Generators;

public class ComplexPasswordGenerator : IPasswordGenerator
{
    public string Name => "Сложный (символы, цифры, регистр)";
    public string Description => "Заглавные и строчные буквы, цифры и спецсимволы (!@#$%^&*)";

    private const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
    private const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Digits = "0123456789";
    private const string Specials = "!@#$%^&*()_+-=[]{}|;:,.<>?";

    public string Generate(int length)
    {
        if (length < 4) length = 4;

        string allChars = Lowercase + Uppercase + Digits + Specials;
        var result = new StringBuilder();

        result.Append(Lowercase[RandomNumberGenerator.GetInt32(Lowercase.Length)]);
        result.Append(Uppercase[RandomNumberGenerator.GetInt32(Uppercase.Length)]);
        result.Append(Digits[RandomNumberGenerator.GetInt32(Digits.Length)]);
        result.Append(Specials[RandomNumberGenerator.GetInt32(Specials.Length)]);

        for (int i = 4; i < length; i++)
        {
            result.Append(allChars[RandomNumberGenerator.GetInt32(allChars.Length)]);
        }

        char[] chars = result.ToString().ToCharArray();
        for (int i = chars.Length - 1; i > 0; i--)
        {
            int j = RandomNumberGenerator.GetInt32(i + 1);
            (chars[i], chars[j]) = (chars[j], chars[i]);
        }

        return new string(chars);
    }
}
