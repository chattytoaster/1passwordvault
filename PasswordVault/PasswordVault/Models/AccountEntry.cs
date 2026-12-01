namespace PasswordVault.Models;

public class AccountEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();

    private string _title = string.Empty;
    private string _login = string.Empty;
    private string _password = string.Empty;
    private string _url = string.Empty;
    private string _notes = string.Empty;

    public string Title
    {
        get => _title;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Название сервиса не может быть пустым.");
            _title = value.Trim();
            UpdatedAt = DateTime.Now;
        }
    }

    public string Login
    {
        get => _login;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Логин или email не может быть пустым.");
            _login = value.Trim();
            UpdatedAt = DateTime.Now;
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new ArgumentException("Пароль не может быть пустым.");
            _password = value;
            UpdatedAt = DateTime.Now;
        }
    }

    public string Url
    {
        get => _url;
        set
        {
            _url = value?.Trim() ?? string.Empty;
            UpdatedAt = DateTime.Now;
        }
    }

    public string Notes
    {
        get => _notes;
        set
        {
            _notes = value?.Trim() ?? string.Empty;
            UpdatedAt = DateTime.Now;
        }
    }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public AccountEntry() { }

    public AccountEntry(string title, string login, string password, string url = "", string notes = "")
    {
        Title = title;
        Login = login;
        Password = password;
        Url = url;
        Notes = notes;
        CreatedAt = DateTime.Now;
        UpdatedAt = DateTime.Now;
    }
}
