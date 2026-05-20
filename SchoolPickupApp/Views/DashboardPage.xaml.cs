using Microsoft.Maui.Controls;
using SchoolPickupApp.Services;
using SchoolPickupApp.Models;

namespace SchoolPickupApp.Views
{
    public partial class DashboardPage : ContentPage
    {
        public DashboardPage()
        {
            InitializeComponent();
            BookRideButton.Clicked += OnBookRideClicked;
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
                    WelcomeLabel.Text = $"Good morning, {user.FullName?.Split(' ')[0] ?? "Parent"}";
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
