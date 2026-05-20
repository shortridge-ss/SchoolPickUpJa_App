using Microsoft.Maui.Controls;

namespace SchoolPickupApp_New.Views
{
    public partial class TrackRidePage : ContentPage
    {
        public TrackRidePage()
        {
            InitializeComponent();
        }
        
        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}

