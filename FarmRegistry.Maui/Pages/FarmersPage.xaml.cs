using FarmRegistry.Maui.ViewModels;

namespace FarmRegistry.Maui.Pages;

public partial class FarmersPage : ContentPage
{
    public FarmersPage(FarmersViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}