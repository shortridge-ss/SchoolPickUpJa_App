using Microsoft.Maui.Controls;
using SchoolPickupApp.Services;

namespace SchoolPickupApp.Views
{
    public partial class LogoutPage : ContentPage
    {
        public LogoutPage()
        {
            InitializeComponent();
            this.Loaded += OnLoaded;
        }
        
        private async void OnLoaded(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Logout", "Are you sure you want to logout?", "Yes", "No");
            if (confirm)
            {
                await DataService.LogoutAsync();
                Application.Current.MainPage = new NavigationPage(new LoginPage());
            }
            else
            {
                await Shell.Current.GoToAsync("//dashboard");
            }
        }
    }
}
