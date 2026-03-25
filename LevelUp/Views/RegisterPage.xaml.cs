using LevelUp.Services;
using System.Text.RegularExpressions;

namespace LevelUp.Views;

public partial class RegisterPage : ContentPage
{
    private readonly AuthService _authService = AuthService.Instance;

    // bokstäver och siffror
    private static readonly Regex UsernameRegex = new(@"^[a-zA-Z0-9]+$");

    // stor bokstav och en siffra
    private static readonly Regex PasswordRegex = new(@"^(?=.*[A-Z])(?=.*\d).+$");

    public RegisterPage()
    {
        InitializeComponent();
    }

    private async void OnCreateClicked(object sender, EventArgs e)
    {
        ErrorLabel.IsVisible = false;

        try
        {
            if (string.IsNullOrWhiteSpace(UsernameEntry.Text) ||
                string.IsNullOrWhiteSpace(PasswordEntry.Text))
            {
                ErrorLabel.Text = "Fyll i alla fält!";
                ErrorLabel.IsVisible = true;
                return;
            }

            
            if (!UsernameRegex.IsMatch(UsernameEntry.Text.Trim()))
            {
                ErrorLabel.Text = "Användarnamn får bara innehålla bokstäver och siffror!";
                ErrorLabel.IsVisible = true;
                return;
            }

            
            if (!PasswordRegex.IsMatch(PasswordEntry.Text))
            {
                ErrorLabel.Text = "Lösenordet måste ha minst en stor bokstav och en siffra!";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (PasswordEntry.Text != ConfirmPasswordEntry.Text)
            {
                ErrorLabel.Text = "Lösenorden matchar inte!";
                ErrorLabel.IsVisible = true;
                return;
            }

            if (PasswordEntry.Text.Length < 6)
            {
                ErrorLabel.Text = "Lösenordet måste vara minst 6 tecken!";
                ErrorLabel.IsVisible = true;
                return;
            }

            bool success = _authService.Register(
                UsernameEntry.Text.Trim(),
                PasswordEntry.Text);

            if (success)
            {
                await DisplayAlert("Klart!", "Konto skapat! Logga in nu.", "OK");
                await Navigation.PopAsync();
            }
            else
            {
                ErrorLabel.Text = "Användarnamnet är redan taget!";
                ErrorLabel.IsVisible = true;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Fel", $"Något gick fel: {ex.Message}", "OK");
        }
    }

    private void OnEyeClicked(object sender, EventArgs e)
    {
        PasswordEntry.IsPassword = !PasswordEntry.IsPassword;
        EyeButton.TextColor = PasswordEntry.IsPassword
            ? Color.FromArgb("#777777")
            : Color.FromArgb("#A855F7");
    }

    private void OnEyeConfirmClicked(object sender, EventArgs e)
    {
        ConfirmPasswordEntry.IsPassword = !ConfirmPasswordEntry.IsPassword;
        EyeConfirmButton.TextColor = ConfirmPasswordEntry.IsPassword
            ? Color.FromArgb("#777777")
            : Color.FromArgb("#A855F7");
    }
}