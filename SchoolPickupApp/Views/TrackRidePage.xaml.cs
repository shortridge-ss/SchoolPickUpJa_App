using System.Linq;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Devices.Sensors;
using Microsoft.Maui.ApplicationModel;
using SchoolPickupApp.Models;
using SchoolPickupApp.Services;

namespace SchoolPickupApp.Views
{
    public partial class TrackRidePage : ContentPage
    {
        private Timer _updateTimer;
        private Trip _currentRide;
        private ApiService _apiService;
        
        public TrackRidePage()
        {
            InitializeComponent();
            _apiService = new ApiService();
            LiveLocationButton.Clicked += OnViewLocationClicked;
            BookRideButton.Clicked += OnBookRideClicked;
        }
        
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadActiveRideAsync();
            StartLocationUpdates();
        }
        
        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            _updateTimer?.Dispose();
        }
        
        private void StartLocationUpdates()
        {
            _updateTimer = new Timer(async _ =>
            {
                MainThread.BeginInvokeOnMainThread(async () =>
                {
                    await LoadActiveRideAsync();
                });
            }, null, 0, 5000);
        }
        
        private async Task LoadActiveRideAsync()
        {
            var activeTrips = await DataService.GetUpcomingTripsAsync();
            _currentRide = activeTrips.FirstOrDefault(t => t.Status == "Pending" || t.Status == "Confirmed");
            
            if (_currentRide != null)
            {
                NoRideFrame.IsVisible = false;
                LiveLocationButton.IsVisible = true;
                ActiveStatusLabel.Text = "Ride in Progress";
                
                ChildNameLabel.Text = _currentRide.ChildName;
                PickupTimeLabel.Text = _currentRide.PickupTime.ToString("MMM dd, yyyy hh:mm tt");
                PickupLocationLabel.Text = _currentRide.PickupLocation;
                DropoffLocationLabel.Text = _currentRide.DropoffLocation;
                StatusLabel.Text = _currentRide.Status;
                FareLabel.Text = $"JMD {_currentRide.Fare:F0}";
            }
            else
            {
                NoRideFrame.IsVisible = true;
                LiveLocationButton.IsVisible = false;
                ActiveStatusLabel.Text = "No Active Ride";
            }
        }
        
        private async void OnViewLocationClicked(object sender, EventArgs e)
        {
            // Simple message - service temporarily unavailable
            await DisplayAlert(
                "Live Tracking", 
                "Live location tracking is temporarily unavailable.\n\nPlease check back soon for real-time updates.\n\nFor assistance, contact support@schoolpickupja.com", 
                "OK");
        }
        
        private async void OnBookRideClicked(object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("//bookride");
        }
    }
}
