using Microsoft.Maui.Controls;
using SchoolPickupApp_New.Models;
using SchoolPickupApp_New.Services;

namespace SchoolPickupApp_New.Views
{
    public partial class AddEditChildPage : ContentPage
    {
        private Child _editingChild;
        
        public AddEditChildPage(Child child = null)
        {
            InitializeComponent();
            
            GradePicker.Items.Add("Pre-K");
            GradePicker.Items.Add("Kindergarten");
            GradePicker.Items.Add("1st Grade");
            GradePicker.Items.Add("2nd Grade");
            GradePicker.Items.Add("3rd Grade");
            GradePicker.Items.Add("4th Grade");
            GradePicker.Items.Add("5th Grade");
            GradePicker.Items.Add("6th Grade");
            
            SaveButton.Clicked += OnSaveClicked;
            DeleteButton.Clicked += OnDeleteClicked;
            
            if (child != null)
            {
                _editingChild = child;
                Title = "Edit Child";
                DeleteButton.IsVisible = true;
                
                NameEntry.Text = child.Name;
                AgeEntry.Text = child.Age.ToString();
                SchoolEntry.Text = child.SchoolName;
                PickupAddressEntry.Text = child.PickupAddress;
                DropoffAddressEntry.Text = child.DropoffAddress;
                InstructionsEditor.Text = child.SpecialInstructions;
                
                var gradeIndex = GradePicker.Items.IndexOf(child.Grade);
                if (gradeIndex >= 0) GradePicker.SelectedIndex = gradeIndex;
            }
            else
            {
                _editingChild = new Child();
                Title = "Add Child";
            }
        }
        
        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameEntry.Text))
            {
                await DisplayAlert("Error", "Please enter child's name", "OK");
                return;
            }
            
            if (!int.TryParse(AgeEntry.Text, out int age) || age < 1 || age > 18)
            {
                await DisplayAlert("Error", "Please enter valid age (1-18)", "OK");
                return;
            }
            
            _editingChild.Name = NameEntry.Text;
            _editingChild.Age = age;
            _editingChild.Grade = GradePicker.SelectedItem?.ToString() ?? "";
            _editingChild.SchoolName = SchoolEntry.Text ?? "";
            _editingChild.PickupAddress = PickupAddressEntry.Text ?? "";
            _editingChild.DropoffAddress = DropoffAddressEntry.Text ?? "";
            _editingChild.SpecialInstructions = InstructionsEditor.Text ?? "";
            
            var user = await DataService.GetCurrentUserAsync();
            if (user != null) _editingChild.ParentEmail = user.Email;
            
            await DataService.SaveChildAsync(_editingChild);
            
            await DisplayAlert("Success", "Child saved successfully", "OK");
            await Navigation.PopAsync();
        }
        
        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert("Delete", $"Delete {_editingChild.Name}?", "Yes", "No");
            if (confirm)
            {
                await DataService.DeleteChildAsync(_editingChild.Id);
                await Navigation.PopAsync();
            }
        }
    }
}

