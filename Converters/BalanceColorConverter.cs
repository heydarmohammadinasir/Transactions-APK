using System.Globalization;
namespace Transactions.Converters
{
    public class BalanceColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || !(value is decimal balance))
                return Colors.GreenYellow;

            if (balance < 0)
                return Colors.Red;

            return Colors.GreenYellow;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}