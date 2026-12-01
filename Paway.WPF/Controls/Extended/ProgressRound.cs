using Paway.Helper;
using System;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Paway.WPF
{
    /// <summary>
    /// ProgressBar扩展-圆形
    /// </summary>
    public partial class ProgressRound : ProgressBarBase
    {
        #region 依赖属性
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ForegroundColorLinearProperty =
            DependencyProperty.RegisterAttached(nameof(ForegroundColorLinear), typeof(ColorLinear), typeof(ProgressRound),
                new PropertyMetadata(new ColorLinear(Colors.LightGray, PMethod.ThemeColor())));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty IForwardProperty =
            DependencyProperty.RegisterAttached(nameof(IForward), typeof(bool), typeof(ProgressRound), new PropertyMetadata(true));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty IDragProperty =
            DependencyProperty.RegisterAttached(nameof(IDrag), typeof(bool), typeof(ProgressRound));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty AngleProperty =
            DependencyProperty.RegisterAttached(nameof(Angle), typeof(double), typeof(ProgressRound), new PropertyMetadata(360d));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty AngleStartProperty =
            DependencyProperty.RegisterAttached(nameof(AngleStart), typeof(double), typeof(ProgressRound));

        #endregion

        #region 扩展
        /// <summary>
        /// 进度条线性颜色
        /// <para>默认值：LightGray, 主题色</para>
        /// </summary>
        [Category("扩展")]
        [Description("进度条线性颜色")]
        public ColorLinear ForegroundColorLinear
        {
            get { return (ColorLinear)GetValue(ForegroundColorLinearProperty); }
            set { SetValue(ForegroundColorLinearProperty, value); }
        }
        /// <summary>
        /// 圆环的方向
        /// <para>默认值：True（正向，顺时针）</para>
        /// </summary>
        [Category("扩展")]
        [Description("圆环的方向")]
        public bool IForward
        {
            get { return (bool)GetValue(IForwardProperty); }
            set { SetValue(IForwardProperty, value); }
        }
        /// <summary>
        /// 允许鼠标拖动设置值
        /// <para>默认值：False</para>
        /// </summary>
        [Category("扩展")]
        [Description("允许鼠标拖动设置值")]
        public bool IDrag
        {
            get { return (bool)GetValue(IDragProperty); }
            set { SetValue(IDragProperty, value); }
        }
        /// <summary>
        /// 圆环度
        /// <para>默认值：360</para>
        /// </summary>
        [Category("扩展")]
        [Description("圆环度")]
        public double Angle
        {
            get { return (double)GetValue(AngleProperty); }
            set { SetValue(AngleProperty, value); }
        }
        /// <summary>
        /// 圆环旋转角度
        /// <para>默认值：0</para>
        /// </summary>
        [Category("扩展")]
        [Description("圆环旋转角度")]
        public double AngleStart
        {
            get { return (double)GetValue(AngleStartProperty); }
            set { SetValue(AngleStartProperty, value); }
        }

        #endregion

        /// <summary>
        /// </summary>
        public ProgressRound()
        {
            DefaultStyleKey = typeof(ProgressRound);
        }

        #region 拖动设置
        /// <summary>
        /// 拖动起始点
        /// </summary>
        private Point? startPoint;
        /// <summary>
        /// 按下开始拖动
        /// </summary>
        protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            ProgressDragHelper.Down(this, IDrag, e, ref startPoint);
            base.OnPreviewMouseLeftButtonDown(e);
        }
        /// <summary>
        /// 移动位置
        /// </summary>
        protected override void OnPreviewMouseMove(MouseEventArgs e)
        {
            ProgressDragHelper.Move(this, e, ref startPoint);
            base.OnPreviewMouseMove(e);
        }
        /// <summary>
        /// 抬起停止拖动
        /// </summary>
        protected override void OnPreviewMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            ProgressDragHelper.Up(this, e, ref startPoint);
            base.OnPreviewMouseLeftButtonUp(e);
        }

        #endregion

        #region 鼠标滚轮滚动设置
        /// <summary>
        /// 滚动设置
        /// </summary>
        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            if (IDrag)
            {
                var interval = e.Delta / 120 * (this.Maximum - this.Minimum) / 30;
                if ((Keyboard.Modifiers & ModifierKeys.Shift) == ModifierKeys.Shift) interval /= 3;
                else if ((Keyboard.Modifiers & ModifierKeys.Control) == ModifierKeys.Control) interval *= 3;
                var temp = this.Value + interval;
                //SmallChange 为 0 时 (temp/0) 溢出、(count*0) 恒为 0，会把值错误地归零
                if (this.SmallChange > 0)
                {
                    var count = (temp / this.SmallChange).ToInt();
                    temp = (count * this.SmallChange).Clear();
                }
                if (temp > this.Maximum) temp = this.Maximum;
                else if (temp < this.Minimum) temp = this.Minimum;
                if (this.Value != temp) this.Value = temp;
                e.Handled = true;
            }
            base.OnMouseWheel(e);
        }

        #endregion

        /// <summary>
        /// 锁定长宽比
        /// </summary>
        protected override void OnRenderSizeChanged(SizeChangedInfo sizeInfo)
        {
            this.Height = this.ActualWidth;
            base.OnRenderSizeChanged(sizeInfo);
        }
    }
}
