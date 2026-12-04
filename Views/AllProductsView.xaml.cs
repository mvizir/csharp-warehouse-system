using DesktopDevelopment.ViewModels;

namespace DesktopDevelopment.Views;

public partial class AllProductsView : ContentView
{
    public AllProductsView(AllProductsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}