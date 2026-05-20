using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using SchoolPickupApp.Models;
using SchoolPickupApp.Services;

namespace SchoolPickupApp.Views
{
    public partial class RideHistoryPage : ContentPage
    {
        private ObservableCollection<Trip> _rides;
        
        public RideHistoryPage()
        {
            InitializeComponent();
            _rides = new ObservableCollection<Trip>();
            RidesView.ItemsSource = _rides;
            
            RefreshButton.Clicked += OnRefreshClicked;
            BookRideButton.Clicked += OnBookRideClicked;
        }
        
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadRidesAsync();
        }
        
        private async Task LoadRidesAsync()
        {
            var rides = await DataService.GetTripsAsync();
            _rides.Clear();
            foreach (var ride in rides.OrderByDescending(r => r.PickupTime))
            {
                _rides.Add(ride);
            }
        }
        
        private async void OnRefreshClicked(object sender, EventArgs e)
        {
            await LoadRidesAsync();
            await DisplayAlert("Refreshed", $"Loaded {_rides.Count} rides", "OK");
        }
        
        // Edit button - shows action sheet with options
        private async void OnEditClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var trip = button?.CommandParameter as Trip;
            if (trip != null)
            {
                if (trip.Status == "Pending")
                {
                    var action = await DisplayActionSheet(
                        $"Ride: {trip.ChildName}", 
                        "Cancel", 
                        null,
                        "Cancel Ride", 
                        "Mark as Completed");
                    
                    switch (action)
                    {
                        case "Cancel Ride":
                            await DataService.UpdateTripStatusAsync(trip.Id, "Cancelled");
                            await LoadRidesAsync();
                            await DisplayAlert("Success", "Ride cancelled successfully", "OK");
                            break;
                        case "Mark as Completed":
                            await DataService.UpdateTripStatusAsync(trip.Id, "Completed");
                            await LoadRidesAsync();
                            await DisplayAlert("Success", "Ride marked as completed", "OK");
                            break;
                    }
                }
                else
                {
                    await DisplayAlert("Info", $"This ride is already {trip.Status}. Cannot edit.", "OK");
                }
            }
        }
        
        // Delete button - deletes ride completely
        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var trip = button?.CommandParameter as Trip;
            if (trip != null)
            {
                bool confirm = await DisplayAlert(
                    "Delete Ride", 
                    $"Are you sure you want to delete the ride for {trip.ChildName} on {trip.PickupTime:MMM dd, yyyy}?\n\nThis action cannot be undone.",
                    "Yes, Delete", 
                    "Cancel");
                
                if (confirm)
                {
                    await DataService.DeleteTripAsync(trip.Id);
                    await LoadRidesAsync();
                    await DisplayAlert("Success", "Ride deleted successfully", "OK");
                }
            }
        }
        
        private async void OnBookRideClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new BookRidePage());
        }
    }
}
