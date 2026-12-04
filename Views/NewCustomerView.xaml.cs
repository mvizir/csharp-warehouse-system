using DesktopDevelopment.ViewModels;

namespace DesktopDevelopment.Views;

public partial class NewCustomerView : ContentView
{
    public NewCustomerView(NewCustomerViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}