using System.Globalization;
namespace Transactions.Converters // نام نیم‌اسپیس خودت رو بذار
{
    public class BalanceConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || !(value is decimal balance))
                return "0 ریال";

            // فرمت عدد با جداکننده هزارگان
            string formattedNumber = balance.ToString("N0");

            if (balance > 0)
            {
                return $"سود: {formattedNumber} ریال";
            }
            else if (balance < 0)
            {
                return $"ضرر: {formattedNumber} ریال";
            }
            else
            {
                return $"میانگین: {formattedNumber} ریال";
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}