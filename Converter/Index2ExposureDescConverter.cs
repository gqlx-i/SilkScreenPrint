using System;
using System.Globalization;
using System.Windows.Data;

namespace IModule.FDLPT.Converter
{
    public sealed class Index2ExposureDescConverter : IValueConverter
    {
        readonly string[] ExposureDescs = new string[] {
       // 运行功能  置1 拍载板、 置2拍硅片、置3保留 、置4复检  置5 9点标定 置6 旋转中心标定 置7标定板标定
             "(0)未定义曝光值",
            "(1)拍载板曝光值",
            "(2)拍硅片曝光值",
            "(3)未定义曝光值",
            "(4)复检曝光值",
            "(5)9点标定曝光值",
            "(6)旋转中心标定曝光值",
            "(7)标定板标定曝光值",
        };

        public readonly static string[] ExposureDescs2 = new string[] {
       // 运行功能  置1 拍载板、 置2拍硅片、置3保留 、置4复检  置5 9点标定 置6 旋转中心标定 置7标定板标定
            "默认曝光时间",
            "(0)未定义曝光值",
            "(1)拍载板曝光值",
            "(2)拍硅片曝光值",
            "(3)未定义曝光值",
            "(4)复检曝光值",
            "(5)9点标定曝光值",
            "(6)旋转中心标定曝光值",
            "(7)标定板标定曝光值",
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