using Microsoft.Maui.Controls;
using SchoolPickupApp_New.Services;
using SchoolPickupApp_New.Models;

namespace SchoolPickupApp_New.Views
{
    public partial class DashboardPage : ContentPage
    {
        public DashboardPage()
        {
            InitializeComponent();
            BookRideButton.Clicked += OnBookRideClicked;
            ChildrenButton.Clicked += OnChildrenClicked;
            RidesButton.Clicked += OnHistoryClicked;
        }
        
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadDataAsync();
        }
        
        private async Task LoadDataAsync()
        {
            try
            {
                var user = await DataService.GetCurrentUserAsync();
                if (user != null)
                {
                    WelcomeLabel.Text = $"Welcome, {user.FullName}";
                }
                
                var allTrips = await DataService.GetTripsAsync();
                TotalRidesLabel.Text = allTrips.Count.ToString();
                PendingRidesLabel.Text = allTrips.Count(t => t.Status == "Pending").ToString();
                
                var children = await DataService.GetChildrenAsync();
                ChildrenCountLabel.Text = children.Count.ToString();
                
                var recentTrips = allTrips.OrderByDescending(t => t.PickupTime).Take(5).ToList();
                RecentTripsView.ItemsSource = recentTrips;
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Dashboard error: {ex.Message}");
            }
        }
        
        private async void OnBookRideClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new BookRidePage());
        }
        
        private async void OnChildrenClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ChildrenPage());
        }
        
        private async void OnHistoryClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RideHistoryPage());
        }
    }
}

