using System.Security.Cryptography;
using System.Text;

namespace PasswordVault.Generators;

public class PinCodeGenerator : IPasswordGenerator
{
    public string Name => "ПИН-код (только цифры)";
    public string Description => "Цифровой код для банковских карт и быстрого доступа";

    private const string Digits = "0123456789";

    public string Generate(int length)
    {
        if (length < 4) length = 4;

        var result = new StringBuilder();
        for (int i = 0; i < length; i++)
        {
            result.Append(Digits[RandomNumberGenerator.GetInt32(Digits.Length)]);
        }

        return result.ToString();
    }
}
