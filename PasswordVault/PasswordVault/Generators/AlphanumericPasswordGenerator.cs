using System.Security.Cryptography;
using System.Text;

namespace PasswordVault.Generators;

public class AlphanumericPasswordGenerator : IPasswordGenerator
{
    public string Name => "Буквенно-цифровой (без спецсимволов)";
    public string Description => "Буквы разного регистра и цифры, удобен для мобильного ввода";

    private const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
    private const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
    private const string Digits = "0123456789";

    public string Generate(int length)
    {
        if (length < 3) length = 3;

        string allChars = Lowercase + Uppercase + Digits;
        var result = new StringBuilder();

        result.Append(Lowercase[RandomNumberGenerator.GetInt32(Lowercase.Length)]);
        result.Append(Uppercase[RandomNumberGenerator.GetInt32(Uppercase.Length)]);
        result.Append(Digits[RandomNumberGenerator.GetInt32(Digits.Length)]);

        for (int i = 3; i < length; i++)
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
