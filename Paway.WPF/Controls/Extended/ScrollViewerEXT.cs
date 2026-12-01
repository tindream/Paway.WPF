using System;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Paway.WPF
{
    /// <summary>
    /// ScrollViewer扩展
    /// </summary>
    public partial class ScrollViewerEXT : ScrollViewer
    {
        /// <summary>
        /// 自动滚动标记
        /// </summary>
        private bool iAutoScroll;

        #region 依赖属性
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ScrollBarColorProperty =
            DependencyProperty.RegisterAttached(nameof(ScrollBarColor), typeof(Brush), typeof(ScrollViewerEXT), new PropertyMetadata(Colors.Black.ToBrush()));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ScrollIntervalProperty =
            DependencyProperty.RegisterAttached(nameof(ScrollInterval), typeof(double), typeof(ScrollViewerEXT));
        /// <summary>
        /// 未应用：动画不可设置参数
        /// </summary>
        public static readonly DependencyProperty ScrollBarWidthProperty =
            DependencyProperty.RegisterAttached(nameof(ScrollBarWidth), typeof(double), typeof(ScrollViewerEXT), new PropertyMetadata(8d));
        /// <summary>
        /// 未应用：动画不可设置参数
        /// </summary>
        public static readonly DependencyProperty ScrollBarRadiusProperty =
            DependencyProperty.RegisterAttached(nameof(ScrollBarRadius), typeof(CornerRadius), typeof(ScrollViewerEXT), new PropertyMetadata(new CornerRadius(4)));
        #endregion

        #region 扩展
        /// <summary>
        /// 滚动条颜色
        /// <para>默认值：Black</para>
        /// </summary>
        [Category("扩展")]
        [Description("滚动条颜色")]
        public Brush ScrollBarColor
        {
            get { return (Brush)GetValue(ScrollBarColorProperty); }
            set { SetValue(ScrollBarColorProperty, value); }
        }
        /// <summary>
        /// 滚动间隔
        /// <para>默认值：未设置</para>
        /// </summary>
        [Category("扩展")]
        [Description("滚动间隔")]
        public double ScrollInterval
        {
            get { return (double)GetValue(ScrollIntervalProperty); }
            set { SetValue(ScrollIntervalProperty, value); }
        }
        /// <summary>
        /// 滚动条高度(宽度)
        /// <para>未应用：动画不可设置参数</para>
        /// <para>默认值：8</para>
        /// </summary>
        [Category("扩展")]
        [Description("滚动条高度(宽度)(未应用：动画不可设置参数)")]
        public double ScrollBarWidth
        {
            get { return (double)GetValue(ScrollBarWidthProperty); }
            set { SetValue(ScrollBarWidthProperty, value); }
        }
        /// <summary>
        /// 自定义边框圆角
        /// <para>未应用：动画不可设置参数</para>
        /// <para>默认值：4</para>
        /// </summary>
        [Category("扩展")]
        [Description("自定义边框圆角(未应用：动画不可设置参数)")]
        public CornerRadius ScrollBarRadius
        {
            get { return (CornerRadius)GetValue(ScrollBarRadiusProperty); }
            set { SetValue(ScrollBarRadiusProperty, value); }
        }

        #endregion

        #region 事件
        /// <summary>
        /// 滚动条高度变化事件
        /// </summary>
        public event Action ScrollableHeightChangedEvent;
        /// <summary>
        /// 滚动条宽度变化事件
        /// </summary>
        public event Action ScrollableWidthChangedEvent;

        #endregion

        /// <summary>
        /// ScrollViewer扩展
        /// </summary> 
        public ScrollViewerEXT() { }
        /// <summary>
        /// 可滚动范围变化时触发自动滚动与对外事件
        /// <para>用 OnPropertyChanged 取代 DependencyPropertyDescriptor.AddValueChanged：后者以弱Key/强Value保存订阅，
        /// 委托目标反向钉住Key导致实例永不回收；ScrollViewerEXT 是各列表控件的模板子元素，泄漏会连带整个控件子树</para>
        /// </summary>
        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (e.Property == ScrollableHeightProperty)
            {
                IAutoScroll();
                ScrollableHeightChangedEvent?.Invoke();
            }
            else if (e.Property == ScrollableWidthProperty)
            {
                IAutoScroll();
                ScrollableWidthChangedEvent?.Invoke();
            }
        }
        private void IAutoScroll()
        {
            if (this.iAutoScroll && this.Tag is ScrollViewerScrollInfo scrollInfo)
            {
                ScrollViewerBehavior.AutoScroll(this, scrollInfo.Time, scrollInfo.BeginTime, scrollInfo.Forever);
            }
        }
        /// <summary>
        /// 监听ScrollBar按下抬起状态
        /// </summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            if (Template.FindName("PART_VerticalScrollBar", this) is ScrollBar scrollBarV)
            {
                scrollBarV.PreviewMouseDown -= ScrollBar_PreviewMouseDown;
                scrollBarV.PreviewMouseDown += ScrollBar_PreviewMouseDown;
                scrollBarV.PreviewMouseUp -= ScrollBar_PreviewMouseUp;
                scrollBarV.PreviewMouseUp += ScrollBar_PreviewMouseUp;
            }
            if (Template.FindName("PART_HorizontalScrollBar", this) is ScrollBar scrollBarH)
            {
                scrollBarH.PreviewMouseDown -= ScrollBar_PreviewMouseDown;
                scrollBarH.PreviewMouseDown += ScrollBar_PreviewMouseDown;
                scrollBarH.PreviewMouseUp -= ScrollBar_PreviewMouseUp;
                scrollBarH.PreviewMouseUp += ScrollBar_PreviewMouseUp;
            }
        }
        private void ScrollBar_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            this.IDrag = false;
        }
        private void ScrollBar_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            this.IDrag = true;
        }

        #region 拖动滚动
        /// <summary>
        /// 正在拖动
        /// </summary>
        internal bool IDrag;
        private Point? startPoint;
        /// <summary>
        /// 按下开始拖动
        /// </summary>
        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed && e.ClickCount == 1)
            {
                if (this.ScrollableHeight > 0 || this.ScrollableWidth > 0)
                {
                    if (this.Parent(out Window window)) window.Cursor = Cursors.Hand;
                    this.startPoint = e.GetPosition(this);
                    this.IDrag = true;
                    //尝试将鼠标强制捕获到控件
                    CaptureMouse();
                    e.Handled = true;
                }
            }
            base.OnMouseLeftButtonDown(e);
            //无滚动条时标记未处理，由上级继续处理
            e.Handled = this.ScrollableHeight > 0 || this.ScrollableWidth > 0;
        }
        /// <summary>
        /// 移动位置
        /// </summary>
        protected override void OnPreviewMouseMove(MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && startPoint != null)
            {
                var movePoint = e.GetPosition(this);
                Calc(movePoint);
                this.startPoint = movePoint;
            }
            base.OnPreviewMouseMove(e);
        }
        /// <summary>
        /// 抬起停止拖动
        /// </summary>
        protected override void OnPreviewMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            if (startPoint != null)
            {
                Calc(e.GetPosition(this));
                this.startPoint = null;
                this.IDrag = false;
                //当控件具有鼠标捕获的话，则释放该捕获。
                ReleaseMouseCapture();
                if (this.Parent(out Window window)) window.Cursor = null;
            }
            base.OnPreviewMouseLeftButtonUp(e);
        }
        /// <summary>
        /// 拖动中鼠标捕获意外丢失（切换窗口、被其它控件抢占）时复位，否则 startPoint 不清空、IDrag 恒为 true，
        /// 光标卡在 Hand 且自动滚动永远无法恢复
        /// </summary>
        protected override void OnLostMouseCapture(MouseEventArgs e)
        {
            base.OnLostMouseCapture(e);
            if (this.startPoint != null)
            {
                this.startPoint = null;
                this.IDrag = false;
                if (this.Parent(out Window window)) window.Cursor = null;
            }
        }
        /// <summary>
        /// 计算移动距离
        /// </summary>
        private void Calc(Point endPoint)
        {
            var verticalOffset = endPoint.Y - startPoint.Value.Y;
            var horizontalOffset = endPoint.X - startPoint.Value.X;
            if (verticalOffset != 0 && this.ScrollableHeight > 0 && this.VerticalScrollBarVisibility != ScrollBarVisibility.Disabled)
            {
                this.ScrollToVerticalOffset(this.VerticalOffset - verticalOffset);
            }
            if (horizontalOffset != 0 && this.ScrollableWidth > 0 && this.HorizontalScrollBarVisibility != ScrollBarVisibility.Disabled)
            {
                this.ScrollToHorizontalOffset(this.HorizontalOffset - horizontalOffset);
            }
        }

        #endregion
        /// <summary>
        /// 滚动响应
        /// </summary>
        protected override void OnMouseWheel(MouseWheelEventArgs e)
        {
            if (this.ScrollableHeight > 0 && this.VerticalScrollBarVisibility != ScrollBarVisibility.Disabled)
            {
                if (ScrollInterval != 0) this.ScrollToVerticalOffset(this.VerticalOffset - e.Delta / 120 * ScrollInterval);
            }
            else if (this.ScrollableWidth > 0 && this.HorizontalScrollBarVisibility != ScrollBarVisibility.Disabled)
            {
                if (ScrollInterval != 0) this.ScrollToHorizontalOffset(this.HorizontalOffset - e.Delta / 120 * 50);
                else if (e.Delta > 0) this.LineLeft();
                else this.LineRight();
            }
            base.OnMouseWheel(e);
        }
        /// <summary>
        /// 自动滚动
        /// </summary>
        /// <param name="time">滚动耗时(s)(-1时默认30距离/s)</param>
        /// <param name="beginTime">开始延时(默认2s)</param>
        /// <param name="forever">无限重复(默认true)</param>
        public void AutoScroll(double time = -1, double beginTime = 2, bool forever = true)
        {
            iAutoScroll = true;
            if (this.ScrollableWidth > 0 || this.ScrollableHeight > 0)
            {
                ScrollViewerBehavior.AutoScroll(this, time, beginTime, forever);
            }
            else
            {
                this.Tag = new ScrollViewerScrollInfo(time, beginTime, forever);
            }
        }
        /// <summary>
        /// 停止自动滚动
        /// <para>原实现走 Pause，延时后会被自动恢复，等于没停</para>
        /// </summary>
        public void StopScroll()
        {
            if (this.Tag is ScrollViewerScrollInfo scrollInfo)
            {
                iAutoScroll = false;
                scrollInfo.Stop();
            }
        }
    }
}
