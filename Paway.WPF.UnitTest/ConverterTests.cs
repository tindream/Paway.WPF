using Xunit;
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
    public class ConverterTests
    {
        private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;
        private static object Convert(IValueConverter converter, object value, object parameter = null)
        {
            return UiThread.Invoke(() => converter.Convert(value, typeof(object), parameter, Culture));
        }

        #region 布尔 / 可见性
        [Theory]
        [InlineData(true, false)]
        [InlineData(false, true)]
        public void BoolReverse_FlipsBoolean(bool input, bool expected)
        {
            Assert.Equal(expected, Convert(new BoolReverse(), input));
        }

        [Fact]
        public void BoolReverse_NullBecomesTrue()
        {
            Assert.Equal(true, Convert(new BoolReverse(), null));  // 空绑定值应反转为 true，而不是抛异常
        }

        [Theory]
        [InlineData(true, null, Visibility.Visible)]
        [InlineData(false, null, Visibility.Collapsed)]
        [InlineData(true, "reverse", Visibility.Collapsed)]
        [InlineData(false, "reverse", Visibility.Visible)]
        public void BoolToVisible_MapsAndInverts(bool input, object parameter, Visibility expected)
        {
            Assert.Equal(expected, Convert(new BoolToVisible(), input, parameter));
        }

        [Fact]
        public void BoolToVisible_NullIsCollapsed()
        {
            Assert.Equal(Visibility.Collapsed, Convert(new BoolToVisible(), null));
        }

        [Theory]
        [InlineData(Visibility.Visible, Visibility.Collapsed)]
        [InlineData(Visibility.Collapsed, Visibility.Visible)]
        [InlineData(Visibility.Hidden, Visibility.Visible)]
        public void VisibleReverse_FlipsVisibility(Visibility input, Visibility expected)
        {
            Assert.Equal(expected, Convert(new VisibleReverse(), input));
        }

        [Theory]
        [InlineData(null, null, Visibility.Visible)]
        [InlineData("", null, Visibility.Visible)]
        [InlineData("x", null, Visibility.Collapsed)]
        [InlineData(null, true, Visibility.Collapsed)]
        [InlineData("x", true, Visibility.Visible)]
        public void NullToVisible_ChecksEmptyValues(object input, object parameter, Visibility expected)
        {
            Assert.Equal(expected, Convert(new NullToVisible(), input, parameter));
        }

        [Theory]
        [InlineData(null, null, Visibility.Collapsed)]
        [InlineData("", null, Visibility.Collapsed)]
        [InlineData("x", null, Visibility.Visible)]
        [InlineData(null, true, Visibility.Visible)]
        public void NullToCollapsed_ChecksEmptyValues(object input, object parameter, Visibility expected)
        {
            Assert.Equal(expected, Convert(new NullToCollapsed(), input, parameter));
        }

        [Theory]
        [InlineData(null, false)]
        [InlineData("x", true)]
        [InlineData(1d, true)]
        [InlineData(0d, false)]      //0 视为“没有值”，用于隐藏值为 0 的提示
        public void IsNotNull_RejectsNullZeroAndUnset(object input, bool expected)
        {
            Assert.Equal(expected, Convert(new IsNotNullConverter(), input));
        }

        [Fact]
        public void IsNotNull_RejectsUnsetValue()
        {
            Assert.Equal(false, Convert(new IsNotNullConverter(), DependencyProperty.UnsetValue));
        }

        [Fact]
        public void IsNotNullAll_RequiresEveryValue()
        {
            var all = new IsNotNullAllConverter();
            Assert.Equal(true, UiThread.Invoke(() => all.Convert(new object[] { 1, "a" }, typeof(bool), null, Culture)));
            Assert.Equal(false, UiThread.Invoke(() => all.Convert(new object[] { 1, null }, typeof(bool), null, Culture)));
            Assert.Equal(false, UiThread.Invoke(() => all.Convert(new object[] { DependencyProperty.UnsetValue }, typeof(bool), null, Culture)));
        }

        [Fact]
        public void AnyNotNullToVisible_RequiresOneValue()
        {
            var converter = new AnyNotNullToVisible();
            Assert.Equal(Visibility.Visible, UiThread.Invoke(() => converter.Convert(new object[] { null, "a" }, typeof(Visibility), null, Culture)));
            Assert.Equal(Visibility.Collapsed, UiThread.Invoke(() => converter.Convert(new object[] { null, null }, typeof(Visibility), null, Culture)));
        }

        [Fact]
        public void NullSelector_TakesFirstNonEmptyValue()
        {
            var selector = new NullSelector();
            Assert.Equal("a", UiThread.Invoke(() => selector.Convert(new object[] { null, "a", "b" }, typeof(object), null, Culture)));
            Assert.Equal(5, UiThread.Invoke(() => selector.Convert(new object[] { DependencyProperty.UnsetValue, 5 }, typeof(object), null, Culture)));
            Assert.Equal("", UiThread.Invoke(() => selector.Convert(new object[] { null, "" }, typeof(object), null, Culture)));  // 全部为空时取最后一个，保持与原有约定一致
            Assert.Equal(3d, UiThread.Invoke(() => selector.Convert(new object[] { double.NaN, 3d }, typeof(object), null, Culture)));  // NaN 应视为空值（Thickness 未设置时就是 NaN）
        }
        #endregion

        #region 枚举 / 格式化
        [Fact]
        public void EnumConverter_UsesDescription()
        {
            Assert.Equal("滑入左侧", Convert(new EnumConverter(), TransitionType.ToLeft));
        }

        [Fact]
        public void EnumConverter_NullReturnsUnset()
        {
            Assert.Equal(DependencyProperty.UnsetValue, Convert(new EnumConverter(), null));  // 源值为空时应返回 UnsetValue，不能抛异常刷绑定错误日志
        }

        [Fact]
        public void EnumConverter_ConvertBackParsesName()
        {
            var converter = new EnumConverter();
            var result = UiThread.Invoke(() => converter.ConvertBack("ToRight", typeof(TransitionType), null, Culture));
            Assert.Equal(TransitionType.ToRight, result);
        }

        [Fact]
        public void StringFormatConverter_FormatsWithParameter()
        {
            Assert.Equal("值=12", Convert(new StringFormatConverter(), 12, "值={0}"));
        }

        [Fact]
        public void StringFormatConverter_WithoutParameterPassesThrough()
        {
            Assert.Equal(12, Convert(new StringFormatConverter(), 12));  // 未配置格式串时应原样返回，string.Format(null) 会抛异常
        }

        [Fact]
        public void DateConverter_HandlesEmptyAndFormats()
        {
            var converter = new DateConverter();
            var time = new DateTime(2024, 1, 2, 3, 4, 5);
            Assert.Equal(time.ToString("G"), Convert(converter, time));
            Assert.Equal("2024-01-02", Convert(converter, time, "yyyy-MM-dd"));
            Assert.Null(Convert(converter, DateTime.MinValue));  // 未设置的日期不应显示 0001-01-01
            Assert.Null(Convert(converter, "not a date"));
        }

        [Theory]
        [InlineData(TimePickerType.Hour, "03")]
        [InlineData(TimePickerType.HourMinute, "03:04")]
        [InlineData(TimePickerType.Time, "03:04:05")]
        public void TimeConverter_FormatsByPickerType(TimePickerType type, string expected)
        {
            Assert.Equal(expected, Convert(new TimeConverter(), new DateTime(2024, 1, 2, 3, 4, 5), type));
        }

        [Fact]
        public void TimeConverter_UnknownParameterReturnsNull()
        {
            Assert.Null(Convert(new TimeConverter(), new DateTime(2024, 1, 2, 3, 4, 5), "x"));
        }

        [Fact]
        public void ValueConverter_PassesValueThrough()
        {
            var converter = new ValueConverter();
            Assert.Equal("x", Convert(converter, "x"));
            Assert.Equal(DependencyProperty.UnsetValue, UiThread.Invoke(() => converter.ConvertBack("x", typeof(object), null, Culture)));
        }
        #endregion

        #region 数值
        [Fact]
        public void MoreValueMultiConverter_MultipliesPositiveValues()
        {
            var converter = new MoreValueMultiConverter();
            Assert.Equal(6, UiThread.Invoke(() => converter.Convert(new object[] { 2, 3 }, typeof(int), null, Culture)));
            Assert.Equal(6, UiThread.Invoke(() => converter.Convert(new object[] { 2, 0, 3 }, typeof(int), null, Culture)));  // 非正值应跳过，避免结果被 0 吞掉
            Assert.Equal(5d, UiThread.Invoke(() => converter.Convert(new object[] { 2.5, 2 }, typeof(double), null, Culture)));
        }

        [Fact]
        public void ValueMultiConverter_DefaultsToPointEightFive()
        {
            var converter = new ValueMultiConverter();
            Assert.Equal(85d, (double)Convert(converter, 100d), 0.001);
            Assert.Equal(50d, (double)Convert(converter, 100d, 0.5), 0.001);
            Assert.Equal(100d, (double)UiThread.Invoke(() => converter.ConvertBack(85d, typeof(double), null, Culture)), 0.001);
        }
        #endregion

        #region 尺寸 / 圆角 / 颜色 / 图形
        [Fact]
        public void ThicknessConverters_ClearOneEdge()
        {
            var thickness = new Thickness(1, 2, 3, 4);
            Assert.Equal(new Thickness(1, 2, 3, 0), Convert(new NoBottomThicknessConverter(), thickness));
            Assert.Equal(new Thickness(0, 2, 3, 4), Convert(new NoLeftThicknessConverter(), thickness));
        }

        [Fact]
        public void ThicknessConverters_PassNonThicknessThrough()
        {
            Assert.Equal("x", Convert(new NoBottomThicknessConverter(), "x"));
        }

        [Fact]
        public void RadiusConverter_ReducesEveryCornerWithoutGoingNegative()
        {
            var result = (CornerRadius)Convert(new LessRadiusConverter(), new CornerRadius(2, 0, 1, 3));
            Assert.Equal(1, result.TopLeft);
            Assert.Equal(0, result.TopRight);  // 圆角不能被减成负数
            Assert.Equal(0, result.BottomRight);
            Assert.Equal(2, result.BottomLeft);
        }

        [Fact]
        public void ColorAlphaConverter_ClampsAndDefaults()
        {
            var color = Color.FromArgb(10, 20, 30, 40);
            var result = (Color)Convert(new ColorAlphaConverter(), color, 100);
            Assert.Equal(Color.FromArgb(100, 20, 30, 40), result);

            var fallback = (Color)Convert(new ColorAlphaConverter(), color);
            Assert.Equal((byte)PConfig.Alpha, fallback.A);  // 未给参数时应回落到主题透明度
        }

        [Fact]
        public void ColorLightConverter_DefaultsToThirty()
        {
            var color = Color.FromRgb(100, 100, 100);
            var auto = (Color)Convert(new ColorLightConverter(), color);
            var explicitLight = (Color)Convert(new ColorLightConverter(), color, 60);
            Assert.NotEqual(color, auto);
            Assert.NotEqual(auto, explicitLight);
        }

        [Fact]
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
            Assert.Equal(Colors.Orange, result.Orange);
            Assert.Equal(Colors.Transparent, result.Unknown);
            Assert.Null(result.Empty);
        }

        [Fact]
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
            Assert.Equal(Colors.Orange, result[0]);
            Assert.Equal(Colors.Transparent, result[1]);
        }

        [Fact]
        public void RingConverter_ReturnsEmptyOnIncompleteBinding()
        {
            var isEmpty = UiThread.Invoke(() =>
            {
                var converter = new RingConverter();
                var geometry = converter.Convert(new object[] { 100, 100, true }, typeof(Geometry), null, Culture);
                return ReferenceEquals(geometry, Geometry.Empty);
            });
            Assert.True(isEmpty, "绑定未就绪时不能抛越界，应返回空图形");
        }

        [Fact]
        public void RingConverter_ZeroSpanDoesNotThrow()
        {
            var isEmpty = UiThread.Invoke(() =>
            {
                var converter = new RingConverter();
                //Minimum == Maximum（单值进度）：不能除零
                var geometry = converter.Convert(new object[] { 100, 100, true, 10d, 5d, 5d, 5d }, typeof(Geometry), null, Culture);
                return ReferenceEquals(geometry, Geometry.Empty);
            });
            Assert.True(isEmpty, "无效量程应返回空图形而不是抛异常");
        }

        [Fact]
        public void TreeIndentConverter_NullValueIsZeroIndent()
        {
            var result = Convert(new TreeIndentConverter(), null);
            Assert.Equal(new Thickness(0), result);  // 容器生成初期的空值不能抛 NRE
            Assert.Equal(new Thickness(0), Convert(new TreeIndentConverter(), DependencyProperty.UnsetValue));
        }
        #endregion
    }
}
