using System;
using System.Globalization;
using System.Windows.Data;

namespace IModule.FDLPT.Converter
{
    public sealed class Index2ExposureDescConverter : IValueConverter
    {
        readonly string[] ExposureDescs = new string[] {
            "(0)外参标定曝光值",
            "(1)九点标定曝光值",
            "(2)旋转中心标定曝光值",
            "(3)丝网矫正曝光值",
            "(4)检测曝光值",
            "(5)未定义曝光值",
            "(6)未定义曝光值",
            "(7)未定义曝光值",
        };

        public readonly static string[] ExposureDescs2 = new string[] {
            "默认曝光时间",
            "(0)外参标定曝光值",
            "(1)九点标定曝光值",
            "(2)旋转中心标定曝光值",
            "(3)丝网矫正曝光值",
            "(4)检测曝光值",
            "(5)未定义曝光值",
            "(6)未定义曝光值",
            "(7)未定义曝光值",
        };
        public static Index2ExposureDescConverter Instance { get; } = new Index2ExposureDescConverter();
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {

            if (value is int vis && vis >= 0 && vis < ExposureDescs.Length)
            {
                return ExposureDescs[vis];
            }

            return Binding.DoNothing;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}