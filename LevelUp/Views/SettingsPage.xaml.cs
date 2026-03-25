using LevelUp.Services;

namespace LevelUp.Views;

public partial class SettingsPage : ContentPage
{
    private readonly AuthService _authService = AuthService.Instance;
    private string _currentUsername;

    public SettingsPage(string username)
    {
        InitializeComponent();
        _currentUsername = username;
    }

    private async void OnChangeUsernameClicked(object sender, EventArgs e)
    {
        HideMessages();

        if (string.IsNullOrWhiteSpace(NewUsernameEntry.Text))
        {
            ShowError("Fyll i ett nytt användarnamn!");
            return;
        }

        bool success = _authService.ChangeUsername(
            _currentUsername,
            NewUsernameEntry.Text.Trim());

        if (success)
        {
            _currentUsername = NewUsernameEntry.Text.Trim().ToLower();
            NewUsernameEntry.Text = string.Empty;
            ShowSuccess("Användarnamn ändrat!");
        }
        else
        {
            ShowError("Användarnamnet är redan taget!");
        }
    }

    private async void OnChangePasswordClicked(object sender, EventArgs e)
    {
        HideMessages();

        if (string.IsNullOrWhiteSpace(OldPasswordEntry.Text) ||
            string.IsNullOrWhiteSpace(NewPasswordEntry.Text))
        {
            ShowError("Fyll i alla fält!");
            return;
        }

        if (NewPasswordEntry.Text.Length < 6)
        {
            ShowError("Lösenordet måste vara minst 6 tecken!");
            return;
        }

        bool success = _authService.ChangePassword(
            _currentUsername,
            OldPasswordEntry.Text,
            NewPasswordEntry.Text);

        if (success)
        {
            OldPasswordEntry.Text = string.Empty;
            NewPasswordEntry.Text = string.Empty;
            ShowSuccess("Lösenord ändrat!");
        }
        else
        {
            ShowError("Fel nuvarande lösenord!");
        }
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert(
            "Logga ut",
            "Är du säker på att du vill logga ut?",
            "Ja", "Avbryt");

        if (confirm)
            Application.Current.MainPage = new NavigationPage(new LoginPage());
    }

    private async void OnDeleteAccountClicked(object sender, EventArgs e)
    {
        bool confirm = await DisplayAlert(
            "Radera konto",
            "Är du säker? All data raderas permanent!",
            "Radera", "Avbryt");

        if (confirm)
        {
            _authService.DeleteAccount(_currentUsername);
            Application.Current.MainPage = new NavigationPage(new LoginPage());
        }
    }

    private void OnEyeOldClicked(object sender, EventArgs e)
    {
        OldPasswordEntry.IsPassword = !OldPasswordEntry.IsPassword;
        EyeOldButton.TextColor = OldPasswordEntry.IsPassword
            ? Color.FromArgb("#777777")
            : Color.FromArgb("#A855F7");
    }

    private void OnEyeNewClicked(object sender, EventArgs e)
    {
        NewPasswordEntry.IsPassword = !NewPasswordEntry.IsPassword;
        EyeNewButton.TextColor = NewPasswordEntry.IsPassword
            ? Color.FromArgb("#777777")
            : Color.FromArgb("#A855F7");
    }

    void ShowError(string msg)
    {
        ErrorLabel.Text = msg;
        ErrorLabel.IsVisible = true;
        SuccessLabel.IsVisible = false;
    }

    void ShowSuccess(string msg)
    {
        SuccessLabel.Text = msg;
        SuccessLabel.IsVisible = true;
        ErrorLabel.IsVisible = false;
    }

    void HideMessages()
    {
        ErrorLabel.IsVisible = false;
        SuccessLabel.IsVisible = false;
    }
}