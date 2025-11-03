using QuizzApp.Gui.ViewModels;

namespace QuizzApp.Gui.Views;

public partial class MainPage : ContentPage
{
	private MainViewModel _viewModel;
	public MainPage()
	{
		InitializeComponent();
		BindingContext = new MainViewModel();
	}

}