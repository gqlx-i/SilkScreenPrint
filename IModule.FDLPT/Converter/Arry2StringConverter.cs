using IModule.FDLPT.Common;
using System;
using System.Globalization;
using System.Windows.Data;

namespace IModule.FDLPT.Converter
{
    /// <summary>
    /// 
    /// </summary>
    public sealed class Arry2StringConverter : IValueConverter
    {
        public static Arry2StringConverter Instance { get; }=new Arry2StringConverter();
        public  object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null)
            {
                return "[]";
            }
            if (value is Array vis)
            {

                return vis.ToJsonString();


            }
            return Binding.DoNothing;
        }

        public  object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            //if (value is string vis )
            //{
            //  Array d=  vis.FromJSON<Array>();

            //    return d;


            //}
            //return Binding.DoNothing;
            throw new NotImplementedException();
        }

      
    }
}