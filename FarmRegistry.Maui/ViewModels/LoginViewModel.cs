using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmRegistry.Maui.Pages;
using FarmRegistry.Maui.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FarmRegistry.Maui.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly AlertService _alertService;

        public LoginViewModel(AlertService alertService)
        {
            _alertService = alertService;
        }

        [ObservableProperty]
        private string username = string.Empty;

        [ObservableProperty]
        private string password = string.Empty;

        [RelayCommand]
        private async Task LoginAsync()
        {
            if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
            {
                await _alertService.ShowAlertAsync("Error", "Please enter both username and password.");
                return;
            }

            // Simulate API call or credential check (replace with real auth)
            if (Username == "user@example.com" && Password == "password")
            {
                // Store token in SecureStorage for persistence
               // await SecureStorage.SetAsync(LoginData.Email.ToString(), Username);

                var window = Application.Current.Windows.FirstOrDefault();
                if (window is not null)
                {
                    window.Page = new AppShell();
                }

                // Show success message
                await _alertService.ShowAlertAsync("Success", "Login successful!");
            }
            else
            {
                await _alertService.ShowAlertAsync("Error", "Invalid credentials. Please try again.");
            }
        }

        [RelayCommand]
        private async Task SignUp()
        {
            // Navigate to sign-up page
            await Shell.Current.GoToAsync(nameof(LoginPage));
        }

        [RelayCommand]
        private async Task ShowAlert()
        {
            await _alertService.ShowAlertAsync("Hello", "This is an alert!");
        }

        [RelayCommand]
        private async Task ShowConfirm()
        {
            bool confirmed = await _alertService.ShowConfirmAsync("Confirm", "Do you want to proceed?");
            if (confirmed)
            {
                await _alertService.ShowAlertAsync("Success", "Action confirmed!");
            }
            else
            {
                await _alertService.ShowAlertAsync("Cancelled", "Action cancelled.");
            }
        }

        private bool IsValid()
        {
            var validationContext = new ValidationContext(this);
            var results = new List<ValidationResult>();
            return !Validator.TryValidateObject(this, validationContext, results, true);
        }
    }
}