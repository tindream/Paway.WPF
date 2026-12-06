using Paway.Helper;
using System;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Paway.WPF
{
    /// <summary>
    /// ProgressBar扩展
    /// </summary>
    public partial class ProgressBarBase : ProgressBar
    {
        #region 启用监听，获取进度
        /// <summary>
        /// 启用监听，获取进度
        /// </summary>
        public static readonly DependencyProperty IsMonitoringProperty =
            DependencyProperty.RegisterAttached(nameof(IsMonitoring), typeof(bool), typeof(ProgressBarBase), new PropertyMetadata(false, OnIsMonitoringChanged));
        private static void OnIsMonitoringChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
        {
            if (obj is ProgressBarBase bar)
            {
                UpdateText(bar);
                bar.ValueChanged -= Bar_ValueChanged;
                if ((bool)e.NewValue)
                {
                    bar.ValueChanged += Bar_ValueChanged;
                }
            }
        }
        private static void Bar_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (sender is ProgressBarBase bar) UpdateText(bar);
        }
        private static void UpdateText(ProgressBarBase bar)
        {
            var range = bar.Maximum - bar.Minimum;
            if (range <= 0 || double.IsNaN(range)) return;
            if (bar.Dot == -2)
            {
                //SmallChange 为 0 时 (range / 0) 得到 Infinity，原 while 判断恒真 → UI 线程死循环
                var value = bar.SmallChange > 0 ? range / bar.SmallChange : 1;
                while (value / 10 >= 0.5)
                {
                    bar.Dot++;
                    value /= 10;
                }
                if (bar.Dot < 0) bar.Dot = 0;
            }
            var text = $"{((bar.Value - bar.Minimum) * 100 / range).Rounds(bar.Dot)}%";
            if (bar.ProgressValue != text) bar.SetValue(ProgressValueProperty, text);
        }
        /// <summary>
        /// 启用监听
        /// </summary>
        public bool IsMonitoring
        {
            get { return (bool)GetValue(IsMonitoringProperty); }
            set { SetValue(IsMonitoringProperty, value); }
        }
        /// <summary>
        /// 小数位数
        /// </summary>
        internal int Dot { get; set; } = -2;

        #endregion

        #region 动画进度
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty AnimationValueProperty =
            DependencyProperty.RegisterAttached(nameof(AnimationValue), typeof(double), typeof(ProgressBarBase), new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnAnimationValueChanged));
        /// <summary>
        /// 动画进度值
        /// <para>默认值：0</para>
        /// </summary>
        [Category("扩展")]
        [Description("动画进度值")]
        public double AnimationValue
        {
            get { return (double)GetValue(AnimationValueProperty); }
            set { SetValue(AnimationValueProperty, value); }
        }
        private static void OnAnimationValueChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
        {
            if (obj is ProgressBarBase bar)
            {
                var target = (double)e.NewValue;
                //回调触发时 Value 仍是动画前的值，可作为过渡起点（原写法用它算差值，逻辑正确）
                var fromValue = bar.Value;
                //原实现用 HoldEnd 动画直接写 Value：动画结束后时钟永久压制该属性，
                //之后外部给 Value 赋值（如进度回调直接推进度）全部无效，进度条停在旧值。
                //过渡与释放逻辑统一在 RangeValueAnimator（撤时钟 + SetCurrentValue，保绑定）
                var animTime = PMethod.AnimTime(target - fromValue) * 1.5;
                RangeValueAnimator.Animate(bar, fromValue, target, animTime);
            }
        }

        #endregion

        #region 依赖属性
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ProgressValueProperty =
            DependencyProperty.RegisterAttached(nameof(ProgressValue), typeof(string), typeof(ProgressBarBase));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ITextProperty =
            DependencyProperty.RegisterAttached(nameof(IText), typeof(bool), typeof(ProgressBarBase), new PropertyMetadata(true));

        #endregion

        #region 扩展
        /// <summary>
        /// 进度条显示文本
        /// <para>默认值：未设置</para>
        /// </summary>
        [Category("扩展")]
        [Description("进度条显示文本")]
        public string ProgressValue
        {
            get { return (string)GetValue(ProgressValueProperty); }
            set { SetValue(ProgressValueProperty, value); }
        }
        /// <summary>
        /// 显示进度值
        /// <para>默认值：true</para>
        /// </summary>
        [Category("扩展")]
        [Description("显示进度值")]
        public bool IText
        {
            get { return (bool)GetValue(ITextProperty); }
            set { SetValue(ITextProperty, value); }
        }

        #endregion

        /// <summary>
        /// 呈现时更新进度文本
        /// </summary>
        protected override void OnRender(DrawingContext drawingContext)
        {
            base.OnRender(drawingContext);
            UpdateText(this);
        }
    }
}
