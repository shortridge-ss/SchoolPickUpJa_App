using System.Collections.ObjectModel;
using SchoolPickupApp_New.Models;
using SchoolPickupApp_New.Services;

namespace SchoolPickupApp_New.Views
{
    public partial class RideHistoryPage : ContentPage
    {
        private ObservableCollection<Trip> _rides;
        
        public RideHistoryPage()
        {
            InitializeComponent();
            _rides = new ObservableCollection<Trip>();
            RidesView.ItemsSource = _rides;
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
        
        private async void OnBookRideClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new BookRidePage());
        }
    }
}

