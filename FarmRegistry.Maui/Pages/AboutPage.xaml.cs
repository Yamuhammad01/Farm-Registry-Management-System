namespace FarmRegistry.Maui.Pages;

public partial class AboutPage : ContentPage
{
	public AboutPage()
	{
		InitializeComponent();
	}
	private async void LearnMoreClicked(object sender, EventArgs e)
	{
		await Launcher.Default.OpenAsync("https://microsoft.com");
	}
}