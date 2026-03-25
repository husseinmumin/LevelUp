using LevelUp.Services;

namespace LevelUp.Views;

public partial class LoginPage : ContentPage
{
    private readonly AuthService _authService = AuthService.Instance;

    public LoginPage()
    {
        InitializeComponent();
    }

    private async void OnLoginClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        if (string.IsNullOrWhiteSpace(UsernameEntry.Text) ||
            string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            ErrorLabel.Text = "Fyll i användarnamn och lösenord!";
            ErrorLabel.IsVisible = true;
            return;
        }

        bool success = _authService.Login(
            UsernameEntry.Text.Trim(),
            PasswordEntry.Text);

        if (success)
        {
            string username = UsernameEntry.Text.Trim().ToLower();
            Application.Current.MainPage = new NavigationPage(
                new AvatarMenu(username));
        }
        else
        {
            ErrorLabel.Text = "Fel användarnamn eller lösenord!";
            ErrorLabel.IsVisible = true;
        }
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage());
    }

    private void OnEyeClicked(object sender, EventArgs e)
    {
        PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
        EyeButton.TextColor = PasswordEntry.IsPassword
            ? Color.FromArgb("#777777")
            : Color.FromArgb("#A855F7");
    }
}