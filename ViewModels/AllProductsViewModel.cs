using Data.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace DesktopDevelopment.ViewModels
{
    public class AllProductsViewModel : WorkspaceViewModel
    {
        private ObservableCollection<Product> _products = new();
        public ObservableCollection<Product> Products
        {
            get => _products;
            set { _products = value; OnPropertyChanged(() => Products); }
        }

        public Product? SelectedProduct { get; set; }

        public ICommand RefreshCommand { get; }
        public ICommand DeleteCommand { get; }

        public AllProductsViewModel() : base("All Products")
        {
            RefreshCommand = new Command(LoadProducts);
            DeleteCommand = new Command(DeleteSelectedProduct);
            LoadProducts();
        }

        private void LoadProducts()
        {
            using var db = new WarehouseManagementContext();
            Products = new ObservableCollection<Product>(
                db.Products
                    .Include(p => p.Category)
                    .Include(p => p.Brand)
                    .Where(p => p.IsActive)
                    .ToList());

            SelectedProduct = null;
        }

        private void DeleteSelectedProduct()
        {
            if (SelectedProduct == null) return;

            using var db = new WarehouseManagementContext();
            var entity = db.Products.FirstOrDefault(p => p.Id == SelectedProduct.Id);
            if (entity != null)
            {
                entity.IsActive = false;
                entity.DeleteDateTime = DateTime.Now;
                db.SaveChanges();
            }

            LoadProducts();
        }
    }
}