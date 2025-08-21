using System;
using System.Globalization;
using System.Windows.Data;

namespace IModule.FDLPT.Converter
{
    public class Int2VisibilityConverter : BaseValueConverter
    {
        public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (int.TryParse(value.ToString(), out int vis) && int.TryParse(parameter.ToString(), out int par))
            {
                if (vis == 0)
                {
                    if (par == 0)
                    {
                        return System.Windows.Visibility.Visible;
                    }
                    else
                    {
                        return System.Windows.Visibility.Collapsed;
                    }
                }
                else //vis==1
                {
                    if (par == 0)
                    {
                        return System.Windows.Visibility.Collapsed;
                    }
                    else
                    {
                        return System.Windows.Visibility.Visible;
                    }
                }
            }
            return value;
        }

        public override object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}