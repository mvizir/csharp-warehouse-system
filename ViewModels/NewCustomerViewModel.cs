using Data.Models;
using System.Windows.Input;

namespace DesktopDevelopment.ViewModels
{
    public class NewCustomerViewModel : WorkspaceViewModel
    {
        public List<CustomerStatus> Statuses { get; set; }
        public List<CustomerCategory> Categories { get; set; }
        public List<Address> Addresses { get; set; }

        public CustomerStatus? SelectedStatus { get; set; }
        public CustomerCategory? SelectedCategory { get; set; }
        public Address? SelectedAddress { get; set; }
        public bool IsActiveCustomer { get; set; } = true;

        private string _code = "";
        public string Code
        {
            get => _code;
            set { _code = value; OnPropertyChanged(() => Code); }
        }

        private string _nip = "";
        public string Nip
        {
            get => _nip;
            set { _nip = value; OnPropertyChanged(() => Nip); }
        }

        private string _title = "";
        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(() => Title); }
        }

        private string _email = "";
        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(() => Email); }
        }

        private string _statusMessage = "";
        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(() => StatusMessage); }
        }

        public ICommand SaveCommand { get; }

        public NewCustomerViewModel() : base("New Customer")
        {
            using var db = new WarehouseManagementContext();
            Statuses = db.CustomerStatuses.Where(s => s.IsActive).ToList();
            Categories = db.CustomerCategories.Where(c => c.IsActive).ToList();
            Addresses = db.Addresses.Where(a => a.IsActive).ToList();

            SelectedStatus = Statuses.FirstOrDefault();
            SelectedCategory = Categories.FirstOrDefault();
            SelectedAddress = Addresses.FirstOrDefault();

            SaveCommand = new Command(SaveCustomer);
        }

        private void SaveCustomer()
        {
            if (string.IsNullOrWhiteSpace(Title) || SelectedStatus == null || SelectedCategory == null || SelectedAddress == null)
            {
                StatusMessage = "Fill in Title, Status, Category and Address.";
                return;
            }

            using var db = new WarehouseManagementContext();
            db.Customers.Add(new Customer
            {
                Code = string.IsNullOrWhiteSpace(Code) ? null : Code.Trim(),
                Nip = string.IsNullOrWhiteSpace(Nip) ? null : Nip.Trim(),
                Title = Title.Trim(),
                Email = string.IsNullOrWhiteSpace(Email) ? null : Email.Trim(),
                CustomerStatusId = SelectedStatus.Id,
                CustomerCategoryId = SelectedCategory.Id,
                AddressId = SelectedAddress.Id,
                IsActive = IsActiveCustomer,
                CreationDateTime = DateTime.Now
            });
            db.SaveChanges();

            Code = "";
            Nip = "";
            Title = "";
            Email = "";
            StatusMessage = "Customer saved!";
        }
    }
}