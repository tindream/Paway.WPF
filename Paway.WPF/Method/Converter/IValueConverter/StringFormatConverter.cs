using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace Paway.WPF
{
    /// <summary>
    /// 格式化
    /// <para>StringFormat只能对字符串进行操作，而有些Content是Object类型的，但ContentStringFormat也没生效</para>
    /// </summary>
    [ValueConversion(typeof(object), typeof(string))]
    internal class StringFormatConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (ReferenceEquals(value, DependencyProperty.UnsetValue)) return DependencyProperty.UnsetValue;
            //未设置 ConverterParameter 时 (string)parameter 为 null，string.Format 会抛 ArgumentNullException
            if (!(parameter is string format)) return value;
            return string.Format(culture, format, value);
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
