using Xunit;
using Paway.WPF.UnitTest.Infrastructure;
using System;
using System.Windows.Media;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// 工具方法断言：动画时长、取色器、图片加载
    /// </summary>
    public class MethodTests
    {
        [Theory]
        [InlineData(0d, 250d)]
        [InlineData(1d, 250d)]
        [InlineData(16d, 250d)]      //2 * 100 = 200，低于下限
        [InlineData(256d, 400d)]     //4 * 100
        [InlineData(625d, 500d)]     //5 * 100
        [InlineData(10000d, 1000d)]  //10 * 100，钳到上限
        [InlineData(-256d, 400d)]    //取绝对值
        [InlineData(1000000d, 1000d)]
        public void AnimTime_FollowsFourthRootWithClamp(double value, double expected)
        {
            Assert.Equal(expected, PMethod.AnimTime(value), 0.001);
        }

        [Fact]
        public void AnimTime_MinTimeIsRespected()
        {
            Assert.Equal(500d, PMethod.AnimTime(16d, 500), 0.001);
            Assert.Equal(0d, PMethod.AnimTime(0d, 0), 0.001);
        }

        [Fact]
        public void AnimTime_UpperBoundCannotBeRaised()
        {
            //minTime 只抬高下限，maxTime 依然是 1000
            Assert.Equal(1000d, PMethod.AnimTime(10000d, 2000), 0.001);
        }

        [Fact]
        public void ColorSelector_ClampsToEndColors()
        {
            var stops = UiThread.Invoke(() =>
            {
                var brush = (LinearGradientBrush)System.Windows.Application.Current.TryFindResource("ColorSelector");
                return new[] { brush.GradientStops[0].Color, brush.GradientStops[brush.GradientStops.Count - 1].Color };
            });

            Assert.Equal(stops[0], UiThread.Invoke(() => PMethod.ColorSelector(-1)));
            Assert.Equal(stops[0], UiThread.Invoke(() => PMethod.ColorSelector(0)));
            Assert.Equal(stops[1], UiThread.Invoke(() => PMethod.ColorSelector(1)));
            Assert.Equal(stops[1], UiThread.Invoke(() => PMethod.ColorSelector(2)));
        }

        [Fact]
        public void ColorSelector_InterpolatesOpaqueColors()
        {
            var color = UiThread.Invoke(() => PMethod.ColorSelector(0.5));
            Assert.Equal(255, color.A);  // 取色器输出的颜色应为不透明
            Assert.NotEqual(Colors.Transparent, color);
        }

        [Fact]
        public void ImageSource_EmptyPathReturnsNull()
        {
            Assert.Null(ImageSourceHelper.ToSource(string.Empty));
        }
    }
}
