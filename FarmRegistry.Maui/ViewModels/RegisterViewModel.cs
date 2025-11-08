using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmRegistry.Core.DTOs;
using FarmRegistry.Core.Entities;
using FarmRegistry.Core.Services;
using FarmRegistry.Maui.Services;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace FarmRegistry.Maui.ViewModels
{
    public partial class RegisterViewModel : ObservableObject
    {
        private readonly FarmerService _farmerService;
        private readonly AlertService _alertService;

        // Properties with automatic INotifyPropertyChanged
        [ObservableProperty]
        private string firstName;

        [ObservableProperty]
        private string middleName;

        [ObservableProperty]
        private string lastName;

        [ObservableProperty]
        private string? nin = string.Empty;

        [ObservableProperty]
        private string bvn;

        [ObservableProperty]
        private string gender;

        [ObservableProperty]
        private string dateOfBirth;

        [ObservableProperty]
        private string phoneNumber;

        [ObservableProperty]
        private string email;

        [ObservableProperty]
        private string otherPhoneNumber;

        [ObservableProperty]
        private string address;

        [ObservableProperty]
        private string state;

        [ObservableProperty]
        private string lga;

        [ObservableProperty]
        private string ward;

        [ObservableProperty]
        private string idCardNumber;

        [ObservableProperty]
        private string nextOfKin;

        [ObservableProperty]
        private string nextOfKinPhoneNumber;

        [ObservableProperty]
        private string nextOfKinAddress;

        [ObservableProperty]
        private string nextOfKinRelationship;

        [ObservableProperty]
        private string imagePath;

        [ObservableProperty]
        private string fingerPrintPath;

        [ObservableProperty]
        private string fingerPrintPath2;

        [ObservableProperty]
        private string idCardImagePath;


        // Command for registration
        public IAsyncRelayCommand SubmitCommand { get; }
       // public string IDCardImagePath { get; private set; }

        public RegisterViewModel(FarmerService farmerService, AlertService alertService)
        {
            // Initialize the command
            SubmitCommand = new AsyncRelayCommand(RegisterAsync);
            _farmerService = farmerService;
            _alertService = alertService;
        }

        [RelayCommand]
        private async Task UploadPhoto()
        {
            try
            {
                var result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
                {
                    Title = "Select Profile Photo"
                });

                if (result != null)
                {
                    // Save the file path
                    ImagePath = result.FullPath;

                    // Optionally, copy to app's local storage
                    // var stream = await result.OpenReadAsync();
                    // ... save stream to local folder
                }
            }
            catch (Exception ex)
            {
                await _alertService.ShowAlertAsync("Error", $"Failed to upload photo: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task UploadIDCard()
        {
            try
            {
                var result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
                {
                    Title = "Select ID Card Image"
                });

                if (result != null)
                {
                    IdCardImagePath = result.FullPath;
                }
            }
            catch (Exception ex)
            {
                await _alertService.ShowAlertAsync("Error", $"Failed to upload ID card: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task CaptureFingerprint1()
        {
            try
            {
                // Here you would integrate with a fingerprint scanner
                // For now, we'll use photo picker as placeholder
                var result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
                {
                    Title = "Capture Right Thumb Print"
                });

                if (result != null)
                {
                    FingerPrintPath = result.FullPath;
                }
            }
            catch (Exception ex)
            {
                await _alertService.ShowAlertAsync("Error", $"Failed to capture fingerprint: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task CaptureFingerprint2()
        {
            try
            {
                // integrate with a fingerprint scanner
                var result = await MediaPicker.PickPhotoAsync(new MediaPickerOptions
                {
                    Title = "Capture Left Thumb Print"
                });

                if (result != null)
                {
                    FingerPrintPath2 = result.FullPath;
                }
            }
            catch (Exception ex)
            {
                await _alertService.ShowAlertAsync("Error", $"Failed to capture fingerprint: {ex.Message}");
            }
        }

        [RelayCommand]
        private void ClearForm()
        {
            FirstName = string.Empty;
            MiddleName = string.Empty;
            LastName = string.Empty;
            Gender = string.Empty;
            DateOfBirth = null;
            Nin = string.Empty;
            Bvn = string.Empty;
            IdCardNumber = string.Empty;
            PhoneNumber = string.Empty;
            OtherPhoneNumber = string.Empty;
            Email = string.Empty;
            Address = string.Empty;
            State = string.Empty;
            Lga = string.Empty;
            Ward = string.Empty;
            NextOfKin = string.Empty;
            NextOfKinPhoneNumber = string.Empty;
            NextOfKinAddress = string.Empty;
            NextOfKinRelationship = string.Empty;
            ImagePath = string.Empty;
            FingerPrintPath = string.Empty;
            FingerPrintPath2 = string.Empty;
            IdCardImagePath = string.Empty;
        }

        private async Task<bool> ValidateForm()
        {
            // Check required fields
            if (string.IsNullOrWhiteSpace(FirstName))
            {
               await _alertService.ShowAlertAsync("Validation Error", "First Name is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(LastName))
            {
                await _alertService.ShowAlertAsync("Validation Error", "Last Name is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Gender))
            {
              await  _alertService.ShowAlertAsync("Validation Error", "Gender is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Nin) || Nin.Length != 11)
            {
               await _alertService.ShowAlertAsync("Validation Error", "Valid 11-digit NIN is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Bvn) || Bvn.Length != 11)
            {
               await _alertService.ShowAlertAsync("Validation Error", "Valid 11-digit BVN is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(PhoneNumber))
            {
               await _alertService.ShowAlertAsync("Validation Error", "Phone Number is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Address))
            {
               await _alertService.ShowAlertAsync("Validation Error", "Address is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(State))
            {
                await _alertService.ShowAlertAsync("Validation Error", "State is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Lga))
            {
               await _alertService.ShowAlertAsync("Validation Error", "LGA is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(Ward))
            {
               await _alertService.ShowAlertAsync("Validation Error", "Ward is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(NextOfKin))
            {
               await _alertService.ShowAlertAsync("Validation Error", "Next of Kin name is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(NextOfKinPhoneNumber))
            {
              await  _alertService.ShowAlertAsync("Validation Error", "Next of Kin phone number is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(NextOfKinAddress))
            {
                await _alertService.ShowAlertAsync("Validation Error", "Next of Kin address is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(NextOfKinRelationship))
            {
               await _alertService.ShowAlertAsync("Validation Error", "Next of Kin relationship is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(ImagePath))
            {
               await _alertService.ShowAlertAsync("Validation Error", "Profile photo is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(FingerPrintPath))
            {
                await _alertService.ShowAlertAsync("Validation Error", "Right thumb print is required.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(FingerPrintPath2))
            {
                await _alertService.ShowAlertAsync("Validation Error", "Left thumb print is required.");
                return false;
            }

            return true;
        }
    


        // Registration logic
        private async Task RegisterAsync()
        {
            if (string.IsNullOrWhiteSpace(FirstName) ||
                 string.IsNullOrWhiteSpace(LastName) ||
                
                   string.IsNullOrWhiteSpace(Gender) ||
                string.IsNullOrWhiteSpace(PhoneNumber)) 
            {
                await _alertService.ShowAlertAsync("Failed", "All fields are required");
                return;
            }
            try
            {
                var request = new AddFarmerDto
                {
                    FirstName = firstName,
                    MiddleName = lastName,
                    LastName = lastName,
                    NIN = nin,
                    BVN = bvn,
                    Gender = gender,
                    DateOfBirth = null,
                    PhoneNumber = phoneNumber,
                    Email = email,
                    OtherPhoneNumber = otherPhoneNumber,
                    Address = address,
                    State = state,
                    LGA = lga,
                    Ward = ward,
                    IdCardNumber = idCardNumber,
                    NextOfKin = nextOfKin,
                    NextOfKinPhoneNumber = nextOfKinPhoneNumber,
                    NextOfKinAddress = nextOfKinAddress,
                    NextOfKinRelationship = nextOfKinRelationship,
                    ImagePath = imagePath,
                    FingerPrintPath = fingerPrintPath,
                    FingerPrintPath2 = fingerPrintPath2,
                    IDCardImagePath = idCardImagePath
                };
               
                await _farmerService.AddAsync(request);
                //shows success message
                await _alertService.ShowAlertAsync("Success", "Farmer added successfully");
                // clear input fields
                ClearForm();
              
               
            }
            catch (Exception ex)
            {
                // Log and show an alert instead of crashing
                System.Diagnostics.Debug.WriteLine($"Error: {ex}");
                // await _alertService.ShowAlertAsync("Error", ex.Message);
            }
        }


    }
}
