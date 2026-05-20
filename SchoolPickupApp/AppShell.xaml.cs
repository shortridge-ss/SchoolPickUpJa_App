using SchoolPickupApp.Services;
using SchoolPickupApp.Views;

namespace SchoolPickupApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            LoadUserEmail();
            
            Routing.RegisterRoute("login", typeof(LoginPage));
            Routing.RegisterRoute("register", typeof(RegisterPage));
            Routing.RegisterRoute("dashboard", typeof(DashboardPage));
            Routing.RegisterRoute("bookride", typeof(BookRidePage));
            Routing.RegisterRoute("children", typeof(ChildrenPage));
            Routing.RegisterRoute("history", typeof(RideHistoryPage));
            Routing.RegisterRoute("track", typeof(TrackRidePage));
            Routing.RegisterRoute("settings", typeof(SettingsPage));
            Routing.RegisterRoute("profile", typeof(ProfilePage));
            Routing.RegisterRoute("help", typeof(HelpPage));
            Routing.RegisterRoute("logout", typeof(LogoutPage));
        }
        
        private async void LoadUserEmail()
        {
            var user = await DataService.GetCurrentUserAsync();
            if (user != null && UserEmailLabel != null)
            {
                UserEmailLabel.Text = user.Email;
            }
        }
    }
}
