using System.Windows;
using System.Windows.Controls;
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
        dgAccounts.ItemsSource = null;
        dgAccounts.ItemsSource = _vaultService.GetAllAccounts();
    }

    private void DgAccounts_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (dgAccounts.SelectedItem is AccountEntry selected)
        {
            _selectedAccount = selected;
            lblFormHeader.Text = "Редактировать запись";
            txtTitle.Text = selected.Title;
            txtLogin.Text = selected.Login;
            txtPassword.Text = selected.Password;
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
        txtPassword.Clear();
        txtUrl.Clear();
        txtNotes.Clear();

        btnAdd.IsEnabled = true;
        btnUpdate.IsEnabled = false;
        dgAccounts.SelectedItem = null;
    }

    private void BtnAdd_Click(object sender, RoutedEventArgs e)
    {
        try
        {
            var account = new AccountEntry(
                txtTitle.Text,
                txtLogin.Text,
                txtPassword.Text,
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
            _selectedAccount.Password = txtPassword.Text;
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
        txtPassword.Text = generator.Generate(length);
    }
}
