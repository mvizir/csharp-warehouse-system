using DesktopDevelopment.ViewModels;

namespace DesktopDevelopment.Views;

public partial class NewProductView : ContentView
{
    public NewProductView(NewProductViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}