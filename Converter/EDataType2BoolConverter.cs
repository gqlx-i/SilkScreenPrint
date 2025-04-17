using IModule.FDLPT.Model;
using System;
using System.Globalization;
using System.Windows.Data;

namespace IModule.FDLPT.Converter
{
    public class EDataType2BoolConverter : BaseValueConverter
    {
        /// <summary>
        /// 是否反转
        /// </summary>
        public bool IsReverse { get; set; } = false;
        public override object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is EDataType vis)
            {
                switch (vis)
                {
                    case EDataType.String:
                    case EDataType.Int:
                    case EDataType.Long:
                    case EDataType.Double:
                    case EDataType.DoubleArry:
                    case EDataType.Float:
                        return IsReverse ? true : false;
                    case EDataType.HDlModel:
                    case EDataType.HShapeModel:
                    case EDataType.HRegion:
                    case EDataType.HImage:
                    case EDataType.HXLD:
                    case EDataType.HCamPar:
                    case EDataType.HTuple:
                    default:
                        return IsReverse ? false : true;
                }
            }
            return value;
        }

        public override object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is int vis)
            {
                return (EDataType)vis;
            }
            return value;
        }
    }
}