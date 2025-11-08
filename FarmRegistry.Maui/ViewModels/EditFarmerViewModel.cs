using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmRegistry.Core.DTOs;
using FarmRegistry.Core.Services;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmRegistry.Maui.ViewModels
{
    public partial class EditFarmerViewModel : ObservableObject
    {
        private readonly FarmerService _farmerService;

        [ObservableProperty]
        private int id;

        [ObservableProperty]
        private string firstName;

        [ObservableProperty]
        private string lastName;

        [ObservableProperty]
        private string nin;

        [ObservableProperty]
        private string bvn;

        [ObservableProperty]
        private string gender;

        [ObservableProperty]
        private string phoneNumber;

        [ObservableProperty]
        private bool isBusy;

       

        public EditFarmerViewModel(FarmerService farmerService)
        {
            _farmerService = farmerService;
        }

        public void LoadFarmer(UpdateFarmerDto farmer)
        {
            Id = farmer.Id;
            FirstName = farmer.FirstName;
            LastName = farmer.LastName;
            Nin = farmer.NIN;
            Bvn = farmer.BVN;
            Gender = farmer.Gender;
            PhoneNumber = farmer.PhoneNumber;
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            // Validation
            if (string.IsNullOrWhiteSpace(FirstName))
            {
                await Shell.Current.DisplayAlert("Validation Error", "First name is required", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(LastName))
            {
                await Shell.Current.DisplayAlert("Validation Error", "Last name is required", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(Nin))
            {
                await Shell.Current.DisplayAlert("Validation Error", "NIN is required", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(Bvn))
            {
                await Shell.Current.DisplayAlert("Validation Error", "BVN is required", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(Gender))
            {
                await Shell.Current.DisplayAlert("Validation Error", "Gender is required", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(PhoneNumber))
            {
                await Shell.Current.DisplayAlert("Validation Error", "Phone number is required", "OK");
                return;
            }

            try
            {
                IsBusy = true;

                var updateDto = new UpdateFarmerDto
                {
                    Id = Id,
                    FirstName = FirstName.Trim(),
                    LastName = LastName.Trim(),
                    NIN = Nin.Trim(),
                    BVN = Bvn.Trim(),
                    Gender = Gender,
                    PhoneNumber = PhoneNumber.Trim()
                };

                var success = await _farmerService.UpdateFarmerAsync(updateDto);

                if (success)
                {
                    await Shell.Current.DisplayAlert("Success", "Farmer details updated successfully", "OK");
                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await Shell.Current.DisplayAlert("Error", "Failed to update farmer details", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task CancelAsync()
        {
            var confirm = await Shell.Current.DisplayAlert(
                "Confirm",
                "Are you sure you want to cancel? Any unsaved changes will be lost.",
                "Yes",
                "No");

            if (confirm)
            {
                await Shell.Current.GoToAsync("..");
            }
        }
    }
}
