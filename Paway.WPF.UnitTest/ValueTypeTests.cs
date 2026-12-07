using NUnit.Framework;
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
    [TestFixture]
    public class ValueTypeTests
    {
        #region DoubleEXT
        [Test]
        public void DoubleEXT_SingleValueFillsAllStates()
        {
            var value = UiThread.Invoke(() => new DoubleEXT(5));
            Assert.That(value.Normal, Is.EqualTo(5d));
            Assert.That(value.Mouse, Is.EqualTo(5d));
            Assert.That(value.Pressed, Is.EqualTo(5d));
            Assert.That(value.ToString(), Is.EqualTo("5"), "三态相同时只显示一个值");
        }

        [Test]
        public void DoubleEXT_ThreeValuesAreKept()
        {
            var value = UiThread.Invoke(() => new DoubleEXT(1, 2, 3));
            Assert.That(value.ToString(), Is.EqualTo("1;2;3"));
        }

        [Test]
        public void DoubleEXT_SingleArgumentLeavesOthersEqual()
        {
            //new DoubleEXT(1, null, null) 的三个参数都“未设置”，应退化为全部等于 Normal
            var value = UiThread.Invoke(() => new DoubleEXT(1, null, null));
            Assert.That(value.Mouse, Is.EqualTo(1d));
            Assert.That(value.Pressed, Is.EqualTo(1d));
        }

        [Test]
        public void DoubleEXT_CopiesFromExistingValue()
        {
            var source = UiThread.Invoke(() => new DoubleEXT(1, 2, 3));
            var copy = UiThread.Invoke(() => new DoubleEXT(null, null, null, source));
            Assert.That(copy.Normal, Is.EqualTo(1d));
            Assert.That(copy.Mouse, Is.EqualTo(2d));
            Assert.That(copy.Pressed, Is.EqualTo(3d));
        }

        [Test]
        public void DoubleEXT_EqualityIsSymmetricAndHashConsistent()
        {
            var a = UiThread.Invoke(() => new DoubleEXT(1, 2, 3));
            var b = UiThread.Invoke(() => new DoubleEXT(1, 2, 3));
            var c = UiThread.Invoke(() => new DoubleEXT(1, 2, 4));

            Assert.That(a.Equals(b), Is.True);
            Assert.That(b.Equals(a), Is.True);
            Assert.That(a.Equals(c), Is.False);
            Assert.That(a.Equals((DoubleEXT)null), Is.False, "强类型 Equals(null) 不能抛 NRE");
            Assert.That(a.Equals((object)null), Is.False);
            Assert.That(a.GetHashCode(), Is.EqualTo(b.GetHashCode()));
        }
        #endregion

        #region RadiusEXT / ThicknessEXT
        [Test]
        public void RadiusEXT_DefaultsToThree()
        {
            var value = UiThread.Invoke(() => new RadiusEXT());
            Assert.That(value.Normal, Is.EqualTo(new CornerRadius(3)));
            Assert.That(value.Mouse, Is.EqualTo(new CornerRadius(3)));
            Assert.That(value.Pressed, Is.EqualTo(new CornerRadius(3)));
            Assert.That(value.ToString(), Is.EqualTo(new CornerRadius(3).ToString()));
        }

        [Test]
        public void RadiusEXT_FillsMouseAndPressedFromNormal()
        {
            var value = UiThread.Invoke(() => new RadiusEXT(new CornerRadius(1), null, null));
            Assert.That(value.Mouse, Is.EqualTo(new CornerRadius(1)));
            Assert.That(value.Pressed, Is.EqualTo(new CornerRadius(1)));
        }

        [Test]
        public void RadiusEXT_Equality()
        {
            var a = UiThread.Invoke(() => new RadiusEXT(new CornerRadius(1), new CornerRadius(2)));
            var b = UiThread.Invoke(() => new RadiusEXT(new CornerRadius(1), new CornerRadius(2)));
            var c = UiThread.Invoke(() => new RadiusEXT(new CornerRadius(1), new CornerRadius(3)));
            Assert.That(a.Equals(b), Is.True);
            Assert.That(a.Equals(c), Is.False);
            Assert.That(a.Equals(null), Is.False);
            Assert.That(a.GetHashCode(), Is.EqualTo(b.GetHashCode()));
        }

        [Test]
        public void ThicknessEXT_DefaultsToOne()
        {
            var value = UiThread.Invoke(() => new ThicknessEXT());
            Assert.That(value.Normal, Is.EqualTo(new Thickness(1)));
            Assert.That(value.ToString(), Is.EqualTo(new Thickness(1).ToString()));
        }

        [Test]
        public void ThicknessEXT_Equality()
        {
            var a = UiThread.Invoke(() => new ThicknessEXT(new Thickness(1), new Thickness(2)));
            var b = UiThread.Invoke(() => new ThicknessEXT(new Thickness(1), new Thickness(2)));
            var c = UiThread.Invoke(() => new ThicknessEXT(new Thickness(1), new Thickness(3)));
            Assert.That(a.Equals(b), Is.True);
            Assert.That(a.Equals(c), Is.False);
            Assert.That(a.GetHashCode(), Is.EqualTo(b.GetHashCode()));
        }
        #endregion

        #region 字体
        [Test]
        public void ThemeFontSize_ValueAndEquality()
        {
            var a = UiThread.Invoke(() => new ThemeFontSize(12));
            var b = UiThread.Invoke(() => new ThemeFontSize(12));
            var c = UiThread.Invoke(() => new ThemeFontSize(13));
            Assert.That(a.Value, Is.EqualTo(12d));
            Assert.That(a.ToString(), Is.EqualTo("12"));
            Assert.That(a.Equals(b), Is.True);
            Assert.That(a.Equals(c), Is.False);
            Assert.That(a.Equals(null), Is.False);
            Assert.That(a.GetHashCode(), Is.EqualTo(b.GetHashCode()));
        }

        [Test]
        public void ThemeFontFamily_ValueAndEquality()
        {
            var a = UiThread.Invoke(() => new ThemeFontFamily("微软雅黑"));
            var b = UiThread.Invoke(() => new ThemeFontFamily("微软雅黑"));
            var c = UiThread.Invoke(() => new ThemeFontFamily("宋体"));
            Assert.That(a.Value, Is.EqualTo("微软雅黑"));
            Assert.That(a.ToString(), Is.EqualTo("微软雅黑"));
            Assert.That(a.Equals(b), Is.True);
            Assert.That(a.Equals(c), Is.False);
            Assert.That(a.Equals(null), Is.False);
            Assert.That(a.GetHashCode(), Is.EqualTo(b.GetHashCode()));
        }

        [Test]
        public void ThemeFontFamily_EmptyValuesCompareWithoutThrowing()
        {
            //默认构造的 Value 为 null，依赖属性比较时会走到 Equals(null, null)
            var a = UiThread.Invoke(() => new ThemeFontFamily());
            var b = UiThread.Invoke(() => new ThemeFontFamily());
            Assert.That(a.Equals(b), Is.True, "两个空字体应相等，且不能抛 NRE");
            Assert.That(a.Equals(new ThemeFontFamily("x")), Is.False);
        }
        #endregion

        #region ImageSourceEXT
        [Test]
        public void ImageSourceEXT_FillsMissingStatesFromNormal()
        {
            var normal = UiThread.Invoke(() => (ImageSource)new DrawingImage());
            var value = UiThread.Invoke(() => new ImageSourceEXT(normal));
            Assert.That(value.Normal, Is.SameAs(normal));
            Assert.That(value.Mouse, Is.SameAs(normal), "未指定悬停图时应复用常态图");
            Assert.That(value.Pressed, Is.SameAs(normal), "未指定按下图时应复用悬停图");
        }

        [Test]
        public void ImageSourceEXT_KeepsDistinctStates()
        {
            var normal = UiThread.Invoke(() => (ImageSource)new DrawingImage());
            var mouse = UiThread.Invoke(() => (ImageSource)new DrawingImage());
            var pressed = UiThread.Invoke(() => (ImageSource)new DrawingImage());
            var value = UiThread.Invoke(() => new ImageSourceEXT(normal, mouse, pressed));
            Assert.That(value.Normal, Is.SameAs(normal));
            Assert.That(value.Mouse, Is.SameAs(mouse));
            Assert.That(value.Pressed, Is.SameAs(pressed));
        }

        [Test]
        public void ImageSourceEXT_EmptyValuesCompareSafely()
        {
            var a = UiThread.Invoke(() => new ImageSourceEXT());
            var b = UiThread.Invoke(() => new ImageSourceEXT());
            Assert.That(a.Normal, Is.Null);
            Assert.That(a.Equals(b), Is.True);
            Assert.That(a.GetHashCode(), Is.EqualTo(b.GetHashCode()));
            Assert.That(a.Equals((ImageSourceEXT)null), Is.False);
        }

        [Test]
        public void ImageSourceEXT_EqualityComparesEveryState()
        {
            var a = UiThread.Invoke(() => new ImageSourceEXT());
            var b = UiThread.Invoke(() => new ImageSourceEXT { Normal = new DrawingImage() });
            Assert.That(a.Equals(b), Is.False, "任一状态不同即不相等");
        }
        #endregion
    }
}
