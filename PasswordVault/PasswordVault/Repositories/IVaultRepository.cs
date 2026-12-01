using PasswordVault.Models;

namespace PasswordVault.Repositories;

public interface IVaultRepository
{
    void Save(List<AccountEntry> accounts);
    List<AccountEntry> Load();
}
