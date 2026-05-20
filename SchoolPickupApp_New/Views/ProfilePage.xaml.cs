using Microsoft.Maui.Controls;
using SchoolPickupApp_New.Services;

namespace SchoolPickupApp_New.Views
{
    public partial class ProfilePage : ContentPage
    {
        public ProfilePage()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }
        
        private async void OnLoaded(object sender, EventArgs e)
        {
            await LoadProfileAsync();
        }
        
        private async Task LoadProfileAsync()
        {
            var user = await DataService.GetCurrentUserAsync();
            if (user != null)
            {
                NameEntry.Text = user.FullName;
                EmailEntry.Text = user.Email;
                PhoneEntry.Text = user.Phone;
            }
        }
        
        private async void OnSaveClicked(object sender, EventArgs e)
        {
            var user = await DataService.GetCurrentUserAsync();
            if (user != null)
            {
                user.FullName = NameEntry.Text;
                user.Phone = PhoneEntry.Text;
                // Note: Password update would require re-authentication
                await DisplayAlert("Success", "Profile updated! (Password cannot be changed here)", "OK");
            }
        }
    }
}

