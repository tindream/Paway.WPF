using NUnit.Framework;
using Paway.WPF.UnitTest.Infrastructure;
using System;
using System.Windows.Media;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// 工具方法断言：动画时长、取色器、图片加载
    /// </summary>
    [TestFixture]
    public class MethodTests
    {
        [TestCase(0d, 250d)]
        [TestCase(1d, 250d)]
        [TestCase(16d, 250d)]      //2 * 100 = 200，低于下限
        [TestCase(256d, 400d)]     //4 * 100
        [TestCase(625d, 500d)]     //5 * 100
        [TestCase(10000d, 1000d)]  //10 * 100，钳到上限
        [TestCase(-256d, 400d)]    //取绝对值
        [TestCase(1000000d, 1000d)]
        public void AnimTime_FollowsFourthRootWithClamp(double value, double expected)
        {
            Assert.That(PMethod.AnimTime(value), Is.EqualTo(expected).Within(0.001));
        }

        [Test]
        public void AnimTime_MinTimeIsRespected()
        {
            Assert.That(PMethod.AnimTime(16d, 500), Is.EqualTo(500d).Within(0.001));
            Assert.That(PMethod.AnimTime(0d, 0), Is.EqualTo(0d).Within(0.001));
        }

        [Test]
        public void AnimTime_UpperBoundCannotBeRaised()
        {
            //minTime 只抬高下限，maxTime 依然是 1000
            Assert.That(PMethod.AnimTime(10000d, 2000), Is.EqualTo(1000d).Within(0.001));
        }

        [Test]
        public void ColorSelector_ClampsToEndColors()
        {
            var stops = UiThread.Invoke(() =>
            {
                var brush = (LinearGradientBrush)System.Windows.Application.Current.TryFindResource("ColorSelector");
                return new[] { brush.GradientStops[0].Color, brush.GradientStops[brush.GradientStops.Count - 1].Color };
            });

            Assert.That(UiThread.Invoke(() => PMethod.ColorSelector(-1)), Is.EqualTo(stops[0]));
            Assert.That(UiThread.Invoke(() => PMethod.ColorSelector(0)), Is.EqualTo(stops[0]));
            Assert.That(UiThread.Invoke(() => PMethod.ColorSelector(1)), Is.EqualTo(stops[1]));
            Assert.That(UiThread.Invoke(() => PMethod.ColorSelector(2)), Is.EqualTo(stops[1]));
        }

        [Test]
        public void ColorSelector_InterpolatesOpaqueColors()
        {
            var color = UiThread.Invoke(() => PMethod.ColorSelector(0.5));
            Assert.That(color.A, Is.EqualTo(255), "取色器输出的颜色应为不透明");
            Assert.That(color, Is.Not.EqualTo(Colors.Transparent));
        }

        [Test]
        public void ImageSource_EmptyPathReturnsNull()
        {
            Assert.That(ImageSourceHelper.ToSource(string.Empty), Is.Null);
        }
    }
}
