namespace PasswordVault.Generators;

public interface IPasswordGenerator
{
    string Name { get; }
    string Description { get; }
    string Generate(int length);
}
