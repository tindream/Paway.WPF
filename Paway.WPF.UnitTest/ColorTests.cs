using Xunit;
using Paway.WPF.UnitTest.Infrastructure;
using System;
using System.Reflection;
using System.Windows.Media;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// 颜色运算与解析断言
    /// <para>主题色、透明度、亮度都是在 HSL 空间里算的，界面上只看到"深浅不同"，
    /// 具体通道值必须靠断言锁住</para>
    /// </summary>
    public class ColorTests
    {
        private static Color ColorOf(byte a, byte r, byte g, byte b)
        {
            return System.Windows.Media.Color.FromArgb(a, r, g, b);
        }

        /// <summary>0=色相 1=饱和度 2=亮度（与库内 AddLight 使用同一套算法）</summary>
        private static double[] Hsl(Color color)
        {
            return WPFConverHelper.RGBToHSL(color.R / 255.0, color.G / 255.0, color.B / 255.0);
        }

        #region ToAlpha
        [Fact]
        public void ToAlpha_ChangesOnlyAlphaChannel()
        {
            var color = ColorOf(10, 20, 30, 40);
            var result = UiThread.Invoke(() => color.ToAlpha(200));
            Assert.Equal(ColorOf(200, 20, 30, 40), result);
        }

        [Theory]
        [InlineData(-1, 0)]
        [InlineData(0, 0)]
        [InlineData(255, 255)]
        [InlineData(256, 255)]
        [InlineData(9999, 255)]
        public void ToAlpha_ClampsToByteRange(int alpha, int expected)
        {
            var result = UiThread.Invoke(() => Colors.Red.ToAlpha(alpha));
            Assert.Equal((byte)expected, result.A);
        }

        [Fact]
        public void ToAlpha_TransparentStaysTransparent()
        {
            var result = UiThread.Invoke(() => Colors.Transparent.ToAlpha(200));
            Assert.Equal(0, result.A);  // 透明色设置透明度没有意义，应保持透明
        }
        #endregion

        #region AddLight
        [Fact]
        public void AddLight_PositiveMakesDarkerColorsLighter()
        {
            var result = UiThread.Invoke(() => ColorOf(255, 0, 0, 0).AddLight(30));
            Assert.True(result.R > 0);
            Assert.True(result.R < 255);
            Assert.Equal(result.R, result.G, 2.0);  // 灰阶变亮后三通道仍应相等
            Assert.Equal(result.R, result.B, 2.0);
        }

        [Fact]
        public void AddLight_NegativeMakesLightColorsDarker()
        {
            var result = UiThread.Invoke(() => ColorOf(255, 255, 255, 255).AddLight(-90));
            Assert.True(result.R < 255);
            Assert.True(result.R > 0);
        }

        [Fact]
        public void AddLight_PreservesAlpha()
        {
            var result = UiThread.Invoke(() => ColorOf(77, 10, 20, 30).AddLight(30));
            Assert.Equal(77, result.A);  // 调亮度不能改变透明度
        }

        [Fact]
        public void AddLight_DoubleSetsLuminanceDirectly()
        {
            var dark = UiThread.Invoke(() => Colors.DodgerBlue.AddLight(0.2));
            var light = UiThread.Invoke(() => Colors.DodgerBlue.AddLight(0.8));
            Assert.Equal(0.2, Hsl(dark)[2], 0.01);
            Assert.Equal(0.8, Hsl(light)[2], 0.01);
        }

        [Fact]
        public void AddLight_HueAndSaturationArePreserved()
        {
            var origin = Colors.DodgerBlue;
            var result = UiThread.Invoke(() => origin.AddLight(20));
            Assert.Equal(Hsl(origin)[0], Hsl(result)[0], 0.01);  // 调亮度不应改变色相
            Assert.Equal(Hsl(origin)[1], Hsl(result)[1], 0.02);
        }
        #endregion

        #region 解析
        [Theory]
        [InlineData("#FFFF0000", 255, 255, 0, 0)]
        [InlineData("#FF00FF00", 255, 0, 255, 0)]
        [InlineData("#0000FF", 255, 0, 0, 255)]      //6 位默认不透明
        public void ToColor_ParsesHex(string text, byte a, byte r, byte g, byte b)
        {
            Assert.Equal(ColorOf(a, r, g, b), UiThread.Invoke(() => text.ToColor()));
        }

        [Fact]
        public void ToColor_ParsesKnownName()
        {
            Assert.Equal(Colors.Red, UiThread.Invoke(() => "Red".ToColor()));
            Assert.Equal(Colors.Transparent, UiThread.Invoke(() => "Transparent".ToColor()));
        }

        [Fact]
        public void ToColor_InvalidTextThrows()
        {
            Assert.Throws<FormatException>(() => UiThread.Invoke(() => "不是颜色".ToColor()));
        }

        [Fact]
        public void ToColor_FromBrushHandlesEveryBrushKind()
        {
            //画刷是 Freezable，必须在其所属线程内读取
            var result = UiThread.Invoke(() =>
            {
                var linear = new LinearGradientBrush { GradientStops = { new GradientStop(Colors.Red, 0), new GradientStop(Colors.Blue, 1) } };
                var radial = new RadialGradientBrush { GradientStops = { new GradientStop(Colors.Green, 0), new GradientStop(Colors.Black, 1) } };
                return new[]
                {
                    ((Brush)null).ToColor(),
                    new SolidColorBrush(Colors.Orange).ToColor(),
                    linear.ToColor(),
                    radial.ToColor()
                };
            });

            Assert.Equal(Colors.Transparent, result[0]);
            Assert.Equal(Colors.Orange, result[1]);
            Assert.Equal(Colors.Red, result[2]);  // 渐变画刷取第一个色标
            Assert.Equal(Colors.Green, result[3]);
        }

        [Fact]
        public void ToBrush_KeepsColor()
        {
            var color = UiThread.Invoke(() =>
            {
                var brush = Colors.SeaGreen.ToBrush();
                return brush.Color;
            });
            Assert.Equal(Colors.SeaGreen, color);
        }
        #endregion

        #region 枚举颜色
        [Fact]
        public void ColorType_MapsToThemeAndStateColors()
        {
            Assert.Equal(PConfig.Success, UiThread.Invoke(() => ColorType.Success.Color()));
            Assert.Equal(PConfig.Warn, UiThread.Invoke(() => ColorType.Warn.Color()));
            Assert.Equal(PConfig.Error, UiThread.Invoke(() => ColorType.Error.Color()));
            Assert.Equal(PConfig.Info, UiThread.Invoke(() => ColorType.Info.Color()));
            Assert.Equal(Colors.DarkGray, UiThread.Invoke(() => ColorType.Disable.Color()));
            Assert.Equal(Colors.Transparent, UiThread.Invoke(() => ColorType.None.Color()));
        }

        [Fact]
        public void ColorType_HighIsDarkerThanThemeColor()
        {
            var theme = UiThread.Invoke(() => PConfig.Color);
            var high = UiThread.Invoke(() => ColorType.High.Color());
            Assert.True((Hsl(high)[2]) < Hsl(theme)[2], "High 应是主题色的深色版本");
        }

        [Fact]
        public void EnumColor_ReadsColorAttribute()
        {
            Assert.Equal(ColorOf(255, 1, 2, 3), UiThread.Invoke(() => TestLevel.Alpha.Color()));
            Assert.Equal(ColorOf(128, 4, 5, 6), UiThread.Invoke(() => TestLevel.Beta.Color()));
        }

        [Fact]
        public void EnumColor_WithoutAttributeIsTransparent()
        {
            Assert.Equal(Colors.Transparent, UiThread.Invoke(() => TestLevel.Plain.Color()));
            Assert.Equal(Colors.Transparent, UiThread.Invoke(() => ((Enum)null).Color()));
        }

        [Fact]
        public void MemberColor_WithoutAttributeIsTransparent()
        {
            var field = typeof(TestLevel).GetField("Plain");
            Assert.Equal(Colors.Transparent, UiThread.Invoke(() => field.Color()));
        }

        private enum TestLevel
        {
            [Color(1, 2, 3)]
            Alpha,
            [Color(128, 4, 5, 6)]
            Beta,
            Plain,
        }
        #endregion
    }
}
