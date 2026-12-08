using Xunit;
using Paway.WPF.UnitTest.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// 动画辅助断言
    /// <para>动画在界面上一闪而过，方向、复位、事件次数、变换复用都只能靠断言判断</para>
    /// </summary>
    public class AnimationHelperTests
    {
        /// <summary>短动画：用于验证结束值</summary>
        private const int Time = 200;
        /// <summary>长动画：用于验证中途方向，避免调度延迟把动画跑完</summary>
        private const int LongTime = 100000;
        /// <summary>中等时长：淡入淡出中途采样</summary>
        private const int FadeLong = 3000;
        private const int FadeMid = 150;

        /// <summary>
        /// 在真实窗口内执行：Opacity 等 UIElement 属性的动画需要元素参与渲染才会推进时钟
        /// </summary>
        private static T Run<T>(Func<FrameworkElement, T> body)
        {
            return UiThread.Invoke(() =>
            {
                var element = new Border { Width = 100, Height = 50, Background = Brushes.Tomato };
                var window = new Window
                {
                    Width = 320,
                    Height = 220,
                    Content = element,
                    Background = Brushes.White,
                    ShowInTaskbar = false,
                    WindowStyle = WindowStyle.None
                };
                window.Show();
                UiThread.Pump(80);
                try
                {
                    return body(element);
                }
                finally
                {
                    window.Close();
                }
            });
        }

        private static TranslateTransform Translate(FrameworkElement element)
        {
            var single = element.RenderTransform as TranslateTransform;
            if (single != null) return single;
            var group = element.RenderTransform as TransformGroup;
            return group == null ? null : group.Children.OfType<TranslateTransform>().FirstOrDefault();
        }

        private static ScaleTransform Scale(FrameworkElement element)
        {
            var single = element.RenderTransform as ScaleTransform;
            if (single != null) return single;
            var group = element.RenderTransform as TransformGroup;
            return group == null ? null : group.Children.OfType<ScaleTransform>().FirstOrDefault();
        }

        /// <summary>
        /// 读取滑入动画的起点：BeginAnimation 后动画时钟在 0 时刻，值即 From
        /// <para>Left/Right 的 From 是 ±ActualWidth，Top/Bottom 是 ±ActualHeight，可据此判断入场方向</para>
        /// </summary>
        private static double[] StartOffset(FrameworkElement element, TransitionType type, bool horizontal)
        {
            AnimationHelper.Start(element, type, 0, LongTime);
            var extent = horizontal ? element.ActualWidth : element.ActualHeight;
            //BeginAnimation 后要等第一帧才应用 From；首帧耗时在不同运行时/机器上差异较大，轮询等待
            for (var i = 0; i < 25; i++)
            {
                UiThread.Pump(40);
                var translate = Translate(element);
                if (translate == null) continue;
                var value = horizontal ? translate.X : translate.Y;
                if (value != 0) return new[] { value, extent };
            }
            return new[] { 0d, extent };
        }

        /// <summary>
        /// 等待滑出动画离开 0 点后取样（滑出类起点都是 0，必须等到时钟推进）
        /// </summary>
        private static double[] SampleOutward(FrameworkElement element, TransitionType type, bool horizontal)
        {
            AnimationHelper.Start(element, type, 0, LongTime);
            for (var i = 0; i < 25; i++)
            {
                UiThread.Pump(40);
                var translate = Translate(element);
                if (translate == null) continue;
                var value = horizontal ? translate.X : translate.Y;
                if (Math.Abs(value) > 0.005)
                {
                    var extent = horizontal ? element.ActualWidth : element.ActualHeight;
                    return new[] { value, extent };
                }
            }
            return new[] { 0d, 0d };
        }

        /// <summary>
        /// 等待缩放动画离开起点后取样
        /// </summary>
        private static double SampleScale(FrameworkElement element, TransitionType type)
        {
            AnimationHelper.Start(element, type, 1, LongTime);
            for (var i = 0; i < 25; i++)
            {
                UiThread.Pump(40);
                var scale = Scale(element);
                if (scale == null) continue;
                var value = type == TransitionType.ScanX ? scale.ScaleX : scale.ScaleY;
                if (value > 0) return value;
            }
            return 0;
        }

        #region 淡入淡出
        [Fact]
        public void FadeIn_StartsTransparent()
        {
            var mid = Run(element =>
            {
                AnimationHelper.Start(element, TransitionType.FadeIn, 1, FadeLong);
                UiThread.Pump(FadeMid);
                return element.Opacity;
            });
            Assert.True(mid > 0);
            Assert.True(mid < 1);  // 渐入中途应处于半透明
        }

        [Fact]
        public void FadeIn_EndsOpaque()
        {
            var end = Run(element =>
            {
                AnimationHelper.Start(element, TransitionType.FadeIn, 1, Time);
                UiThread.Pump(800);
                return element.Opacity;
            });
            Assert.Equal(1, end, 0.001);
        }

        [Fact]
        public void FadeOut_FadesThenResets()
        {
            //FadeOut 播完撤掉动画时钟，Opacity 回到本地值 1（元素本身不被移除，由界面决定隐藏）
            var mid = Run(element =>
            {
                AnimationHelper.Start(element, TransitionType.FadeOut, 0, FadeLong);
                UiThread.Pump(FadeMid);
                return element.Opacity;
            });
            Assert.True(mid < 1);
            Assert.True(mid >= 0);  // 渐出中途应已变淡

            var end = Run(element =>
            {
                AnimationHelper.Start(element, TransitionType.FadeOut, 0, Time);
                UiThread.Pump(800);
                return element.Opacity;
            });
            Assert.Equal(1, end, 0.001);  // 复位是既有约定：动画结束撤时钟，属性回到本地值
        }
        #endregion

        #region 位移 / 缩放
        [Fact]
        public void SlideInTypes_MoveFromExpectedSide()
        {
            var samples = new Dictionary<TransitionType, double[]>();
            foreach (var type in new[] { TransitionType.Left, TransitionType.Right, TransitionType.Top, TransitionType.Bottom })
            {
                samples[type] = Run(element => StartOffset(element, type, type == TransitionType.Left || type == TransitionType.Right));
            }

            Assert.Equal(-samples[TransitionType.Left][1], samples[TransitionType.Left][0], 1.0);  // Left 应从左侧（-宽）滑入
            Assert.Equal(samples[TransitionType.Right][1], samples[TransitionType.Right][0], 1.0);  // Right 应从右侧（+宽）滑入
            Assert.Equal(-samples[TransitionType.Top][1], samples[TransitionType.Top][0], 1.0);  // Top 应从顶部（-高）滑入
            Assert.Equal(samples[TransitionType.Bottom][1], samples[TransitionType.Bottom][0], 1.0);  // Bottom 应从底部（+高）滑入
        }

        [Fact]
        public void SlideOutTypes_MoveTowardExpectedSide()
        {
            var samples = new Dictionary<TransitionType, double[]>();
            foreach (var type in new[] { TransitionType.ToLeft, TransitionType.ToRight, TransitionType.ToTop, TransitionType.ToBottom })
            {
                samples[type] = Run(element => SampleOutward(element, type, type == TransitionType.ToLeft || type == TransitionType.ToRight));
            }

            Assert.True((samples[TransitionType.ToLeft][0]) < 0, "ToLeft 应朝左滑出");
            Assert.True((samples[TransitionType.ToRight][0]) > 0, "ToRight 应朝右滑出");
            Assert.True((samples[TransitionType.ToTop][0]) < 0, "ToTop 应朝上滑出");
            Assert.True((samples[TransitionType.ToBottom][0]) > 0, "ToBottom 应朝下滑出");
            Assert.True((Math.Abs(samples[TransitionType.ToLeft][0])) <= samples[TransitionType.ToLeft][1], "位移不应超过自身宽度");
            Assert.True((Math.Abs(samples[TransitionType.ToBottom][0])) <= samples[TransitionType.ToBottom][1], "位移不应超过自身高度");
        }

        [Fact]
        public void ScanTypes_ScaleAlongAxis()
        {
            var x = Run(element => SampleScale(element, TransitionType.ScanX));
            var y = Run(element => SampleScale(element, TransitionType.ScanY));

            Assert.True(x > 0);
            Assert.True(x < 1);  // ScanX 应朝横向展开
            Assert.True(y > 0);
            Assert.True(y < 1);  // ScanY 应朝纵向展开
        }
        #endregion

        #region 复位 / 事件 / 变换复用
        [Fact]
        public void SlideAnimation_ResetsAfterCompleted()
        {
            //iReset=true 时动画结束会撤掉时钟，属性应回到基准值而不是停在终点
            var offset = Run(element =>
            {
                AnimationHelper.Start(element, TransitionType.ToLeft, 0, 120);
                UiThread.Pump(900);
                var translate = Translate(element);
                return translate == null ? double.NaN : translate.X;
            });
            Assert.Equal(0, offset, 0.5);  // 滑出动画结束后应复位，否则下次切换会从错误位置开始
        }

        [Fact]
        public void CompletedEvent_IsRaisedOnce()
        {
            var count = Run(element =>
            {
                var raised = 0;
                element.AddHandler(AnimationHelper.CompletedEvent, new RoutedEventHandler((s, e) => raised++));
                AnimationHelper.Start(element, TransitionType.FadeIn, 1, 120);
                UiThread.Pump(900);
                return raised;
            });

            Assert.Equal(1, count);  // 一次动画只应抛一次 Completed，否则界面会被重复通知
        }

        [Fact]
        public void RepeatedSlide_MustNotAccumulateTransforms()
        {
            var counts = Run(element =>
            {
                for (var i = 0; i < 20; i++)
                {
                    AnimationHelper.Start(element, TransitionType.Left, 0, 60);
                    UiThread.Pump(20);
                }
                var group = element.RenderTransform as TransformGroup;
                var translateCount = group == null
                    ? (element.RenderTransform is TranslateTransform ? 1 : 0)
                    : group.Children.OfType<TranslateTransform>().Count();
                var totalChildren = group == null ? 1 : group.Children.Count;
                return new[] { translateCount, totalChildren };
            });

            Assert.Equal(1, counts[0]);  // 同一元素反复播放平移动画只应复用一个 TranslateTransform
            Assert.True((counts[1]) <= 2, "TransformGroup 子项不应随播放次数增长");
        }
        #endregion

        #region 附加属性
        [Fact]
        public void AnimationValue_NotPlayedBeforeLoaded()
        {
            var result = UiThread.Invoke(() =>
            {
                var element = new Border { Width = 100, Height = 50 };
                AnimationHelper.SetValue(element, TransitionType.FadeOut);
                UiThread.Pump(60);
                return new { Opacity = element.Opacity, Animating = element.HasAnimatedProperties };
            });

            Assert.Equal(1, result.Opacity, 0.001);  // 元素未加载时不应提前执行动画
            Assert.False(result.Animating, "未加载时不应挂动画时钟");
        }

        [Fact]
        public void AnimationValue_PlaysImmediatelyWhenLoaded()
        {
            var animating = UiThread.Invoke(() =>
            {
                var element = new Border { Width = 100, Height = 50 };
                var window = new Window { Width = 300, Height = 200, Content = element, Background = Brushes.White };
                window.Show();
                UiThread.Pump(80);
                AnimationHelper.SetValue(element, TransitionType.FadeOut);
                var result = element.HasAnimatedProperties;
                window.Close();
                return result;
            });

            Assert.True(animating, "元素已加载时设置动画类型应立即播放");
        }
        #endregion
    }
}
