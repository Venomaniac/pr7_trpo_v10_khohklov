using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace pr7_trpo_v10_khokhlov.Converter
{
    public class ServBoldConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length < 2)
                return FontWeights.Normal;
            if (values[0] == DependencyProperty.UnsetValue || values[0] == null)
            {
                return FontWeights.Normal;
            }
            if (decimal.TryParse(values[0].ToString(), out decimal servicePercent))
            {
                if (servicePercent > 0)
                    return FontWeights.Bold;
            }
            return FontWeights.Normal;
        }
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
