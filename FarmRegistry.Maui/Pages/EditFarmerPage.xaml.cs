using FarmRegistry.Maui.ViewModels;
namespace FarmRegistry.Maui.Pages;
using FarmRegistry.Core.DTOs;

[QueryProperty(nameof(Farmer), "Farmer")]
public partial class EditFarmerPage : ContentPage
{
    private readonly EditFarmerViewModel _viewModel;

    public UpdateFarmerDto Farmer
    {
        set
        {
            if (value != null)
            {
                _viewModel.LoadFarmer(value);
            }
        }
    }

    public EditFarmerPage(EditFarmerViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

   
}