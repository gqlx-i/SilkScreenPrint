using Master.Core.Extensions;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace IModule.FDLPT.Converter
{
    public class Enum2EnumDescription : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Array arr)
            {
                List<string> des = new List<string>();
                foreach(var item in arr)
                {
                    des.Add(((Enum)item).GetDescription());
                }
               return des;
            }
            else if (value is Enum val)
            {
                return ((Enum)val).GetDescription();
            }
            return value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            foreach (var item in Enum.GetValues(targetType))
            {
                if (((Enum)item).GetDescription() == value.ToString())
                {
                    return item;
                }
            }
            return null;
        }
    }
}
