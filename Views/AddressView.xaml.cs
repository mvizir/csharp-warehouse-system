using DesktopDevelopment.ViewModels;

namespace DesktopDevelopment.Views;

public partial class AddressView : ContentView
{
	public AddressView(AddressViewModel addressViewModel)
	{
		BindingContext = addressViewModel;
		InitializeComponent();
	}
}