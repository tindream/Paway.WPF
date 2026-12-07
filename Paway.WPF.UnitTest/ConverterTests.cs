using NUnit.Framework;
using Paway.WPF.UnitTest.Infrastructure;
using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// 转换器逻辑断言
    /// <para>这些转换器在 XAML 里以资源方式挂在模板上，运行后只能看到结果、看不到分支，
    /// 空值/取反/钳制等分支必须靠断言覆盖</para>
    /// </summary>
    [TestFixture]
    public class ConverterTests
    {
        private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;
        private static object Convert(IValueConverter converter, object value, object parameter = null)
        {
            return UiThread.Invoke(() => converter.Convert(value, typeof(object), parameter, Culture));
        }

        #region 布尔 / 可见性
        [TestCase(true, false)]
        [TestCase(false, true)]
        public void BoolReverse_FlipsBoolean(bool input, bool expected)
        {
            Assert.That(Convert(new BoolReverse(), input), Is.EqualTo(expected));
        }

        [Test]
        public void BoolReverse_NullBecomesTrue()
        {
            Assert.That(Convert(new BoolReverse(), null), Is.EqualTo(true), "空绑定值应反转为 true，而不是抛异常");
        }

        [TestCase(true, null, Visibility.Visible)]
        [TestCase(false, null, Visibility.Collapsed)]
        [TestCase(true, "reverse", Visibility.Collapsed)]
        [TestCase(false, "reverse", Visibility.Visible)]
        public void BoolToVisible_MapsAndInverts(bool input, object parameter, Visibility expected)
        {
            Assert.That(Convert(new BoolToVisible(), input, parameter), Is.EqualTo(expected));
        }

        [Test]
        public void BoolToVisible_NullIsCollapsed()
        {
            Assert.That(Convert(new BoolToVisible(), null), Is.EqualTo(Visibility.Collapsed));
        }

        [TestCase(Visibility.Visible, Visibility.Collapsed)]
        [TestCase(Visibility.Collapsed, Visibility.Visible)]
        [TestCase(Visibility.Hidden, Visibility.Visible)]
        public void VisibleReverse_FlipsVisibility(Visibility input, Visibility expected)
        {
            Assert.That(Convert(new VisibleReverse(), input), Is.EqualTo(expected));
        }

        [TestCase(null, null, Visibility.Visible)]
        [TestCase("", null, Visibility.Visible)]
        [TestCase("x", null, Visibility.Collapsed)]
        [TestCase(null, true, Visibility.Collapsed)]
        [TestCase("x", true, Visibility.Visible)]
        public void NullToVisible_ChecksEmptyValues(object input, object parameter, Visibility expected)
        {
            Assert.That(Convert(new NullToVisible(), input, parameter), Is.EqualTo(expected));
        }

        [TestCase(null, null, Visibility.Collapsed)]
        [TestCase("", null, Visibility.Collapsed)]
        [TestCase("x", null, Visibility.Visible)]
        [TestCase(null, true, Visibility.Visible)]
        public void NullToCollapsed_ChecksEmptyValues(object input, object parameter, Visibility expected)
        {
            Assert.That(Convert(new NullToCollapsed(), input, parameter), Is.EqualTo(expected));
        }

        [TestCase(null, false)]
        [TestCase("x", true)]
        [TestCase(1d, true)]
        [TestCase(0d, false)]      //0 视为“没有值”，用于隐藏值为 0 的提示
        public void IsNotNull_RejectsNullZeroAndUnset(object input, bool expected)
        {
            Assert.That(Convert(new IsNotNullConverter(), input), Is.EqualTo(expected));
        }

        [Test]
        public void IsNotNull_RejectsUnsetValue()
        {
            Assert.That(Convert(new IsNotNullConverter(), DependencyProperty.UnsetValue), Is.EqualTo(false));
        }

        [Test]
        public void IsNotNullAll_RequiresEveryValue()
        {
            var all = new IsNotNullAllConverter();
            Assert.That(UiThread.Invoke(() => all.Convert(new object[] { 1, "a" }, typeof(bool), null, Culture)), Is.EqualTo(true));
            Assert.That(UiThread.Invoke(() => all.Convert(new object[] { 1, null }, typeof(bool), null, Culture)), Is.EqualTo(false));
            Assert.That(UiThread.Invoke(() => all.Convert(new object[] { DependencyProperty.UnsetValue }, typeof(bool), null, Culture)), Is.EqualTo(false));
        }

        [Test]
        public void AnyNotNullToVisible_RequiresOneValue()
        {
            var converter = new AnyNotNullToVisible();
            Assert.That(UiThread.Invoke(() => converter.Convert(new object[] { null, "a" }, typeof(Visibility), null, Culture)), Is.EqualTo(Visibility.Visible));
            Assert.That(UiThread.Invoke(() => converter.Convert(new object[] { null, null }, typeof(Visibility), null, Culture)), Is.EqualTo(Visibility.Collapsed));
        }

        [Test]
        public void NullSelector_TakesFirstNonEmptyValue()
        {
            var selector = new NullSelector();
            Assert.That(UiThread.Invoke(() => selector.Convert(new object[] { null, "a", "b" }, typeof(object), null, Culture)), Is.EqualTo("a"));
            Assert.That(UiThread.Invoke(() => selector.Convert(new object[] { DependencyProperty.UnsetValue, 5 }, typeof(object), null, Culture)), Is.EqualTo(5));
            Assert.That(UiThread.Invoke(() => selector.Convert(new object[] { null, "" }, typeof(object), null, Culture)), Is.EqualTo(""),
                "全部为空时取最后一个，保持与原有约定一致");
            Assert.That(UiThread.Invoke(() => selector.Convert(new object[] { double.NaN, 3d }, typeof(object), null, Culture)), Is.EqualTo(3d),
                "NaN 应视为空值（Thickness 未设置时就是 NaN）");
        }
        #endregion

        #region 枚举 / 格式化
        [Test]
        public void EnumConverter_UsesDescription()
        {
            Assert.That(Convert(new EnumConverter(), TransitionType.ToLeft), Is.EqualTo("滑入左侧"));
        }

        [Test]
        public void EnumConverter_NullReturnsUnset()
        {
            Assert.That(Convert(new EnumConverter(), null), Is.EqualTo(DependencyProperty.UnsetValue),
                "源值为空时应返回 UnsetValue，不能抛异常刷绑定错误日志");
        }

        [Test]
        public void EnumConverter_ConvertBackParsesName()
        {
            var converter = new EnumConverter();
            var result = UiThread.Invoke(() => converter.ConvertBack("ToRight", typeof(TransitionType), null, Culture));
            Assert.That(result, Is.EqualTo(TransitionType.ToRight));
        }

        [Test]
        public void StringFormatConverter_FormatsWithParameter()
        {
            Assert.That(Convert(new StringFormatConverter(), 12, "值={0}"), Is.EqualTo("值=12"));
        }

        [Test]
        public void StringFormatConverter_WithoutParameterPassesThrough()
        {
            Assert.That(Convert(new StringFormatConverter(), 12), Is.EqualTo(12),
                "未配置格式串时应原样返回，string.Format(null) 会抛异常");
        }

        [Test]
        public void DateConverter_HandlesEmptyAndFormats()
        {
            var converter = new DateConverter();
            var time = new DateTime(2024, 1, 2, 3, 4, 5);
            Assert.That(Convert(converter, time), Is.EqualTo(time.ToString("G")));
            Assert.That(Convert(converter, time, "yyyy-MM-dd"), Is.EqualTo("2024-01-02"));
            Assert.That(Convert(converter, DateTime.MinValue), Is.Null, "未设置的日期不应显示 0001-01-01");
            Assert.That(Convert(converter, "not a date"), Is.Null);
        }

        [TestCase(TimePickerType.Hour, "03")]
        [TestCase(TimePickerType.HourMinute, "03:04")]
        [TestCase(TimePickerType.Time, "03:04:05")]
        public void TimeConverter_FormatsByPickerType(TimePickerType type, string expected)
        {
            Assert.That(Convert(new TimeConverter(), new DateTime(2024, 1, 2, 3, 4, 5), type), Is.EqualTo(expected));
        }

        [Test]
        public void TimeConverter_UnknownParameterReturnsNull()
        {
            Assert.That(Convert(new TimeConverter(), new DateTime(2024, 1, 2, 3, 4, 5), "x"), Is.Null);
        }

        [Test]
        public void ValueConverter_PassesValueThrough()
        {
            var converter = new ValueConverter();
            Assert.That(Convert(converter, "x"), Is.EqualTo("x"));
            Assert.That(UiThread.Invoke(() => converter.ConvertBack("x", typeof(object), null, Culture)), Is.EqualTo(DependencyProperty.UnsetValue));
        }
        #endregion

        #region 数值
        [Test]
        public void MoreValueMultiConverter_MultipliesPositiveValues()
        {
            var converter = new MoreValueMultiConverter();
            Assert.That(UiThread.Invoke(() => converter.Convert(new object[] { 2, 3 }, typeof(int), null, Culture)), Is.EqualTo(6));
            Assert.That(UiThread.Invoke(() => converter.Convert(new object[] { 2, 0, 3 }, typeof(int), null, Culture)), Is.EqualTo(6),
                "非正值应跳过，避免结果被 0 吞掉");
            Assert.That(UiThread.Invoke(() => converter.Convert(new object[] { 2.5, 2 }, typeof(double), null, Culture)), Is.EqualTo(5d));
        }

        [Test]
        public void ValueMultiConverter_DefaultsToPointEightFive()
        {
            var converter = new ValueMultiConverter();
            Assert.That(Convert(converter, 100d), Is.EqualTo(85d).Within(0.001));
            Assert.That(Convert(converter, 100d, 0.5), Is.EqualTo(50d).Within(0.001));
            Assert.That(UiThread.Invoke(() => converter.ConvertBack(85d, typeof(double), null, Culture)), Is.EqualTo(100d).Within(0.001));
        }
        #endregion

        #region 尺寸 / 圆角 / 颜色 / 图形
        [Test]
        public void ThicknessConverters_ClearOneEdge()
        {
            var thickness = new Thickness(1, 2, 3, 4);
            Assert.That(Convert(new NoBottomThicknessConverter(), thickness), Is.EqualTo(new Thickness(1, 2, 3, 0)));
            Assert.That(Convert(new NoLeftThicknessConverter(), thickness), Is.EqualTo(new Thickness(0, 2, 3, 4)));
        }

        [Test]
        public void ThicknessConverters_PassNonThicknessThrough()
        {
            Assert.That(Convert(new NoBottomThicknessConverter(), "x"), Is.EqualTo("x"));
        }

        [Test]
        public void RadiusConverter_ReducesEveryCornerWithoutGoingNegative()
        {
            var result = (CornerRadius)Convert(new LessRadiusConverter(), new CornerRadius(2, 0, 1, 3));
            Assert.That(result.TopLeft, Is.EqualTo(1));
            Assert.That(result.TopRight, Is.EqualTo(0), "圆角不能被减成负数");
            Assert.That(result.BottomRight, Is.EqualTo(0));
            Assert.That(result.BottomLeft, Is.EqualTo(2));
        }

        [Test]
        public void ColorAlphaConverter_ClampsAndDefaults()
        {
            var color = Color.FromArgb(10, 20, 30, 40);
            var result = (Color)Convert(new ColorAlphaConverter(), color, 100);
            Assert.That(result, Is.EqualTo(Color.FromArgb(100, 20, 30, 40)));

            var fallback = (Color)Convert(new ColorAlphaConverter(), color);
            Assert.That(fallback.A, Is.EqualTo((byte)PConfig.Alpha), "未给参数时应回落到主题透明度");
        }

        [Test]
        public void ColorLightConverter_DefaultsToThirty()
        {
            var color = Color.FromRgb(100, 100, 100);
            var auto = (Color)Convert(new ColorLightConverter(), color);
            var explicitLight = (Color)Convert(new ColorLightConverter(), color, 60);
            Assert.That(auto, Is.Not.EqualTo(color));
            Assert.That(explicitLight, Is.Not.EqualTo(auto));
        }

        [Test]
        public void ColorToBrush_MapsColorAndEmptyValues()
        {
            //画刷在 UI 线程创建/读取，跨线程访问 Freezable 会抛 InvalidOperationException
            var result = UiThread.Invoke(() =>
            {
                var converter = new ColorToBrushConverter();
                var orange = (SolidColorBrush)converter.Convert(Colors.Orange, typeof(Brush), null, Culture);
                var unknown = (SolidColorBrush)converter.Convert("x", typeof(Brush), null, Culture);
                return new
                {
                    Orange = orange.Color,
                    Unknown = unknown.Color,
                    Empty = converter.Convert(null, typeof(Brush), null, Culture)
                };
            });
            Assert.That(result.Orange, Is.EqualTo(Colors.Orange));
            Assert.That(result.Unknown, Is.EqualTo(Colors.Transparent));
            Assert.That(result.Empty, Is.Null);
        }

        [Test]
        public void BrushToColor_MapsBrushAndEmptyValues()
        {
            var result = UiThread.Invoke(() =>
            {
                var converter = new BrushToColorConverter();
                return new[]
                {
                    (Color)converter.Convert(Colors.Orange.ToBrush(), typeof(Color), null, Culture),
                    (Color)converter.Convert(null, typeof(Color), null, Culture)
                };
            });
            Assert.That(result[0], Is.EqualTo(Colors.Orange));
            Assert.That(result[1], Is.EqualTo(Colors.Transparent));
        }

        [Test]
        public void RingConverter_ReturnsEmptyOnIncompleteBinding()
        {
            var isEmpty = UiThread.Invoke(() =>
            {
                var converter = new RingConverter();
                var geometry = converter.Convert(new object[] { 100, 100, true }, typeof(Geometry), null, Culture);
                return ReferenceEquals(geometry, Geometry.Empty);
            });
            Assert.That(isEmpty, Is.True, "绑定未就绪时不能抛越界，应返回空图形");
        }

        [Test]
        public void RingConverter_ZeroSpanDoesNotThrow()
        {
            var isEmpty = UiThread.Invoke(() =>
            {
                var converter = new RingConverter();
                //Minimum == Maximum（单值进度）：不能除零
                var geometry = converter.Convert(new object[] { 100, 100, true, 10d, 5d, 5d, 5d }, typeof(Geometry), null, Culture);
                return ReferenceEquals(geometry, Geometry.Empty);
            });
            Assert.That(isEmpty, Is.True, "无效量程应返回空图形而不是抛异常");
        }

        [Test]
        public void TreeIndentConverter_NullValueIsZeroIndent()
        {
            var result = Convert(new TreeIndentConverter(), null);
            Assert.That(result, Is.EqualTo(new Thickness(0)), "容器生成初期的空值不能抛 NRE");
            Assert.That(Convert(new TreeIndentConverter(), DependencyProperty.UnsetValue), Is.EqualTo(new Thickness(0)));
        }
        #endregion
    }
}
