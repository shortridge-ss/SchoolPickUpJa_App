using Microsoft.Maui.Controls;

namespace SchoolPickupApp_New.Views
{
    public partial class TestPage : ContentPage
    {
        public TestPage()
        {
            Content = new VerticalStackLayout
            {
                Children = {
                    new Label { 
                        Text = "Test Page Loaded Successfully!", 
                        FontSize = 24,
                        HorizontalOptions = LayoutOptions.Center,
                        VerticalOptions = LayoutOptions.Center
                    },
                    new Button {
                        Text = "Go Back",
                        Command = new Command(async () => await Navigation.PopAsync())
                    }
                }
            };
        }
    }
}

