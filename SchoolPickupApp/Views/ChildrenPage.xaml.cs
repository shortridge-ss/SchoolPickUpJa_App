using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using SchoolPickupApp.Models;
using SchoolPickupApp.Services;

namespace SchoolPickupApp.Views
{
    public partial class ChildrenPage : ContentPage
    {
        private ObservableCollection<Child> _children;
        
        public ChildrenPage()
        {
            InitializeComponent();
            _children = new ObservableCollection<Child>();
            ChildrenView.ItemsSource = _children;
            
            AddChildButton.Clicked += OnAddChildClicked;
            if (EmptyAddButton != null)
                EmptyAddButton.Clicked += OnAddChildClicked;
        }
        
        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadChildrenAsync();
        }
        
        private async Task LoadChildrenAsync()
        {
            try
            {
                var children = await DataService.GetChildrenAsync();
                _children.Clear();
                foreach (var child in children)
                {
                    _children.Add(child);
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to load children: {ex.Message}", "OK");
            }
        }
        
        private async void OnAddChildClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AddEditChildPage());
        }
        
        private async void OnEditClicked(object sender, EventArgs e)
        {
            try
            {
                var button = sender as Button;
                var child = button?.CommandParameter as Child;
                if (child != null)
                {
                    // Pass the existing child for editing
                    await Navigation.PushAsync(new AddEditChildPage(child));
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Edit failed: {ex.Message}", "OK");
            }
        }
        
        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            try
            {
                var button = sender as Button;
                var child = button?.CommandParameter as Child;
                if (child != null)
                {
                    bool confirm = await DisplayAlert("Delete", $"Delete {child.Name}?", "Yes", "No");
                    if (confirm)
                    {
                        await DataService.DeleteChildAsync(child.Id);
                        await LoadChildrenAsync();
                        await DisplayAlert("Success", $"{child.Name} has been deleted.", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Delete failed: {ex.Message}", "OK");
            }
        }
    }
}
