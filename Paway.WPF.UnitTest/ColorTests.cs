using NUnit.Framework;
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
    [TestFixture]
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
        [Test]
        public void ToAlpha_ChangesOnlyAlphaChannel()
        {
            var color = ColorOf(10, 20, 30, 40);
            var result = UiThread.Invoke(() => color.ToAlpha(200));
            Assert.That(result, Is.EqualTo(ColorOf(200, 20, 30, 40)));
        }

        [TestCase(-1, 0)]
        [TestCase(0, 0)]
        [TestCase(255, 255)]
        [TestCase(256, 255)]
        [TestCase(9999, 255)]
        public void ToAlpha_ClampsToByteRange(int alpha, int expected)
        {
            var result = UiThread.Invoke(() => Colors.Red.ToAlpha(alpha));
            Assert.That(result.A, Is.EqualTo((byte)expected));
        }

        [Test]
        public void ToAlpha_TransparentStaysTransparent()
        {
            var result = UiThread.Invoke(() => Colors.Transparent.ToAlpha(200));
            Assert.That(result.A, Is.EqualTo(0), "透明色设置透明度没有意义，应保持透明");
        }
        #endregion

        #region AddLight
        [Test]
        public void AddLight_PositiveMakesDarkerColorsLighter()
        {
            var result = UiThread.Invoke(() => ColorOf(255, 0, 0, 0).AddLight(30));
            Assert.That(result.R, Is.GreaterThan(0).And.LessThan(255));
            Assert.That(result.G, Is.EqualTo(result.R).Within(2), "灰阶变亮后三通道仍应相等");
            Assert.That(result.B, Is.EqualTo(result.R).Within(2));
        }

        [Test]
        public void AddLight_NegativeMakesLightColorsDarker()
        {
            var result = UiThread.Invoke(() => ColorOf(255, 255, 255, 255).AddLight(-90));
            Assert.That(result.R, Is.LessThan(255).And.GreaterThan(0));
        }

        [Test]
        public void AddLight_PreservesAlpha()
        {
            var result = UiThread.Invoke(() => ColorOf(77, 10, 20, 30).AddLight(30));
            Assert.That(result.A, Is.EqualTo(77), "调亮度不能改变透明度");
        }

        [Test]
        public void AddLight_DoubleSetsLuminanceDirectly()
        {
            var dark = UiThread.Invoke(() => Colors.DodgerBlue.AddLight(0.2));
            var light = UiThread.Invoke(() => Colors.DodgerBlue.AddLight(0.8));
            Assert.That(Hsl(dark)[2], Is.EqualTo(0.2).Within(0.01));
            Assert.That(Hsl(light)[2], Is.EqualTo(0.8).Within(0.01));
        }

        [Test]
        public void AddLight_HueAndSaturationArePreserved()
        {
            var origin = Colors.DodgerBlue;
            var result = UiThread.Invoke(() => origin.AddLight(20));
            Assert.That(Hsl(result)[0], Is.EqualTo(Hsl(origin)[0]).Within(0.01), "调亮度不应改变色相");
            Assert.That(Hsl(result)[1], Is.EqualTo(Hsl(origin)[1]).Within(0.02));
        }
        #endregion

        #region 解析
        [TestCase("#FFFF0000", 255, 255, 0, 0)]
        [TestCase("#FF00FF00", 255, 0, 255, 0)]
        [TestCase("#0000FF", 255, 0, 0, 255)]      //6 位默认不透明
        public void ToColor_ParsesHex(string text, byte a, byte r, byte g, byte b)
        {
            Assert.That(UiThread.Invoke(() => text.ToColor()), Is.EqualTo(ColorOf(a, r, g, b)));
        }

        [Test]
        public void ToColor_ParsesKnownName()
        {
            Assert.That(UiThread.Invoke(() => "Red".ToColor()), Is.EqualTo(Colors.Red));
            Assert.That(UiThread.Invoke(() => "Transparent".ToColor()), Is.EqualTo(Colors.Transparent));
        }

        [Test]
        public void ToColor_InvalidTextThrows()
        {
            Assert.Throws<FormatException>(() => UiThread.Invoke(() => "不是颜色".ToColor()));
        }

        [Test]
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

            Assert.That(result[0], Is.EqualTo(Colors.Transparent));
            Assert.That(result[1], Is.EqualTo(Colors.Orange));
            Assert.That(result[2], Is.EqualTo(Colors.Red), "渐变画刷取第一个色标");
            Assert.That(result[3], Is.EqualTo(Colors.Green));
        }

        [Test]
        public void ToBrush_KeepsColor()
        {
            var color = UiThread.Invoke(() =>
            {
                var brush = Colors.SeaGreen.ToBrush();
                return brush.Color;
            });
            Assert.That(color, Is.EqualTo(Colors.SeaGreen));
        }
        #endregion

        #region 枚举颜色
        [Test]
        public void ColorType_MapsToThemeAndStateColors()
        {
            Assert.That(UiThread.Invoke(() => ColorType.Success.Color()), Is.EqualTo(PConfig.Success));
            Assert.That(UiThread.Invoke(() => ColorType.Warn.Color()), Is.EqualTo(PConfig.Warn));
            Assert.That(UiThread.Invoke(() => ColorType.Error.Color()), Is.EqualTo(PConfig.Error));
            Assert.That(UiThread.Invoke(() => ColorType.Info.Color()), Is.EqualTo(PConfig.Info));
            Assert.That(UiThread.Invoke(() => ColorType.Disable.Color()), Is.EqualTo(Colors.DarkGray));
            Assert.That(UiThread.Invoke(() => ColorType.None.Color()), Is.EqualTo(Colors.Transparent));
        }

        [Test]
        public void ColorType_HighIsDarkerThanThemeColor()
        {
            var theme = UiThread.Invoke(() => PConfig.Color);
            var high = UiThread.Invoke(() => ColorType.High.Color());
            Assert.That(Hsl(high)[2], Is.LessThan(Hsl(theme)[2]), "High 应是主题色的深色版本");
        }

        [Test]
        public void EnumColor_ReadsColorAttribute()
        {
            Assert.That(UiThread.Invoke(() => TestLevel.Alpha.Color()), Is.EqualTo(ColorOf(255, 1, 2, 3)));
            Assert.That(UiThread.Invoke(() => TestLevel.Beta.Color()), Is.EqualTo(ColorOf(128, 4, 5, 6)));
        }

        [Test]
        public void EnumColor_WithoutAttributeIsTransparent()
        {
            Assert.That(UiThread.Invoke(() => TestLevel.Plain.Color()), Is.EqualTo(Colors.Transparent));
            Assert.That(UiThread.Invoke(() => ((Enum)null).Color()), Is.EqualTo(Colors.Transparent));
        }

        [Test]
        public void MemberColor_WithoutAttributeIsTransparent()
        {
            var field = typeof(TestLevel).GetField("Plain");
            Assert.That(UiThread.Invoke(() => field.Color()), Is.EqualTo(Colors.Transparent));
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
