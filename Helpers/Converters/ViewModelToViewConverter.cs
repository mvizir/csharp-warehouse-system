using DesktopDevelopment.ViewModels;
using DesktopDevelopment.Views;
using System.Globalization;

namespace DesktopDevelopment.Helpers.Converters
{
    internal class ViewModelToViewConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is AddressViewModel addressViewModel)
                return new AddressView(addressViewModel);

            if (value is NewProductViewModel newProductViewModel)
                return new NewProductView(newProductViewModel);

            if (value is AllProductsViewModel allProductsViewModel)
                return new AllProductsView(allProductsViewModel);

            if (value is NewCustomerViewModel newCustomerViewModel)
                return new NewCustomerView(newCustomerViewModel);

            if (value is AllCustomersViewModel allCustomersViewModel)
                return new AllCustomersView(allCustomersViewModel);

            return null;
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}