using Microsoft.Maui.Controls;
using SchoolPickupApp_New.Services;

namespace SchoolPickupApp_New.Views
{
    public partial class LoginPage : ContentPage
    {
        public LoginPage()
        {
            InitializeComponent();
            LoginButton.Clicked += OnLoginClicked;
            RegisterLink.GestureRecognizers.Add(new TapGestureRecognizer { Command = new Command(OnRegisterTapped) });
        }
        
        private async void OnLoginClicked(object sender, EventArgs e)
        {
            var email = EmailEntry?.Text?.Trim();
            var password = PasswordEntry?.Text;
            
            if (string.IsNullOrWhiteSpace(email))
            {
                await DisplayAlert("Error", "Please enter your email", "OK");
                return;
            }
            
            var user = await DataService.LoginAsync(email, password ?? "");
            if (user != null)
            {
                Application.Current.MainPage = new AppShell();
            }
            else
            {
                await DisplayAlert("Error", "Invalid email or password", "OK");
            }
        }
        
        private async void OnRegisterTapped()
        {
            await Navigation.PushAsync(new RegisterPage());
        }
    }
}

