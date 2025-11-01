using FarmRegistry.Maui.ViewModels;
namespace FarmRegistry.Maui.Pages;

public partial class FarmersPage : ContentPage
{
    private readonly FarmersViewModel _viewModel;
    public FarmersPage(FarmersViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.LoadFarmersAsync();
    }
}