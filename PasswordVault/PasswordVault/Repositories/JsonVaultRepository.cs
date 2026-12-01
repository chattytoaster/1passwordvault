using System.IO;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;
using PasswordVault.Models;

namespace PasswordVault.Repositories;

public class JsonVaultRepository : IVaultRepository
{
    private readonly string _filePath;

    public JsonVaultRepository(string filePath = "vault.json")
    {
        _filePath = filePath;
    }

    public void Save(List<AccountEntry> accounts)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
        };

        string json = JsonSerializer.Serialize(accounts, options);
        File.WriteAllText(_filePath, json);
    }

    public List<AccountEntry> Load()
    {
        if (!File.Exists(_filePath))
            return new List<AccountEntry>();

        string json = File.ReadAllText(_filePath);
        if (string.IsNullOrWhiteSpace(json))
            return new List<AccountEntry>();

        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        return JsonSerializer.Deserialize<List<AccountEntry>>(json, options) ?? new List<AccountEntry>();
    }
}
