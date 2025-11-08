using FarmRegistry.Maui.ViewModels;

namespace FarmRegistry.Maui.Pages;

public partial class LoginPage : ContentPage
{
	public LoginPage(LoginViewModel vm)
	{
		InitializeComponent();
        BindingContext = vm;
    }
}