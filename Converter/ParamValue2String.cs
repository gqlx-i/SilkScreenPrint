using IModule.FDLPT.Model;
using System;
using System.Globalization;
using System.Text;
using System.Windows.Data;

namespace IModule.FDLPT.Converter
{
    /// <summary>
    /// 
    /// </summary>
    public class ParamValue2String : IMultiValueConverter
    {
        /// <summary>
        /// 单列
        /// </summary>
        public static ParamValue2String Instance { get; } = new ParamValue2String();
        /// <summary>
        /// 
        /// </summary>
        /// <param name="values"></param>
        /// <param name="targetType"></param>
        /// <param name="parameter"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values != null && values.Length >= 2)
            {
                if (values[0] == null)
                {
                    return "";
                }
                else if (values[0] is byte[] vis && values[1] is EDataType type)
                {
                    switch (type)
                    {
                        case EDataType.String:
                        case EDataType.Int:
                        case EDataType.Long:
                        case EDataType.Float:
                        case EDataType.Double:
                        case EDataType.DoubleArry:
                            return Encoding.Unicode.GetString(vis);
                        case EDataType.HDlModel:
                        case EDataType.HShapeModel:
                        case EDataType.HNCCModel:
                        case EDataType.HCamPar:
                        case EDataType.HTuple:
                        case EDataType.HRegion:
                        case EDataType.HImage:
                        case EDataType.HXLD:
                            return $"{{byte[{vis.Length}]}}";
                        default: return string.Empty;
                    }

                }
            }

            return "";
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="value"></param>
        /// <param name="targetTypes"></param>
        /// <param name="parameter"></param>
        /// <param name="culture"></param>
        /// <returns></returns>
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            if (value == null)
            {

                return new object[1] { null };
            }
            else
            {
                return new object[1] { value is null || string.IsNullOrEmpty(value!.ToString()!) ? null : Encoding.Unicode.GetBytes(value!.ToString()!) };
            }


        }
    }
}