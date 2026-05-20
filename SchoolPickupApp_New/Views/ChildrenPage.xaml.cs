using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using SchoolPickupApp_New.Models;
using SchoolPickupApp_New.Services;

namespace SchoolPickupApp_New.Views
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
            var children = await DataService.GetChildrenAsync();
            _children.Clear();
            foreach (var child in children)
            {
                _children.Add(child);
            }
        }
        
        private async void OnAddChildClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AddEditChildPage());
        }
        
        private async void OnEditClicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var child = button?.CommandParameter as Child;
            if (child != null)
            {
                await Navigation.PushAsync(new AddEditChildPage(child));
            }
        }
        
        private async void OnDeleteClicked(object sender, EventArgs e)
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
                }
            }
        }
    }
}

