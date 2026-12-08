using Paway.Helper;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Interop;
using System.Windows.Media;

namespace Paway.WPF
{
    /// <summary>
    /// WPF转换器 
    /// <para>扩展帮助类</para>
    /// </summary>
    public static partial class WPFConverHelper
    {
        #region System
        /// <summary>
        /// 获取控件窗体句柄
        /// </summary>
        public static IntPtr Handle(this DependencyObject obj)
        {
            if (obj.Parent(out Window window))
            {
                return Handle(window);
            }
            return IntPtr.Zero;
        }
        /// <summary>
        /// 获取窗体句柄
        /// </summary>
        public static IntPtr Handle(this Window window)
        {
            var helper = new WindowInteropHelper(window);
            var handle = helper.Handle;
            if (handle == IntPtr.Zero) handle = helper.EnsureHandle();
            return handle;
        }

        #endregion

        #region Labbda表达式
        /// <summary>
        /// 自动生成泛型谓词条件
        /// </summary>
        public static Func<T, bool> Predicate<T>(this ObservableCollection<DataGridColumn> columns, string value, Func<T, bool> filter = null)
        {
            return typeof(T).Predicate(columns, value, filter);
        }
        /// <summary>
        /// 自动生成泛型谓词条件
        /// </summary>
        public static Func<T, bool> Predicate<T>(this Type type, ObservableCollection<DataGridColumn> columns, string value, Func<T, bool> filter = null)
        {
            var list = new List<string>();
            foreach (var column in columns)
            {
                if (column.Visibility != Visibility.Visible) continue;
                var name = column.Header.ToStrings();
                if (column.ClipboardContentBinding is Binding binding)
                {
                    name = binding.Path.Path;
                }
                list.Add(name);
            }
            return type.Predicate(list, value, filter);
        }

        #endregion

        #region Resources
        /// <summary>
        /// 从Resource文件读取文本
        /// </summary>
        public static string ToText(this Uri uri)
        {
            var resource = Application.GetResourceStream(uri);
            if (resource?.Stream == null) return null;
            using (var reader = new StreamReader(resource.Stream, Encoding.UTF8))
            {
                var txt = reader.ReadToEnd();
                return txt;
            }
        }
        /// <summary>
        /// 从Resource文件读取byte[]
        /// </summary>
        public static byte[] ToBuffer(this Uri uri)
        {
            var resource = Application.GetResourceStream(uri);
            if (resource?.Stream == null) return null;
            using (var stream = resource.Stream)
            {
                //Stream.Read 不保证一次读满（跨程序集资源/NETModule 流会分块返回），
                //原实现按 Length 分配后单次 Read，分块时尾部补零导致数据损坏；用 CopyTo 循环读取
                var capacity = stream.CanSeek ? (int)stream.Length : 0;
                using (var memory = new MemoryStream(capacity))
                {
                    stream.CopyTo(memory);
                    return memory.ToArray();
                }
            }
        }
        /// <summary>
        /// 从Resource文件读取Icon
        /// </summary>
        public static System.Drawing.Icon ToIcon(this Uri uri)
        {
            var resource = Application.GetResourceStream(uri);
            if (resource?.Stream == null) return null;
            using (var stream = resource.Stream)
            {
                return new System.Drawing.Icon(stream, new System.Drawing.Size(64, 64));
            }
        }
        /// <summary>
        /// 从Resource文件读取Bitmap
        /// </summary>
        public static System.Drawing.Bitmap ToBitmap(this Uri uri)
        {
            var resource = Application.GetResourceStream(uri);
            if (resource?.Stream == null) return null;
            using (var stream = resource.Stream)
            using (var ms = new MemoryStream())
            {
                stream.CopyTo(ms);
                ms.Position = 0;
                return new System.Drawing.Bitmap(ms);
            }
        }

        #endregion

        #region Color转换
        /// <summary>
        /// 指定颜色透明度(Alpha)
        /// </summary>
        public static Color ToAlpha(this Color color, int alpha)
        {
            if (color == Colors.Transparent) alpha = 0;
            if (alpha < 0) alpha = 0;
            else if (alpha > 255) alpha = 255;
            return System.Windows.Media.Color.FromArgb((byte)alpha, color.R, color.G, color.B);
        }
        /// <summary>
        /// 颜色转换(Add)
        /// </summary>
        public static Color AddLight(this Color color, int value)
        {
            var result = RGBToHSL(color.R / 255.0, color.G / 255.0, color.B / 255.0);
            var l = result[2] + value * 1.0 / 240;
            return HSLToRGB(color.A, result[0], result[1], l);
        }
        /// <summary>
        /// 颜色转换(Mult)
        /// </summary>
        public static Color AddLight(this Color color, double value)
        {
            var result = RGBToHSL(color.R / 255.0, color.G / 255.0, color.B / 255.0);
            return HSLToRGB(color.A, result[0], result[1], value);
        }
        /// <summary>
        /// RGB空间到HSL空间的转换
        /// 色调-饱和度-亮度(HSB) 转 Color
        /// </summary>
        private static Color HSLToRGB(byte alpha, double h, double s, double l)
        {
            if (l < 0) l = 0;
            if (l > 1) l = 1;
            double R, G, B;
            double var1, var2;
            if (s == 0) //HSL values = 0 ÷ 1
            {
                R = l * 255.0; //RGB results = 0 ÷ 255
                G = l * 255.0;
                B = l * 255.0;
            }
            else
            {
                if (l < 0.5) var2 = l * (1 + s);
                else var2 = l + s - s * l;

                var1 = 2.0 * l - var2;

                R = 255.0 * Hue2RGB(var1, var2, h + 1.0 / 3.0);
                G = 255.0 * Hue2RGB(var1, var2, h);
                B = 255.0 * Hue2RGB(var1, var2, h - 1.0 / 3.0);
            }

            var r = (byte)R.ToInt();
            var g = (byte)G.ToInt();
            var b = (byte)B.ToInt();
            return System.Windows.Media.Color.FromArgb(alpha, r, g, b);
        }
        private static double Hue2RGB(double v1, double v2, double vH)
        {
            if (vH < 0) vH += 1;
            if (vH > 1) vH -= 1;
            if (6.0 * vH < 1) return v1 + (v2 - v1) * 6.0 * vH;
            if (2.0 * vH < 1) return v2;
            if (3.0 * vH < 2) return v1 + (v2 - v1) * (2.0 / 3.0 - vH) * 6.0;
            return v1;
        }
        /// <summary>
        /// RGB空间到HSL空间的转换
        /// Color 转 色调-饱和度-亮度(HSB)
        /// </summary>
        internal static double[] RGBToHSL(double r, double g, double b)
        {
            double Max, Min, delR, delG, delB, delMax;

            Min = Math.Min(r, Math.Min(g, b)); //Min. value of RGB
            Max = Math.Max(r, Math.Max(g, b)); //Max. value of RGB
            delMax = Max - Min; //Delta RGB value

            var L = (Max + Min) / 2.0;
            double H = 0, S;
            if (delMax == 0) //This is a gray, no chroma...
            {
                //H = 2.0/3.0;          //Windows下S值为0时，H值始终为160（2/3*240）
                H = 0; //HSL results = 0 ÷ 1
                S = 0;
            }
            else //Chromatic data...
            {
                if (L < 0.5) S = delMax / (Max + Min);
                else S = delMax / (2 - Max - Min);

                delR = ((Max - r) / 6.0 + delMax / 2.0) / delMax;
                delG = ((Max - g) / 6.0 + delMax / 2.0) / delMax;
                delB = ((Max - b) / 6.0 + delMax / 2.0) / delMax;

                if (r == Max) H = delB - delG;
                else if (g == Max) H = 1.0 / 3.0 + delR - delB;
                else if (b == Max) H = 2.0 / 3.0 + delG - delR;

                if (H < 0) H += 1;
                if (H > 1) H -= 1;
            }

            var HSL = new double[3] { H, S, L };
            return HSL;
        }

        /// <summary>
        /// Color->Brush
        /// </summary>
        public static SolidColorBrush ToBrush(this Color color)
        {
            return new SolidColorBrush(color);
        }
        /// <summary>
        /// String->Color
        /// <para>"#FFFFFF".ToColor()</para>
        /// </summary>
        public static Color ToColor(this string color)
        {
            return (Color)ColorConverter.ConvertFromString(color);
        }
        /// <summary>
        /// Brush->Color
        /// </summary>
        public static Color ToColor(this Brush brush)
        {
            if (brush == null) return Colors.Transparent;
            if (brush is SolidColorBrush solid) return solid.Color;
            if (brush is LinearGradientBrush line) return line.GradientStops[0].Color;
            if (brush is RadialGradientBrush radial) return radial.GradientStops[0].Color;
            return Colors.Transparent;
        }

        #endregion

        #region Color特性
        /// <summary>
        /// 特性-枚举颜色
        /// </summary>
        public static Color Color(this ColorType type)
        {
            switch (type)
            {
                case ColorType.Color: return PConfig.Color;
                case ColorType.High: return PConfig.Color.AddLight(-90);
                case ColorType.Foreground: return PConfig.Foreground;
                case ColorType.Background: return PConfig.Background;

                case ColorType.Success: return PConfig.Success;
                case ColorType.Warn: return PConfig.Warn;
                case ColorType.Error: return PConfig.Error;
                case ColorType.Info: return PConfig.Info;
                case ColorType.Disable: return Colors.DarkGray;

                default: return Colors.Transparent;
            }
        }
        /// <summary>
        /// 特性-枚举颜色
        /// </summary>
        public static Color Color(this MemberInfo pro)
        {
            var list = pro.GetCustomAttributes(typeof(ColorAttribute), false) as ColorAttribute[];
            if (list.Length == 1)
            {
                return list[0].Color;
            }
            return Colors.Transparent;
        }
        /// <summary>
        /// 获取枚举颜色
        /// </summary>
        public static Color Color(this Enum e)
        {
            if (e == null) return Colors.Transparent;
            var value = e.ToString();
            foreach (var field in e.GetType().GetFields(PConfig.FlagsEnum))
            {
                if (value == field.Name)
                {
                    return field.Color();
                }
            }
            return Colors.Transparent;
        }

        #endregion
    }
}
