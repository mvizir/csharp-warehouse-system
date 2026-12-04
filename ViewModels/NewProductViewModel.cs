using Data.Models;
using System.Windows.Input;

namespace DesktopDevelopment.ViewModels
{
    public class NewProductViewModel : WorkspaceViewModel
    {
        public List<ProductCategory> Categories { get; set; }
        public List<Brand> Brands { get; set; }

        public ProductCategory? SelectedCategory { get; set; }
        public Brand? SelectedBrand { get; set; }
        public string SalesTaxText { get; set; } = "23";
        public string PurchaseTaxText { get; set; } = "23";
        public string ProfitMarginText { get; set; } = "15";
        public bool IsInStock { get; set; } = true;

        private string _sku = null!;
        public string Sku
        {
            get => _sku;
            set { _sku = value; OnPropertyChanged(() => Sku); }
        }

        private string _title = "";
        public string Title
        {
            get => _title;
            set { _title = value; OnPropertyChanged(() => Title); }
        }

        private string _basePriceText = "0";
        public string BasePriceText
        {
            get => _basePriceText;
            set { _basePriceText = value; OnPropertyChanged(() => BasePriceText); }
        }

        private string _statusMessage = "";
        public string StatusMessage
        {
            get => _statusMessage;
            set { _statusMessage = value; OnPropertyChanged(() => StatusMessage); }
        }

        public ICommand SaveCommand { get; }

        public NewProductViewModel() : base("New Product")
        {
            using var db = new WarehouseManagementContext();
            Categories = db.ProductCategories.Where(c => c.IsActive).ToList();
            Brands = db.Brands.Where(b => b.IsActive).ToList();

            SelectedCategory = Categories.FirstOrDefault();
            SelectedBrand = Brands.FirstOrDefault();

            SaveCommand = new Command(SaveProduct);
        }

        private void SaveProduct()
        {
            if (string.IsNullOrWhiteSpace(Sku) || string.IsNullOrWhiteSpace(Title) || SelectedCategory == null || SelectedBrand == null)
            {
                StatusMessage = "Fill in SKU, Title, Category and Brand.";
                return;
            }

            decimal.TryParse(BasePriceText, out var price);
            double.TryParse(SalesTaxText, out var salesTax);
            double.TryParse(PurchaseTaxText, out var purchaseTax);
            double.TryParse(ProfitMarginText, out var margin);

            using var db = new WarehouseManagementContext();
            db.Products.Add(new Product
            {
                Sku = Sku.Trim(),
                Title = Title.Trim(),
                CategoryId = SelectedCategory.Id,
                BrandId = SelectedBrand.Id,
                BasePricePerUnit = price,
                SalesTaxRate = salesTax,
                PurchaseTaxRate = purchaseTax,
                ProfitMargin = margin,
                IsInStock = IsInStock,
                IsActive = true,
                CreationDateTime = DateTime.Now
            });
            db.SaveChanges();

            Sku = "";
            Title = "";
            BasePriceText = "0";
            StatusMessage = "Product saved!";
        }
    }
}