using SchoolPickupApp_New.Views;

namespace SchoolPickupApp_New;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
        MainPage = new NavigationPage(new LoginPage());
    }
}
