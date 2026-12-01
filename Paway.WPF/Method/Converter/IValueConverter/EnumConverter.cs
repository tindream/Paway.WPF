using Paway.Helper;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace Paway.WPF
{
    /// <summary>
    /// 枚举描述转换
    /// </summary>
    internal class EnumConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is Enum e)
            {
                return e.Description();
            }
            //源值为 null/UnsetValue（选中项为空、绑定未就绪）时每次转换都抛异常，绑定错误日志被刷满；返回未设置值交给显示层
            return DependencyProperty.UnsetValue;
        }
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return targetType.ParseObj(value);
        }
    }
}
