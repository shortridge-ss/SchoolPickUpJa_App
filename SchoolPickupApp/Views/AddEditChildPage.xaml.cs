using Microsoft.Maui.Controls;
using SchoolPickupApp.Models;
using SchoolPickupApp.Services;

namespace SchoolPickupApp.Views
{
    public partial class AddEditChildPage : ContentPage
    {
        private Child _editingChild;
        private bool _isEditMode;
        
        public AddEditChildPage(Child child = null)
        {
            InitializeComponent();
            
            // Setup grade picker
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
                // EDIT MODE - preserve the existing child with its ID
                _isEditMode = true;
                _editingChild = child;
                Title = "Edit Child";
                DeleteButton.IsVisible = true;
                
                // Load existing data into form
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
                // ADD MODE - create new child with new ID
                _isEditMode = false;
                _editingChild = new Child { Id = Guid.NewGuid().ToString() };
                Title = "Add Child";
                DeleteButton.IsVisible = false;
            }
        }
        
        private async void OnSaveClicked(object sender, EventArgs e)
        {
            try
            {
                // Validation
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
                
                if (GradePicker.SelectedIndex == -1)
                {
                    await DisplayAlert("Error", "Please select a grade", "OK");
                    return;
                }
                
                // Update child object with form data (preserving ID for edit mode)
                _editingChild.Name = NameEntry.Text;
                _editingChild.Age = age;
                _editingChild.Grade = GradePicker.SelectedItem?.ToString() ?? "";
                _editingChild.SchoolName = SchoolEntry.Text ?? "";
                _editingChild.PickupAddress = PickupAddressEntry.Text ?? "";
                _editingChild.DropoffAddress = DropoffAddressEntry.Text ?? "";
                _editingChild.SpecialInstructions = InstructionsEditor.Text ?? "";
                
                var user = await DataService.GetCurrentUserAsync();
                if (user != null) _editingChild.ParentEmail = user.Email;
                
                // Save (insert or replace - uses PrimaryKey to determine update vs insert)
                await DataService.SaveChildAsync(_editingChild);
                
                await DisplayAlert("Success", _isEditMode ? "Child updated successfully" : "Child added successfully", "OK");
                await Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Save failed: {ex.Message}", "OK");
            }
        }
        
        private async void OnDeleteClicked(object sender, EventArgs e)
        {
            try
            {
                bool confirm = await DisplayAlert("Delete", $"Delete {_editingChild.Name}?", "Yes", "No");
                if (confirm)
                {
                    await DataService.DeleteChildAsync(_editingChild.Id);
                    await DisplayAlert("Success", "Child deleted successfully", "OK");
                    await Navigation.PopAsync();
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Delete failed: {ex.Message}", "OK");
            }
        }
    }
}
