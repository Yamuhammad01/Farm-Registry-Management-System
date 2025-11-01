using FarmRegistry.Core.Services;
using FarmRegistry.Maui.ViewModels;
namespace FarmRegistry.Maui.Pages;

public partial class RegisterPage : ContentPage
{
	public RegisterPage(RegisterViewModel viewModel)
	{
		InitializeComponent();
        BindingContext = viewModel;
    }
}