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
using System.Windows.Markup;
using System.Windows.Media;

namespace Paway.WPF
{
    /// <summary>
    /// 自定义线性渐变的Color颜色
    /// </summary>
    [TypeConverter(typeof(ColorLinearConverter))]
    public class ColorLinear : BaseModelInfo, IEquatable<ColorLinear>
    {
        private Color start = PMethod.ThemeColor(PConfig.Alpha - PConfig.Interval * 3);
        /// <summary>
        /// 起始颜色
        /// <para>默认值：80</para>
        /// </summary>
        public Color Start { get { return start; } set { start = value; OnPropertyChanged(); } }
        private Color end = PMethod.ThemeColor();
        /// <summary>
        /// 终点颜色
        /// <para>默认值：200</para>
        /// </summary>
        public Color End { get { return end; } set { end = value; OnPropertyChanged(); } }
        /// <summary>
        /// 颜色Alpha值变量
        /// </summary>
        public int Alpha { get; set; } = 100;

        /// <summary>
        /// </summary>
        public override string ToString()
        {
            if (End != Start) return $"{Start};{End};{Alpha}";
            return $"{Start}";
        }
        /// <summary>
        /// </summary>
        public ColorLinear()
        {
            PConfig.ColorChangedWeak.Subscribe(Config_ColorChanged);
        }
        private void Config_ColorChanged(Color obj)
        {
            if (this.Start is Color start && start.R == obj.R && start.G == obj.G && start.B == obj.B)
            {
                this.Start = PMethod.ThemeColor(start.A);
            }
            if (this.End is Color end && end.R == obj.R && end.G == obj.G && end.B == obj.B)
            {
                this.End = PMethod.ThemeColor(end.A);
            }
        }
        /// <summary>
        /// 主题色：普通、鼠标移过、alpha变量
        /// </summary>
        public ColorLinear(byte start, byte end) : this(PMethod.ThemeColor(start), PMethod.ThemeColor(end)) { }
        /// <summary>
        /// </summary>
        public ColorLinear(Color? start, Color? end = null, int? alpha = null, ColorLinear value = null) : this()
        {
            if (alpha != null) Alpha = alpha.Value;
            else if (value != null) Alpha = value.Alpha;

            if (start != null) Start = start.Value;
            else if (value != null) Start = value.Start;

            if (end != null) End = end.Value;
            else if (start != null) Reset(start.Value, Alpha);
            else if (value != null) End = value.End;
        }
        /// <summary>
        /// 设置所有颜色，指定Alpha变量
        /// </summary>
        private ColorLinear Reset(Color color, int alpha = 165)
        {
            Start = color;
            End = color.ToAlpha(color.A + alpha);
            return this;
        }
        /// <summary>
        /// </summary>
        public bool Equals(ColorLinear other)
        {
            if (other is null) return false;//x.Equals(null) 会选中强类型重载，原实现直接 NRE
            return Start.Equals(other.Start) && End.Equals(other.End) && Alpha.Equals(other.Alpha);
        }
        /// <summary>
        /// 与非泛型调用保持一致
        /// </summary>
        public override bool Equals(object obj)
        {
            return obj is ColorLinear other && Equals(other);
        }
        /// <summary>
        /// </summary>
        public override int GetHashCode()
        {
            unchecked
            {
                var hash = Start.GetHashCode();
                hash = (hash * 397) ^ End.GetHashCode();
                return (hash * 397) ^ Alpha;
            }
        }
    }
    /// <summary>
    /// 字符串转ColorLinear
    /// </summary>
    internal class ColorLinearConverter : TypeConverter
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
        /// 自定义字符串转换，以分号(;)隔开
        /// </summary>
        public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
        {
            if (value == null)
            {
                throw base.GetConvertFromException(value);
            }
            if (value is string str)
            {
                var old = PMethod.GetValue<ColorLinear>(context);

                var strs = str.Split(';');
                Color? start = null;
                Color? end = null;
                int? alpha = null;
                if (strs.Length > 0)
                {
                    if (!string.IsNullOrEmpty(strs[0])) start = Parse(strs[0]);
                    else if (old != null) start = old.Start;
                }
                if (strs.Length > 1)
                {
                    if (!string.IsNullOrEmpty(strs[1])) end = Parse(strs[1]);
                    else if (old != null) end = old.End;
                }
                if (strs.Length > 2)
                {
                    //原始实现用 Convert.ToInt32(strs[2], culture)：非法输入直接抛 FormatException 使 XAML 加载失败，且结果受区域设置影响
                    if (!string.IsNullOrEmpty(strs[2]))
                    {
                        if (int.TryParse(strs[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out var alphaValue)) alpha = alphaValue;
                    }
                    else if (old != null) alpha = old.Alpha;
                }
                return new ColorLinear(start, end, alpha, old);
            }
            return base.ConvertFrom(context, culture, value);
        }
        private Color Parse(string str)
        {
            if (byte.TryParse(str, out byte alpha))
            {
                return PMethod.ThemeColor(alpha);
            }
            return str.ToColor();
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
