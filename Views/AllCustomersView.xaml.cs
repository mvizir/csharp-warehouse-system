using DesktopDevelopment.ViewModels;

namespace DesktopDevelopment.Views;

public partial class AllCustomersView : ContentView
{
    public AllCustomersView(AllCustomersViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}