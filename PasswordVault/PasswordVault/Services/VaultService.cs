using PasswordVault.Models;
using PasswordVault.Repositories;

namespace PasswordVault.Services;

public class VaultService
{
    private readonly IVaultRepository _repository;
    private List<AccountEntry> _accounts = new();

    public VaultService(IVaultRepository repository)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
    }

    public List<AccountEntry> GetAllAccounts()
    {
        return new List<AccountEntry>(_accounts);
    }

    public void LoadAccounts()
    {
        _accounts = _repository.Load();
    }

    public void SaveAccounts()
    {
        _repository.Save(_accounts);
    }

    public void AddAccount(AccountEntry account)
    {
        if (account == null)
            throw new ArgumentNullException(nameof(account), "Учётная запись не может быть пустой.");

        _accounts.Add(account);
    }

    public bool DeleteAccount(Guid id)
    {
        AccountEntry? item = _accounts.FirstOrDefault(a => a.Id == id);
        if (item != null)
        {
            _accounts.Remove(item);
            return true;
        }
        return false;
    }

    public void UpdateAccount(AccountEntry updated)
    {
        if (updated == null)
            throw new ArgumentNullException(nameof(updated));

        AccountEntry? existing = _accounts.FirstOrDefault(a => a.Id == updated.Id);
        if (existing == null)
            throw new InvalidOperationException("Учётная запись не найдена.");

        existing.Title = updated.Title;
        existing.Login = updated.Login;
        existing.Password = updated.Password;
        existing.Url = updated.Url;
        existing.Notes = updated.Notes;
    }

    public List<AccountEntry> Search(string query)
    {
        IEnumerable<AccountEntry> items = _accounts;

        if (!string.IsNullOrWhiteSpace(query))
        {
            string clean = query.Trim().ToLowerInvariant();
            items = items.Where(a =>
                a.Title.ToLowerInvariant().Contains(clean) ||
                a.Login.ToLowerInvariant().Contains(clean) ||
                a.Url.ToLowerInvariant().Contains(clean) ||
                a.Notes.ToLowerInvariant().Contains(clean));
        }

        return items.ToList();
    }

    public (int Total, int WeakCount, int MediumCount, int StrongCount) GetSecuritySummary()
    {
        int weak = 0;
        int medium = 0;
        int strong = 0;

        foreach (AccountEntry acc in _accounts)
        {
            var (strength, _, _) = PasswordAuditor.Evaluate(acc.Password);
            if (strength is PasswordStrength.VeryWeak or PasswordStrength.Weak)
            {
                weak++;
            }
            else if (strength is PasswordStrength.Medium)
            {
                medium++;
            }
            else
            {
                strong++;
            }
        }

        return (_accounts.Count, weak, medium, strong);
    }
}
