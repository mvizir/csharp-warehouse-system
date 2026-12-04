using DesktopDevelopment.ViewModels;
using DesktopDevelopment.Views;
using Microsoft.Extensions.DependencyInjection;

namespace DesktopDevelopment
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            UserAppTheme = AppTheme.Light;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new MainWindow() { BindingContext = new MainWindowViewModel() });
        }
    }
}