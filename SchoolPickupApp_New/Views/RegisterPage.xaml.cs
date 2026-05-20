using Microsoft.Maui.Controls;
using SchoolPickupApp_New.Models;
using SchoolPickupApp_New.Services;

namespace SchoolPickupApp_New.Views
{
    public partial class RegisterPage : ContentPage
    {
        public RegisterPage()
        {
            InitializeComponent();
            RegisterButton.Clicked += OnRegisterClicked;
            LoginLink.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(OnLoginTapped) });
        }
        
        private async void OnRegisterClicked(object sender, EventArgs e)
        {
            var fullName = FullNameEntry?.Text?.Trim();
            var email = EmailEntry?.Text?.Trim();
            var phone = PhoneEntry?.Text?.Trim();
            var password = PasswordEntry?.Text;
            var confirmPassword = ConfirmPasswordEntry?.Text;
            
            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert("Error", "Please fill all required fields", "OK");
                return;
            }
            
            if (password != confirmPassword)
            {
                await DisplayAlert("Error", "Passwords do not match", "OK");
                return;
            }
            
            var existingUser = await DataService.GetUserByEmailAsync(email);
            if (existingUser != null)
            {
                await DisplayAlert("Error", "Email already registered", "OK");
                return;
            }
            
            var user = await DataService.RegisterAsync(email, fullName, password, phone ?? "");
            if (user != null)
            {
                await DisplayAlert("Success", "Account created successfully!", "OK");
                Application.Current.MainPage = new AppShell();
            }
            else
            {
                await DisplayAlert("Error", "Registration failed", "OK");
            }
        }
        
        private async void OnLoginTapped()
        {
            await Navigation.PopAsync();
        }
    }
}

