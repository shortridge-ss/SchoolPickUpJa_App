using SchoolPickupApp_New.Models;
using SchoolPickupApp_New.Services;

namespace SchoolPickupApp_New.Views
{
    public partial class BookRidePage : ContentPage
    {
        private List<Child> _children = new();
        
        public BookRidePage()
        {
            InitializeComponent();
            PickupDatePicker.MinimumDate = DateTime.Today;
            PickupTimePicker.Time = new TimeSpan(15, 0, 0);
            
            BookButton.Clicked += OnBookClicked;
        }
        
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadChildrenAsync();
        }
        
        private async Task LoadChildrenAsync()
        {
            _children = await DataService.GetChildrenAsync();
            ChildPicker.Items.Clear();
            
            if (_children.Count > 0)
            {
                foreach (var child in _children)
                {
                    ChildPicker.Items.Add($"{child.Name} (Age {child.Age}, {child.Grade})");
                }
                ChildPicker.SelectedIndex = 0;
            }
            else
            {
                ChildPicker.Items.Add("No children - add one first");
            }
        }
        
        private async void OnBookClicked(object sender, EventArgs e)
        {
            if (_children.Count == 0 || ChildPicker.SelectedIndex < 0)
            {
                await DisplayAlert("Error", "Please add a child first", "OK");
                return;
            }
            
            if (string.IsNullOrWhiteSpace(PickupLocationEntry.Text) || string.IsNullOrWhiteSpace(DropoffLocationEntry.Text))
            {
                await DisplayAlert("Error", "Please enter pickup and dropoff addresses", "OK");
                return;
            }
            
            var selectedChild = _children[ChildPicker.SelectedIndex];
            var pickupDateTime = PickupDatePicker.Date.Add(PickupTimePicker.Time);
            
            var trip = new Trip
            {
                Id = Guid.NewGuid().ToString(),
                ChildId = selectedChild.Id,
                ChildName = selectedChild.Name,
                PickupTime = pickupDateTime,
                PickupLocation = PickupLocationEntry.Text,
                DropoffLocation = DropoffLocationEntry.Text,
                Status = "Pending",
                Fare = 8.50m,
                CreatedAt = DateTime.Now
            };
            
            await DataService.SaveTripAsync(trip);
            await DisplayAlert("Success", $"Ride booked for {selectedChild.Name} at {pickupDateTime:hh:mm tt}", "OK");
            await Navigation.PopAsync();
        }
    }
}

