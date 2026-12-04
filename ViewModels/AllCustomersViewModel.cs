using Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace DesktopDevelopment.ViewModels
{
    public class AllCustomersViewModel : WorkspaceViewModel
    {
        private ObservableCollection<Customer> _customers = new();
        public ObservableCollection<Customer> Customers
        {
            get => _customers;
            set { _customers = value; OnPropertyChanged(() => Customers); }
        }

        public Customer? SelectedCustomer { get; set; }

        public ICommand RefreshCommand { get; }
        public ICommand DeleteCommand { get; }

        public AllCustomersViewModel() : base("All Customers")
        {
            RefreshCommand = new Command(LoadCustomers);
            DeleteCommand = new Command(DeleteSelectedCustomer);
            LoadCustomers();
        }

        private void LoadCustomers()
        {
            using var db = new WarehouseManagementContext();
            Customers = new ObservableCollection<Customer>(
                db.Customers
                    .Include(c => c.CustomerStatus)
                    .Include(c => c.CustomerCategory)
                    .Include(c => c.Address)
                    .Where(c => c.IsActive)
                    .ToList());

            SelectedCustomer = null;
        }

        private void DeleteSelectedCustomer()
        {
            if (SelectedCustomer == null) return;

            using var db = new WarehouseManagementContext();
            var entity = db.Customers.FirstOrDefault(c => c.Id == SelectedCustomer.Id);
            if (entity != null)
            {
                entity.IsActive = false;
                entity.DeleteDateTime = DateTime.Now;
                db.SaveChanges();
            }

            LoadCustomers();
        }
    }
}