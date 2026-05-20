using SchoolPickupApp.Views;

namespace SchoolPickupApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MainPage = new NavigationPage(new LoginPage());
    }
}
