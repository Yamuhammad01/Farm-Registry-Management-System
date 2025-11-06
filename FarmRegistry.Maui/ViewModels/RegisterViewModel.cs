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
        private string lastName;

        [ObservableProperty]
        private string? nin = string.Empty;

        [ObservableProperty]
        private string bvn;

        [ObservableProperty]
        private string gender;

        [ObservableProperty]
        private string phoneNumber;

        // Command for registration
        public IAsyncRelayCommand SubmitCommand { get; }

        public RegisterViewModel(FarmerService farmerService, AlertService alertService)
        {
            // Initialize the command
            SubmitCommand = new AsyncRelayCommand(RegisterAsync);
            _farmerService = farmerService;
            _alertService = alertService;
        }

        // Registration logic
        private async Task RegisterAsync()
        {
            if (string.IsNullOrWhiteSpace(FirstName) ||
                 string.IsNullOrWhiteSpace(LastName) ||
                  string.IsNullOrWhiteSpace(Nin) ||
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
                    LastName = lastName,
                    NIN = nin,
                    BVN = bvn,
                    Gender = gender,
                    PhoneNumber = phoneNumber

                };
               
                await _farmerService.AddAsync(request);
                //shows success message
                await _alertService.ShowAlertAsync("Success", "Farmer added successfully");
                // clear input fields
                FirstName = LastName = PhoneNumber = Nin = Gender = Bvn = string.Empty;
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
