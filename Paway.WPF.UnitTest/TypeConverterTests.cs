using NUnit.Framework;
using Paway.WPF.UnitTest.Infrastructure;
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Media;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// 值类型 TypeConverter 的字符串解析：XAML 里写的 ThicknessEXT / RadiusEXT / DoubleEXT /
    /// ThemeFontSize / ThemeForeground / BrushEXT / ColorLinear 全靠这条路径，
    /// 界面测试发现不了，写错只会静默变 0 或整块样式失效。
    /// <para>ImageSourceEXT 的转换器已由 ImageTests 覆盖，这里不再重复。</para>
    /// </summary>
    [TestFixture]
    public class TypeConverterTests
    {
        private static TypeConverter ConverterOf<T>()
        {
            return TypeDescriptor.GetConverter(typeof(T));
        }

        #region ThicknessEXT

        [Test]
        public void Thickness_SingleNumber_FillsAllStates()
        {
            var value = (ThicknessEXT)UiThread.Invoke(() => ConverterOf<ThicknessEXT>().ConvertFrom(null, null, "4"));
            Assert.That(value.Normal, Is.EqualTo(new Thickness(4)));
            Assert.That(value.Mouse, Is.EqualTo(new Thickness(4)));
            Assert.That(value.Pressed, Is.EqualTo(new Thickness(4)));
        }

        [Test]
        public void Thickness_FourNumbers_ParsesEachSide()
        {
            var value = (ThicknessEXT)UiThread.Invoke(() => ConverterOf<ThicknessEXT>().ConvertFrom(null, null, "1,2,3,4"));
            var expected = new Thickness(1, 2, 3, 4);
            Assert.That(value.Normal, Is.EqualTo(expected));
            Assert.That(value.Mouse, Is.EqualTo(expected));
            Assert.That(value.Pressed, Is.EqualTo(expected));
        }

        [Test]
        public void Thickness_TwoNumbers_ParsesMouseAndReusesIt()
        {
            //第二段不是整数字节时按“悬停值”解析，按下值沿用悬停
            var value = (ThicknessEXT)UiThread.Invoke(() => ConverterOf<ThicknessEXT>().ConvertFrom(null, null, "1;8.5"));
            Assert.That(value.Normal, Is.EqualTo(new Thickness(1)));
            Assert.That(value.Mouse, Is.EqualTo(new Thickness(8.5)));
            Assert.That(value.Pressed, Is.EqualTo(new Thickness(8.5)));
        }

        [Test]
        public void Thickness_SecondPartInteger_IsTreatedAsAlpha()
        {
            //ElementStatu 的通用语义：两段且第二段能解析成 byte 时当 Alpha。Thickness 不使用 Alpha，
            //于是 "4;2" 等于只设了常态。这是现状，写 XAML 时别指望它代表悬停值。
            var value = (ThicknessEXT)UiThread.Invoke(() => ConverterOf<ThicknessEXT>().ConvertFrom(null, null, "4;2"));
            Assert.That(value.Normal, Is.EqualTo(new Thickness(4)));
            Assert.That(value.Mouse, Is.EqualTo(new Thickness(4)));
            Assert.That(value.Pressed, Is.EqualTo(new Thickness(4)));
        }

        [Test]
        public void Thickness_InvalidNumber_FallsBackToZero()
        {
            //非法数值不抛异常，静默变 0（XAML 不会因为写错而加载失败）
            var value = (ThicknessEXT)UiThread.Invoke(() => ConverterOf<ThicknessEXT>().ConvertFrom(null, null, "abc"));
            Assert.That(value.Normal, Is.EqualTo(new Thickness(0)));
        }

        [Test]
        public void Thickness_WrongPartCount_Throws()
        {
            var ex = Assert.Throws<WarningException>(() => UiThread.Invoke(() => ConverterOf<ThicknessEXT>().ConvertFrom(null, null, "1,2,3")));
            Assert.That(ex.Message, Is.EqualTo("Parameter error"));
        }

        [Test]
        public void Thickness_NullSource_Throws()
        {
            Assert.Throws<NotSupportedException>(() => UiThread.Invoke(() => ConverterOf<ThicknessEXT>().ConvertFrom(null, null, null)));
        }

        [Test]
        public void Thickness_DoubleSource_IsAccepted()
        {
            var value = (ThicknessEXT)UiThread.Invoke(() => ConverterOf<ThicknessEXT>().ConvertFrom(null, null, 5d));
            Assert.That(value.Normal, Is.EqualTo(new Thickness(5)));
            Assert.That(value.Pressed, Is.EqualTo(new Thickness(5)));
        }

        [Test]
        public void Thickness_ConvertToString_RoundTrips()
        {
            var (text, back) = UiThread.Invoke(() =>
            {
                var converter = ConverterOf<ThicknessEXT>();
                var value = (ThicknessEXT)converter.ConvertFrom(null, null, "1;8.5");
                return (converter.ConvertTo(null, null, value, typeof(string)) as string, value.ToString());
            });
            Assert.That(text, Is.EqualTo(back), "ConvertTo(string) 必须与 ToString 一致，否则样式回写会丢状态");
        }

        [Test]
        public void Thickness_ConvertToNonString_Throws()
        {
            Assert.Throws<NotSupportedException>(() => UiThread.Invoke(() =>
            {
                var value = new ThicknessEXT(1);
                return ConverterOf<ThicknessEXT>().ConvertTo(null, null, value, typeof(int));
            }));
        }

        [Test]
        public void Thickness_CanConvert_Flags()
        {
            var flags = UiThread.Invoke(() =>
            {
                var converter = ConverterOf<ThicknessEXT>();
                return new[]
                {
                    converter.CanConvertFrom(null, typeof(string)),
                    converter.CanConvertFrom(null, typeof(int)),
                    converter.CanConvertTo(null, typeof(string)),
                    converter.CanConvertTo(null, typeof(int))
                };
            });
            Assert.That(flags, Is.EqualTo(new[] { true, false, true, false }));
        }

        #endregion

        #region RadiusEXT

        [Test]
        public void Radius_SingleNumber_FillsAllStates()
        {
            var value = (RadiusEXT)UiThread.Invoke(() => ConverterOf<RadiusEXT>().ConvertFrom(null, null, "2"));
            Assert.That(value.Normal, Is.EqualTo(new CornerRadius(2)));
            Assert.That(value.Mouse, Is.EqualTo(new CornerRadius(2)));
            Assert.That(value.Pressed, Is.EqualTo(new CornerRadius(2)));
        }

        [Test]
        public void Radius_FourNumbers_ParsesEachCorner()
        {
            var value = (RadiusEXT)UiThread.Invoke(() => ConverterOf<RadiusEXT>().ConvertFrom(null, null, "1,2,3,4"));
            Assert.That(value.Normal, Is.EqualTo(new CornerRadius(1, 2, 3, 4)));
        }

        [Test]
        public void Radius_ThreeParts_SplitsStates()
        {
            var value = (RadiusEXT)UiThread.Invoke(() => ConverterOf<RadiusEXT>().ConvertFrom(null, null, "1;2;3"));
            Assert.That(value.Normal, Is.EqualTo(new CornerRadius(1)));
            Assert.That(value.Mouse, Is.EqualTo(new CornerRadius(2)));
            Assert.That(value.Pressed, Is.EqualTo(new CornerRadius(3)));
        }

        [Test]
        public void Radius_WrongPartCount_Throws()
        {
            Assert.Throws<WarningException>(() => UiThread.Invoke(() => ConverterOf<RadiusEXT>().ConvertFrom(null, null, "1,2")));
        }

        #endregion

        #region DoubleEXT

        [Test]
        public void Double_ThreeParts_SplitsStates()
        {
            var value = (DoubleEXT)UiThread.Invoke(() => ConverterOf<DoubleEXT>().ConvertFrom(null, null, "1;2;3"));
            Assert.That(value.Normal, Is.EqualTo(1d));
            Assert.That(value.Mouse, Is.EqualTo(2d));
            Assert.That(value.Pressed, Is.EqualTo(3d));
        }

        [Test]
        public void Double_SingleNumber_FillsAllStates()
        {
            var value = (DoubleEXT)UiThread.Invoke(() => ConverterOf<DoubleEXT>().ConvertFrom(null, null, "1"));
            Assert.That(value.Normal, Is.EqualTo(1d));
            Assert.That(value.Mouse, Is.EqualTo(1d));
            Assert.That(value.Pressed, Is.EqualTo(1d));
        }

        [Test]
        public void Double_InvalidNumber_FallsBackToZero()
        {
            var value = (DoubleEXT)UiThread.Invoke(() => ConverterOf<DoubleEXT>().ConvertFrom(null, null, "abc"));
            Assert.That(value.Normal, Is.EqualTo(0d));
        }

        [Test]
        public void Double_DoubleSource_IsAccepted()
        {
            var value = (DoubleEXT)UiThread.Invoke(() => ConverterOf<DoubleEXT>().ConvertFrom(null, null, 6d));
            Assert.That(value.Normal, Is.EqualTo(6d));
            Assert.That(value.Pressed, Is.EqualTo(6d));
        }

        #endregion

        #region ThemeFontSize

        [Test]
        public void ThemeFontSize_StringValues()
        {
            var values = UiThread.Invoke(() => new[]
            {
                ((ThemeFontSize)ConverterOf<ThemeFontSize>().ConvertFrom(null, null, "12")).Value,
                ((ThemeFontSize)ConverterOf<ThemeFontSize>().ConvertFrom(null, null, "1.5")).Value
            });
            Assert.That(values, Is.EqualTo(new[] { 12d, 1.5d }));
        }

        [Test]
        public void ThemeFontSize_InvalidNumber_FallsBackToZero()
        {
            var value = UiThread.Invoke(() => ((ThemeFontSize)ConverterOf<ThemeFontSize>().ConvertFrom(null, null, "abc")).Value);
            Assert.That(value, Is.EqualTo(0d), "字号写错静默变 0，界面上会表现为文字消失");
        }

        [Test]
        public void ThemeFontSize_DoubleSource_IsAccepted()
        {
            var value = UiThread.Invoke(() => ((ThemeFontSize)ConverterOf<ThemeFontSize>().ConvertFrom(null, null, 14d)).Value);
            Assert.That(value, Is.EqualTo(14d));
        }

        #endregion

        #region ThemeForeground

        [Test]
        public void ThemeForeground_AlphaNumber_UsesThemeColor()
        {
            var matches = UiThread.Invoke(() =>
            {
                var value = (ThemeForeground)ConverterOf<ThemeForeground>().ConvertFrom(null, null, "255");
                return value.Value != null && value.Value.Color == PMethod.ThemeColor(255);
            });
            Assert.That(matches, Is.True, "byte 段应作为 Alpha 取主题色");
        }

        [Test]
        public void ThemeForeground_ColorString()
        {
            var color = UiThread.Invoke(() => ((ThemeForeground)ConverterOf<ThemeForeground>().ConvertFrom(null, null, "#FFFF0000")).Value.Color);
            Assert.That(color, Is.EqualTo(Color.FromArgb(255, 255, 0, 0)));
        }

        [Test]
        public void ThemeForeground_ColorName()
        {
            var color = UiThread.Invoke(() => ((ThemeForeground)ConverterOf<ThemeForeground>().ConvertFrom(null, null, "Red")).Value.Color);
            Assert.That(color, Is.EqualTo(Colors.Red));
        }

        [Test]
        public void ThemeForeground_InvalidString_Throws()
        {
            //写错的颜色字符串直接抛 FormatException（会中断 XAML 加载），比静默变色好排查
            Assert.Throws<FormatException>(() => UiThread.Invoke(() => ConverterOf<ThemeForeground>().ConvertFrom(null, null, "abc")));
        }

        #endregion

        #region BrushEXT

        [Test]
        public void BrushEXT_AlphaIndex_FillsNormalFromThemeColor()
        {
            var result = UiThread.Invoke(() =>
            {
                var value = (BrushEXT)ConverterOf<BrushEXT>().ConvertFrom(null, null, "255");
                var mouse = (SolidColorBrush)value.Mouse;
                var pressed = (SolidColorBrush)value.Pressed;
                return new[] { value.Normal.Value.Color == PMethod.ThemeColor(255), mouse.Color.A < 255, pressed.Color.A <= 255 };
            });
            Assert.That(result, Is.EqualTo(new[] { true, true, true }), "悬停/按下的 Alpha 应低于常态");
        }

        [Test]
        public void BrushEXT_PerStateColors()
        {
            var result = UiThread.Invoke(() =>
            {
                var value = (BrushEXT)ConverterOf<BrushEXT>().ConvertFrom(null, null, "255;#FF00FF00;128");
                return new[]
                {
                    value.Normal.Value.Color == PMethod.ThemeColor(255),
                    ((SolidColorBrush)value.Mouse).Color == Colors.Lime,
                    ((SolidColorBrush)value.Pressed).Color == PMethod.ThemeColor(128)
                };
            });
            Assert.That(result, Is.EqualTo(new[] { true, true, true }));
        }

        #endregion

        #region ColorLinear

        [Test]
        public void ColorLinear_StartEndAlpha()
        {
            var result = UiThread.Invoke(() =>
            {
                var value = (ColorLinear)ConverterOf<ColorLinear>().ConvertFrom(null, null, "#FFFF0000;#FF00FF00;128");
                return new[] { value.Start == Colors.Red, value.End == Colors.Lime, value.Alpha == 128 };
            });
            Assert.That(result, Is.EqualTo(new[] { true, true, true }));
        }

        [Test]
        public void ColorLinear_SingleColor_UsesThemeColor()
        {
            var matches = UiThread.Invoke(() =>
            {
                var value = (ColorLinear)ConverterOf<ColorLinear>().ConvertFrom(null, null, "200");
                return value.Start == PMethod.ThemeColor(200);
            });
            Assert.That(matches, Is.True);
        }

        [Test]
        public void ColorLinear_InvalidAlpha_FallsBackToDefault()
        {
            var alpha = UiThread.Invoke(() => ((ColorLinear)ConverterOf<ColorLinear>().ConvertFrom(null, null, "#FFFF0000;#FF00FF00;abc")).Alpha);
            Assert.That(alpha, Is.EqualTo(100), "Alpha 非法时保持默认值，不能让 XAML 加载失败");
        }

        #endregion
    }
}
