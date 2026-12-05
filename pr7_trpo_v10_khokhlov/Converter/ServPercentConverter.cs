using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace pr7_trpo_v10_khokhlov.Converter
{
    public class ServPercentConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return 0m;
            decimal servicePercent = System.Convert.ToDecimal(value);
            return servicePercent * 100;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
                return Binding.DoNothing;
            if (decimal.TryParse(value.ToString(), NumberStyles.Number, culture, out decimal percent))
            {
                return percent / 100;
            }
            return Binding.DoNothing;
        }
    }
}
