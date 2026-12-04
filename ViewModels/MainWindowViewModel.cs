using DesktopDevelopment.Helpers;
using System.Collections.ObjectModel;

namespace DesktopDevelopment.ViewModels
{
    public class MainWindowViewModel : BaseViewModel
    {
        private WorkspaceViewModel? _SelectedWorkspace;
        public WorkspaceViewModel? SelectedWorkspace
        {
            get => _SelectedWorkspace;
            set
            {
                if (_SelectedWorkspace != value)
                {
                    _SelectedWorkspace?.OnRequestClose();
                    _SelectedWorkspace = value;
                    OnPropertyChanged(() => SelectedWorkspace);
                }
            }
        }

        public List<CommandGroup> CommandGroups { get; set; }
        public ReadOnlyCollection<CommandViewModel> Commands { get; set; }

        public Command OpenNewProductView { get; }
        public Command OpenAllProductsView { get; }
        public Command OpenNewCustomerView { get; }
        public Command OpenAllCustomersView { get; }

        public MainWindowViewModel()
        {
            OpenNewProductView = new Command(() => SelectedWorkspace = new NewProductViewModel());
            OpenAllProductsView = new Command(() => SelectedWorkspace = new AllProductsViewModel());
            OpenNewCustomerView = new Command(() => SelectedWorkspace = new NewCustomerViewModel());
            OpenAllCustomersView = new Command(() => SelectedWorkspace = new AllCustomersViewModel());

            CommandGroups =
            [
                new CommandGroup("PRODUCTS",
                [
                    new CommandViewModel("+  New Product", OpenNewProductView),
                    new CommandViewModel("≡  All Products", OpenAllProductsView)
                ]),
                new CommandGroup("CUSTOMERS",
                [
                    new CommandViewModel("+  New Customer", OpenNewCustomerView),
                    new CommandViewModel("≡  All Customers", OpenAllCustomersView)
                ])
            ];

            Commands = new(CommandGroups.SelectMany(g => g.Items).ToList());

            SelectedWorkspace = new AllProductsViewModel();
        }
    }

    public class CommandGroup
    {
        public string SectionTitle { get; set; }
        public List<CommandViewModel> Items { get; set; }

        public CommandGroup(string sectionTitle, List<CommandViewModel> items)
        {
            SectionTitle = sectionTitle;
            Items = items;
        }
    }
}