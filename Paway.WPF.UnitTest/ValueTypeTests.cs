using Xunit;
using Paway.WPF.UnitTest.Infrastructure;
using System.Windows;
using System.Windows.Media;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// 三态值类型断言
    /// <para>默认/悬停/按下三套值会直接参与依赖属性比较，Equals 写错会导致界面不刷新或无限刷新，
    /// 这类问题在界面上几乎无法定位</para>
    /// </summary>
    public class ValueTypeTests
    {
        #region DoubleEXT
        [Fact]
        public void DoubleEXT_SingleValueFillsAllStates()
        {
            var value = UiThread.Invoke(() => new DoubleEXT(5));
            Assert.Equal(5d, value.Normal);
            Assert.Equal(5d, value.Mouse);
            Assert.Equal(5d, value.Pressed);
            Assert.Equal("5", value.ToString());  // 三态相同时只显示一个值
        }

        [Fact]
        public void DoubleEXT_ThreeValuesAreKept()
        {
            var value = UiThread.Invoke(() => new DoubleEXT(1, 2, 3));
            Assert.Equal("1;2;3", value.ToString());
        }

        [Fact]
        public void DoubleEXT_SingleArgumentLeavesOthersEqual()
        {
            //new DoubleEXT(1, null, null) 的三个参数都“未设置”，应退化为全部等于 Normal
            var value = UiThread.Invoke(() => new DoubleEXT(1, null, null));
            Assert.Equal(1d, value.Mouse);
            Assert.Equal(1d, value.Pressed);
        }

        [Fact]
        public void DoubleEXT_CopiesFromExistingValue()
        {
            var source = UiThread.Invoke(() => new DoubleEXT(1, 2, 3));
            var copy = UiThread.Invoke(() => new DoubleEXT(null, null, null, source));
            Assert.Equal(1d, copy.Normal);
            Assert.Equal(2d, copy.Mouse);
            Assert.Equal(3d, copy.Pressed);
        }

        [Fact]
        public void DoubleEXT_EqualityIsSymmetricAndHashConsistent()
        {
            var a = UiThread.Invoke(() => new DoubleEXT(1, 2, 3));
            var b = UiThread.Invoke(() => new DoubleEXT(1, 2, 3));
            var c = UiThread.Invoke(() => new DoubleEXT(1, 2, 4));

            Assert.True(a.Equals(b));
            Assert.True(b.Equals(a));
            Assert.False(a.Equals(c));
            Assert.False(a.Equals((DoubleEXT)null), "强类型 Equals(null) 不能抛 NRE");
            Assert.False(a.Equals((object)null));
            Assert.Equal(b.GetHashCode(), a.GetHashCode());
        }
        #endregion

        #region RadiusEXT / ThicknessEXT
        [Fact]
        public void RadiusEXT_DefaultsToThree()
        {
            var value = UiThread.Invoke(() => new RadiusEXT());
            Assert.Equal(new CornerRadius(3), value.Normal);
            Assert.Equal(new CornerRadius(3), value.Mouse);
            Assert.Equal(new CornerRadius(3), value.Pressed);
            Assert.Equal(new CornerRadius(3).ToString(), value.ToString());
        }

        [Fact]
        public void RadiusEXT_FillsMouseAndPressedFromNormal()
        {
            var value = UiThread.Invoke(() => new RadiusEXT(new CornerRadius(1), null, null));
            Assert.Equal(new CornerRadius(1), value.Mouse);
            Assert.Equal(new CornerRadius(1), value.Pressed);
        }

        [Fact]
        public void RadiusEXT_Equality()
        {
            var a = UiThread.Invoke(() => new RadiusEXT(new CornerRadius(1), new CornerRadius(2)));
            var b = UiThread.Invoke(() => new RadiusEXT(new CornerRadius(1), new CornerRadius(2)));
            var c = UiThread.Invoke(() => new RadiusEXT(new CornerRadius(1), new CornerRadius(3)));
            Assert.True(a.Equals(b));
            Assert.False(a.Equals(c));
            Assert.False(a.Equals(null));
            Assert.Equal(b.GetHashCode(), a.GetHashCode());
        }

        [Fact]
        public void ThicknessEXT_DefaultsToOne()
        {
            var value = UiThread.Invoke(() => new ThicknessEXT());
            Assert.Equal(new Thickness(1), value.Normal);
            Assert.Equal(new Thickness(1).ToString(), value.ToString());
        }

        [Fact]
        public void ThicknessEXT_Equality()
        {
            var a = UiThread.Invoke(() => new ThicknessEXT(new Thickness(1), new Thickness(2)));
            var b = UiThread.Invoke(() => new ThicknessEXT(new Thickness(1), new Thickness(2)));
            var c = UiThread.Invoke(() => new ThicknessEXT(new Thickness(1), new Thickness(3)));
            Assert.True(a.Equals(b));
            Assert.False(a.Equals(c));
            Assert.Equal(b.GetHashCode(), a.GetHashCode());
        }
        #endregion

        #region 字体
        [Fact]
        public void ThemeFontSize_ValueAndEquality()
        {
            var a = UiThread.Invoke(() => new ThemeFontSize(12));
            var b = UiThread.Invoke(() => new ThemeFontSize(12));
            var c = UiThread.Invoke(() => new ThemeFontSize(13));
            Assert.Equal(12d, a.Value);
            Assert.Equal("12", a.ToString());
            Assert.True(a.Equals(b));
            Assert.False(a.Equals(c));
            Assert.False(a.Equals(null));
            Assert.Equal(b.GetHashCode(), a.GetHashCode());
        }

        [Fact]
        public void ThemeFontFamily_ValueAndEquality()
        {
            var a = UiThread.Invoke(() => new ThemeFontFamily("微软雅黑"));
            var b = UiThread.Invoke(() => new ThemeFontFamily("微软雅黑"));
            var c = UiThread.Invoke(() => new ThemeFontFamily("宋体"));
            Assert.Equal("微软雅黑", a.Value);
            Assert.Equal("微软雅黑", a.ToString());
            Assert.True(a.Equals(b));
            Assert.False(a.Equals(c));
            Assert.False(a.Equals(null));
            Assert.Equal(b.GetHashCode(), a.GetHashCode());
        }

        [Fact]
        public void ThemeFontFamily_EmptyValuesCompareWithoutThrowing()
        {
            //默认构造的 Value 为 null，依赖属性比较时会走到 Equals(null, null)
            var a = UiThread.Invoke(() => new ThemeFontFamily());
            var b = UiThread.Invoke(() => new ThemeFontFamily());
            Assert.True(a.Equals(b), "两个空字体应相等，且不能抛 NRE");
            Assert.False(a.Equals(new ThemeFontFamily("x")));
        }
        #endregion

        #region ImageSourceEXT
        [Fact]
        public void ImageSourceEXT_FillsMissingStatesFromNormal()
        {
            var normal = UiThread.Invoke(() => (ImageSource)new DrawingImage());
            var value = UiThread.Invoke(() => new ImageSourceEXT(normal));
            Assert.Same(normal, value.Normal);
            Assert.Same(normal, value.Mouse);  // 未指定悬停图时应复用常态图
            Assert.Same(normal, value.Pressed);  // 未指定按下图时应复用悬停图
        }

        [Fact]
        public void ImageSourceEXT_KeepsDistinctStates()
        {
            var normal = UiThread.Invoke(() => (ImageSource)new DrawingImage());
            var mouse = UiThread.Invoke(() => (ImageSource)new DrawingImage());
            var pressed = UiThread.Invoke(() => (ImageSource)new DrawingImage());
            var value = UiThread.Invoke(() => new ImageSourceEXT(normal, mouse, pressed));
            Assert.Same(normal, value.Normal);
            Assert.Same(mouse, value.Mouse);
            Assert.Same(pressed, value.Pressed);
        }

        [Fact]
        public void ImageSourceEXT_EmptyValuesCompareSafely()
        {
            var a = UiThread.Invoke(() => new ImageSourceEXT());
            var b = UiThread.Invoke(() => new ImageSourceEXT());
            Assert.Null(a.Normal);
            Assert.True(a.Equals(b));
            Assert.Equal(b.GetHashCode(), a.GetHashCode());
            Assert.False(a.Equals((ImageSourceEXT)null));
        }

        [Fact]
        public void ImageSourceEXT_EqualityComparesEveryState()
        {
            var a = UiThread.Invoke(() => new ImageSourceEXT());
            var b = UiThread.Invoke(() => new ImageSourceEXT { Normal = new DrawingImage() });
            Assert.False(a.Equals(b), "任一状态不同即不相等");
        }
        #endregion
    }
}
