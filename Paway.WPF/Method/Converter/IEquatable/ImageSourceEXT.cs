using Paway.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Paway.WPF
{
    /// <summary>
    /// 自定义默认、鼠标划过时、鼠标点击时的图片
    /// </summary>
    [TypeConverter(typeof(ImageSourceEXTConverter))]
    public class ImageSourceEXT : BaseModelInfo, IEquatable<ImageSourceEXT>
    {
        private ImageSource normal;
        /// <summary>
        /// 默认的图片
        /// </summary>
        public ImageSource Normal { get { return normal; } set { normal = value; OnPropertyChanged(); } }

        private ImageSource mouse;
        /// <summary>
        /// 鼠标划过时的图片
        /// </summary>
        public ImageSource Mouse { get { return mouse; } set { mouse = value; OnPropertyChanged(); } }

        private ImageSource pressed;
        /// <summary>
        /// 鼠标点击时的图片
        /// </summary>
        public ImageSource Pressed { get { return pressed; } set { pressed = value; OnPropertyChanged(); } }

        /// <summary>
        /// </summary>
        public ImageSourceEXT() { }
        /// <summary>
        /// </summary>
        public ImageSourceEXT(string uri) : this(uri, uri, uri) { }
        /// <summary>
        /// </summary>
        public ImageSourceEXT(string normal, string mouse = null, string pressed = null)
        {
            if (normal != null) Normal = new BitmapImage(new Uri(normal));

            if (mouse != null) Mouse = new BitmapImage(new Uri(mouse));
            else Mouse = Normal;

            if (pressed != null) Pressed = new BitmapImage(new Uri(pressed));
            else Pressed = Mouse;
        }
        /// <summary>
        /// </summary>
        public ImageSourceEXT(ImageSource normal, ImageSource mouse = null, ImageSource pressed = null)
        {
            if (normal != null) Normal = normal;
            if (mouse != null) Mouse = mouse;
            else Mouse = Normal;
            if (pressed != null) Pressed = pressed;
            else Pressed = Mouse;
        }
        /// <summary>
        /// </summary>
        public bool Equals(ImageSourceEXT other)
        {
            if (other is null) return false;//x.Equals(null) 会选中强类型重载，原实现直接 NRE
            //三个字段都可能为 null（默认构造函数/资源加载失败），GetHashCode 已按 null 处理，此处也需一致
            return object.Equals(Normal, other.Normal) && object.Equals(Mouse, other.Mouse) && object.Equals(Pressed, other.Pressed);
        }
        /// <summary>
        /// 与非泛型调用保持一致
        /// </summary>
        public override bool Equals(object obj)
        {
            return obj is ImageSourceEXT other && Equals(other);
        }
        /// <summary>
        /// </summary>
        public override int GetHashCode()
        {
            unchecked
            {
                var hash = Normal == null ? 0 : Normal.GetHashCode();
                hash = (hash * 397) ^ (Mouse == null ? 0 : Mouse.GetHashCode());
                return (hash * 397) ^ (Pressed == null ? 0 : Pressed.GetHashCode());
            }
        }
    }
    /// <summary>
    /// 字符串转ImageSourceEXT
    /// </summary>
    internal class ImageSourceEXTConverter : TypeConverter
    {
        /// <summary>
        /// </summary>
        public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
        {
            if (sourceType == typeof(string)) return true;
            return base.CanConvertFrom(context, sourceType);
        }
        /// <summary>
        /// </summary>
        public override bool CanConvertTo(ITypeDescriptorContext context, Type destinationType)
        {
            if (destinationType == typeof(string)) return true;
            return base.CanConvertTo(context, destinationType);
        }
        /// <summary>
        /// 自定义字符串转换，以位运算符(|)隔开
        /// </summary>
        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            if (value == null)
            {
                throw base.GetConvertFromException(value);
            }
            if (value is string str)
            {
                var strs = str.Split('|');
                try
                {
                    var imageConverter = new ImageSourceConverter();
                    return new ImageSourceEXT(strs.Length > 0 ? (ImageSource)imageConverter.ConvertFrom(context, culture, strs[0]) : null,
                        strs.Length > 1 ? (ImageSource)imageConverter.ConvertFrom(context, culture, strs[1]) : null,
                        strs.Length > 2 ? (ImageSource)imageConverter.ConvertFrom(context, culture, strs[2]) : null);
                }
                catch (Exception)
                {
                    return null;
                }
            }
            return base.ConvertFrom(context, culture, value);
        }
        /// <summary>
        /// </summary>
        public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
        {
            //原实现两个分支写反：非 string 目标返回了字符串。目标为 string 时取 ToString，其余交给基类
            if (destinationType == typeof(string)) return value?.ToString();
            return base.ConvertTo(context, culture, value, destinationType);
        }
    }
}
