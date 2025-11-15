using FarmRegistry.Core.DTOs;
using FarmRegistry.Core.Entities;
using FarmRegistry.Core.Services;
using FarmRegistry.Maui.ViewModels;
using System.Collections.ObjectModel;
using System.Linq;

namespace FarmRegistry.Maui.Pages;

public partial class FarmersPage : ContentPage
{
    private readonly FarmerService _farmerService;
 
    public FarmersPage(FarmersViewModel viewModel, FarmerService farmerService)
    {
        InitializeComponent();
        _farmerService = farmerService;
       
        BindingContext = viewModel;
    }

    private async void OnEditFarmerClicked(object sender, EventArgs e)
    {
        System.Diagnostics.Debug.WriteLine($"Sender type: {sender?.GetType().Name}");
        if (sender is Button button && button.CommandParameter is GetFarmerDto farmerToEdit)
        {
            // Collect farmer details through prompts
            string firstName = await DisplayPromptAsync("Edit Farmer", "First Name:", initialValue: farmerToEdit.FirstName);
            if (string.IsNullOrWhiteSpace(firstName))
            {
                await DisplayAlert("Error", "First name cannot be empty", "OK");
                return;
            }

            string lastName = await DisplayPromptAsync("Edit Farmer", "Last Name:", initialValue: farmerToEdit.LastName);
            if (string.IsNullOrWhiteSpace(lastName))
            {
                await DisplayAlert("Error", "Last name cannot be empty", "OK");
                return;
            }

            string phoneNumber = await DisplayPromptAsync("Edit Farmer", "Phone Number:", initialValue: farmerToEdit.PhoneNumber, keyboard: Keyboard.Telephone);
            string nin = await DisplayPromptAsync("Edit Farmer", "NIN:", initialValue: farmerToEdit.NIN);
            string bvn = await DisplayPromptAsync("Edit Farmer", "BVN:", initialValue: farmerToEdit.BVN);
            string gender = await DisplayPromptAsync("Edit Farmer", "Gender (M/F):", initialValue: farmerToEdit.Gender);

            try
            {
                var dto = new UpdateFarmerDto
                {
                    Id = farmerToEdit.Id,
                    FirstName = firstName.Trim(),
                    LastName = lastName.Trim(),
                    PhoneNumber = phoneNumber?.Trim(),
                    NIN = nin?.Trim(),
                    BVN = bvn?.Trim(),
                    Gender = gender?.Trim()
                };

                bool success = await _farmerService.UpdateFarmerAsync(dto);

                if (success)
                {
                    // Update local collection
                    var vm = BindingContext as FarmersViewModel;
                    var index = vm.Farmers.IndexOf(farmerToEdit);
                    if (index != -1)
                    {
                        farmerToEdit.FirstName = dto.FirstName;
                        farmerToEdit.LastName = dto.LastName;
                        farmerToEdit.NIN = dto.NIN;
                        farmerToEdit.BVN = dto.BVN;
                        farmerToEdit.Gender = dto.Gender;
                        farmerToEdit.PhoneNumber = dto.PhoneNumber;
                        vm.Farmers[index] = farmerToEdit;
                    }

                    await DisplayAlert("Success", "Farmer updated successfully", "OK");
                }
                else
                {
                    await DisplayAlert("Error", "Farmer not found", "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to update farmer: {ex.Message}", "OK");
            }
        }
    }
}