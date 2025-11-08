using FarmRegistry.Core.Services;
namespace FarmRegistry.Maui.Pages;
using System;
using Microsoft.Maui.Controls;

public partial class FarmerInfoPage : ContentPage
{
    private readonly FarmerService _farmerService;
    public FarmerInfoPage(FarmerService farmerService)
    {
        InitializeComponent();
        _farmerService = farmerService;
    }
    private async void OnSearchClicked(object sender, EventArgs e)
    {
        // Hide previous results
        FarmerDetailsFrame.IsVisible = false;
        NoResultsLabel.IsVisible = false;

        string nin = NinEntry.Text?.Trim();

        if (string.IsNullOrWhiteSpace(nin))
        {
            await DisplayAlert("Validation", "Please enter a NIN", "OK");
            return;
        }
        // Show loading indicator (optional)
        SearchButton.IsEnabled = false;
        SearchButton.Text = "Searching...";

        try
        {
            // Call service to get farmer by NIN
            var farmer = await _farmerService.GetFarmerByNinAsync(nin); 

            if (farmer != null)
            {
                // Set the binding context and show the details
                FarmerDetailsFrame.BindingContext = farmer;
                FarmerDetailsFrame.IsVisible = true;
            }
            else
            {
                NoResultsLabel.IsVisible = true;
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
        }
        finally
        {
            SearchButton.IsEnabled = true;
            SearchButton.Text = "Search";
        }
    }

    // Show loading indicator (optional)
}