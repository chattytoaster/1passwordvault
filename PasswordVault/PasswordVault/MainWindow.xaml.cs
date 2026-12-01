using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using PasswordVault.Generators;
using PasswordVault.Models;
using PasswordVault.Repositories;
using PasswordVault.Services;

namespace PasswordVault;

public partial class MainWindow : Window
{
    private readonly VaultService _vaultService;
    private readonly List<IPasswordGenerator> _generators;
    private AccountEntry? _selectedAccount;
    private bool _isPasswordHidden = false;

    public MainWindow()
    {
        InitializeComponent();

        IVaultRepository repository = new JsonVaultRepository("vault.json");
        _vaultService = new VaultService(repository);

        _generators = new List<IPasswordGenerator>
        {
            new ComplexPasswordGenerator(),
            new AlphanumericPasswordGenerator(),
            new PinCodeGenerator()
        };

        cbGenerators.ItemsSource = _generators;
        cbGenerators.DisplayMemberPath = "Name";
        cbGenerators.SelectedIndex = 0;

        try
        {
            _vaultService.LoadAccounts();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при загрузке сохранённых записей: {ex.Message}", "Предупреждение",
                MessageBoxButton.OK, MessageBoxImage.Warning);
        }

        RefreshTable();
        ClearForm();
    }

    private void RefreshTable()
    {
        string search = txtSearch.Text;
        var results = _vaultService.Search(search);
        dgAccounts.ItemsSource = null;
        dgAccounts.ItemsSource = results;

        var summary = _vaultService.GetSecuritySummary();
        tbTotalAccounts.Text = summary.Total.ToString();
        tbWeakAccounts.Text = summary.WeakCount.ToString();
        tbStrongAccounts.Text = summary.StrongCount.ToString();
    }

    private void DgAccounts_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgAccounts.SelectedItem is AccountEntry selected)
        {
            _selectedAccount = selected;
            lblFormHeader.Text = "Редактировать запись";
            txtTitle.Text = selected.Title;
            txtLogin.Text = selected.Login;
            SetPasswordText(selected.Password);
            txtUrl.Text = selected.Url;
            txtNotes.Text = selected.Notes;

            btnAdd.IsEnabled = false;
            btnUpdate.IsEnabled = true;
        }
    }

    private void ClearForm()
    {
        _selectedAccount = null;
        lblFormHeader.Text = "Добавить учетную запись";
        txtTitle.Clear();
        txtLogin.Clear();
        SetPasswordText(string.Empty);
        txtUrl.Clear();
        txtNotes.Clear();

        btnAdd.IsEnabled = true;
        btnUpdate.IsEnabled = false;
        dgAccounts.SelectedItem = null;
    }

    private void SetPasswordText(string password)
    {
        txtPassword.Text = password;
        pwdPassword.Password = password;
        UpdatePasswordStrength(password);
    }

    private string GetCurrentPassword()
    {
        return _isPasswordHidden ? pwdPassword.Password : txtPassword.Text;
    }

    private void UpdatePasswordStrength(string password)
    {
        var (strength, score, desc) = PasswordAuditor.Evaluate(password);
        pbStrength.Value = score;
        lblStrength.Text = $"{desc} ({score}%)";

        Brush color = score switch
        {
            < 50 => new SolidColorBrush(Color.FromRgb(220, 38, 38)),
            < 75 => new SolidColorBrush(Color.FromRgb(217, 119, 6)),
            _ => new SolidColorBrush(Color.FromRgb(22, 163, 74))
        };

        pbStrength.Foreground = color;
        lblStrength.Foreground = color;
    }

    private void TxtPassword_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (!_isPasswordHidden)
        {
            pwdPassword.Password = txtPassword.Text;
            UpdatePasswordStrength(txtPassword.Text);
        }
    }

    private void PwdPassword_PasswordChanged(object sender, RoutedEventArgs e)
    {
        if (_isPasswordHidden)
        {
            txtPassword.Text = pwdPassword.Password;
            UpdatePasswordStrength(pwdPassword.Password);
        }
    }

    private void BtnToggleEye_Click(object sender, RoutedEventArgs e)
    {
        _isPasswordHidden = !_isPasswordHidden;
        if (_isPasswordHidden)
        {
            pwdPassword.Password = txtPassword.Text;
            pwdPassword.Visibility = Visibility.Visible;
            txtPassword.Visibility = Visibility.Collapsed;
            btnToggleEye.Content = "🙈";
        }
        else
        {
            txtPassword.Text = pwdPassword.Password;
            txtPassword.Visibility = Visibility.Visible;
            pwdPassword.Visibility = Visibility.Collapsed;
            btnToggleEye.Content = "👁";
        }
    }

    private void BtnCopyPassword_Click(object sender, RoutedEventArgs e)
    {
        string password = GetCurrentPassword();
        if (string.IsNullOrEmpty(password))
        {
            MessageBox.Show("Поле пароля пустое.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        try
        {
            Clipboard.SetText(password);
            MessageBox.Show("Пароль успешно скопирован в буфер обмена!", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось скопировать пароль: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnOpenUrl_Click(object sender, RoutedEventArgs e)
    {
        string url = txtUrl.Text.Trim();
        if (string.IsNullOrEmpty(url))
        {
            MessageBox.Show("Поле URL не заполнено.", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (!url.StartsWith("http://") && !url.StartsWith("https://"))
        {
            url = "https://" + url;
        }

        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = url,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось открыть ссылку: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var account = new AccountEntry(
                txtTitle.Text,
                txtLogin.Text,
                GetCurrentPassword(),
                txtUrl.Text,
                txtNotes.Text
            );

            _vaultService.AddAccount(account);
            _vaultService.SaveAccounts();
            RefreshTable();
            ClearForm();
            MessageBox.Show("Запись успешно добавлена и сохранена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnUpdate_Click(object sender, RoutedEventArgs e)
    {
        if (_selectedAccount == null) return;

        try
        {
            _selectedAccount.Title = txtTitle.Text;
            _selectedAccount.Login = txtLogin.Text;
            _selectedAccount.Password = GetCurrentPassword();
            _selectedAccount.Url = txtUrl.Text;
            _selectedAccount.Notes = txtNotes.Text;

            _vaultService.UpdateAccount(_selectedAccount);
            _vaultService.SaveAccounts();
            RefreshTable();
            ClearForm();
            MessageBox.Show("Запись успешно обновлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Ошибка валидации", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnClear_Click(object sender, RoutedEventArgs e)
    {
        ClearForm();
    }

    private void BtnDelete_Click(object sender, RoutedEventArgs e)
    {
        if (dgAccounts.SelectedItem is not AccountEntry selected)
        {
            MessageBox.Show("Выберите запись для удаления в таблице.", "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var result = MessageBox.Show($"Вы действительно хотите удалить запись «{selected.Title}»?",
            "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
        {
            _vaultService.DeleteAccount(selected.Id);
            _vaultService.SaveAccounts();
            RefreshTable();
            ClearForm();
            MessageBox.Show("Запись удалена.", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void BtnSaveJson_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _vaultService.SaveAccounts();
            MessageBox.Show("Данные успешно сохранены в файл vault.json!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void BtnLoadJson_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            _vaultService.LoadAccounts();
            RefreshTable();
            ClearForm();
            MessageBox.Show("Данные успешно загружены из файла vault.json!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при загрузке: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void TxtSearch_TextChanged(object sender, TextChangedEventArgs e)
    {
        RefreshTable();
    }

    private void CbGenerators_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (cbGenerators.SelectedItem is IPasswordGenerator generator)
        {
            lblGeneratorDesc.Text = generator.Description;
        }
    }

    private void SliderLength_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (lblLengthValue != null)
        {
            lblLengthValue.Text = $"{(int)sliderLength.Value} символов";
        }
    }

    private void BtnGenerate_Click(object sender, RoutedEventArgs e)
    {
        if (cbGenerators.SelectedItem is not IPasswordGenerator generator)
            return;

        int length = (int)sliderLength.Value;
        string generatedPassword = generator.Generate(length);

        SetPasswordText(generatedPassword);
    }
}
