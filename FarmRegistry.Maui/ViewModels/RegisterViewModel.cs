using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmRegistry.Core.Entities;
using FarmRegistry.Core.Services;
using Microsoft.Maui.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using FarmRegistry.Core.DTOs;

namespace FarmRegistry.Maui.ViewModels
{
    public partial class RegisterViewModel : ObservableObject
    {
        private readonly FarmerService _farmerService;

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

        public RegisterViewModel(FarmerService farmerService)
        {
            // Initialize the command
            SubmitCommand = new AsyncRelayCommand(RegisterAsync);
            _farmerService = farmerService;
        }

        // Registration logic
        private async Task RegisterAsync()
        {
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
