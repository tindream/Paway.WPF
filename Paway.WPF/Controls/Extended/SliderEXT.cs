using Paway.Helper;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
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
    /// Slider扩展
    /// </summary>
    public partial class SliderEXT : Slider
    {
        #region 依赖属性
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty RadiusProperty =
            DependencyProperty.RegisterAttached(nameof(Radius), typeof(CornerRadius), typeof(SliderEXT), new PropertyMetadata(new CornerRadius(2), OnRadiusChanged));
        /// <summary>
        /// 左圆角
        /// <para>默认值：2, 0, 0, 2</para>
        /// </summary>
        public static readonly DependencyProperty RadiusLeftProperty =
            DependencyProperty.RegisterAttached("RadiusLeft", typeof(CornerRadius), typeof(SliderEXT), new PropertyMetadata(new CornerRadius(2, 0, 0, 2)));
        /// <summary>
        /// 下圆角
        /// <para>默认值：0, 0, 2, 2</para>
        /// </summary>
        public static readonly DependencyProperty RadiusBottomProperty =
            DependencyProperty.RegisterAttached("RadiusBottom", typeof(CornerRadius), typeof(SliderEXT), new PropertyMetadata(new CornerRadius(0, 0, 2, 2)));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty TrackHeightProperty =
            DependencyProperty.RegisterAttached(nameof(TrackHeight), typeof(double), typeof(SliderEXT), new PropertyMetadata(3d));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty TrackButtonWidthProperty =
            DependencyProperty.RegisterAttached(nameof(TrackButtonWidth), typeof(double), typeof(SliderEXT), new PropertyMetadata(18d));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty TrackButtonHeightProperty =
            DependencyProperty.RegisterAttached(nameof(TrackButtonHeight), typeof(double), typeof(SliderEXT), new PropertyMetadata(18d));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty TrackColorLinearProperty =
            DependencyProperty.RegisterAttached(nameof(TrackColorLinear), typeof(ColorLinear), typeof(SliderEXT),
                new PropertyMetadata(new ColorLinear()));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty TrackBackgroundProperty =
            DependencyProperty.RegisterAttached(nameof(TrackBackground), typeof(Brush), typeof(SliderEXT),
                new PropertyMetadata(Colors.LightGray.ToBrush()));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ButtonTypeProperty =
            DependencyProperty.RegisterAttached(nameof(ButtonType), typeof(SliderButtonType), typeof(SliderEXT),
                new PropertyMetadata(SliderButtonType.Round, OnButtonTypeChanged));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ShowTrackTextProperty =
            DependencyProperty.RegisterAttached(nameof(ShowTrackText), typeof(bool), typeof(SliderEXT),
                new PropertyMetadata(false, OnShowTrackTextChanged));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.RegisterAttached(nameof(Title), typeof(string), typeof(SliderEXT));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty TitleMinWidthProperty =
            DependencyProperty.RegisterAttached(nameof(TitleMinWidth), typeof(double), typeof(SliderEXT));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ButtonImageProperty =
            DependencyProperty.RegisterAttached(nameof(ButtonImage), typeof(ImageSource), typeof(SliderEXT),
                new PropertyMetadata(null, OnButtonTypeChanged));

        /// <summary>
        /// 按钮样式事件
        /// </summary>
        internal event Action OnButtonTypeEvent;
        private static void OnButtonTypeChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
        {
            if (obj is SliderEXT slider)
            {
                slider.OnButtonTypeEvent?.Invoke();
            }
        }
        private static void OnShowTrackTextChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
        {
            if (obj is SliderEXT slider)
            {//刷新 显示刻度值
                var tickPlacement = slider.TickPlacement;
                slider.TickPlacement = TickPlacement.None;
                slider.TickPlacement = tickPlacement;
            }
        }
        private static void OnRadiusChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
        {
            if (obj is SliderEXT slider)
            {
                //先退订再挂，避免重复设置 Radius 时 Loaded 上叠加多个匿名委托
                slider.Loaded -= Slider_RadiusLoaded;
                slider.Loaded += Slider_RadiusLoaded;
            }
        }
        private static void Slider_RadiusLoaded(object sender, RoutedEventArgs e)
        {
            if (!(sender is SliderEXT slider)) return;
            if (((CornerRadius)slider.GetValue(RadiusLeftProperty)).TopLeft != slider.Radius.TopLeft)
                slider.SetValue(RadiusLeftProperty, new CornerRadius(slider.Radius.TopLeft, 0, 0, slider.Radius.BottomLeft));
            if (((CornerRadius)slider.GetValue(RadiusBottomProperty)).BottomLeft != slider.Radius.BottomLeft)
                slider.SetValue(RadiusBottomProperty, new CornerRadius(0, 0, slider.Radius.BottomRight, slider.Radius.BottomLeft));
        }

        #endregion

        #region 扩展
        /// <summary>
        /// 自定义边框圆角
        /// <para>默认值：2</para>
        /// </summary>
        [Category("扩展")]
        [Description("自定义边框圆角")]
        public CornerRadius Radius
        {
            get { return (CornerRadius)GetValue(RadiusProperty); }
            set { SetValue(RadiusProperty, value); }
        }
        /// <summary>
        /// 轨道高度
        /// <para>默认值：3</para>
        /// </summary>
        [Category("扩展")]
        [Description("轨道高度")]
        public double TrackHeight
        {
            get { return (double)GetValue(TrackHeightProperty); }
            set { SetValue(TrackHeightProperty, value); }
        }
        /// <summary>
        /// 轨道按钮宽度
        /// <para>默认值：18</para>
        /// </summary>
        [Category("扩展")]
        [Description("轨道按钮宽度")]
        [TypeConverter(typeof(LengthConverter))]
        public double TrackButtonWidth
        {
            get { return (double)GetValue(TrackButtonWidthProperty); }
            set { SetValue(TrackButtonWidthProperty, value); }
        }
        /// <summary>
        /// 轨道按钮高度
        /// <para>默认值：18</para>
        /// </summary>
        [Category("扩展")]
        [Description("轨道按钮高度")]
        [TypeConverter(typeof(LengthConverter))]
        public double TrackButtonHeight
        {
            get { return (double)GetValue(TrackButtonHeightProperty); }
            set { SetValue(TrackButtonHeightProperty, value); }
        }
        /// <summary>
        /// 轨道线性颜色
        /// <para>默认值：默认</para>
        /// </summary>
        [Category("扩展")]
        [Description("轨道线性颜色")]
        public ColorLinear TrackColorLinear
        {
            get { return (ColorLinear)GetValue(TrackColorLinearProperty); }
            set { SetValue(TrackColorLinearProperty, value); }
        }
        /// <summary>
        /// 轨道背景颜色
        /// <para>默认值：LightGray</para>
        /// </summary>
        [Category("扩展")]
        [Description("轨道背景颜色")]
        public Brush TrackBackground
        {
            get { return (Brush)GetValue(TrackBackgroundProperty); }
            set { SetValue(TrackBackgroundProperty, value); }
        }
        /// <summary>
        /// 按钮类型
        /// <para>默认值：Round</para>
        /// </summary>
        [Category("扩展")]
        [Description("按钮类型")]
        public SliderButtonType ButtonType
        {
            get { return (SliderButtonType)GetValue(ButtonTypeProperty); }
            set { SetValue(ButtonTypeProperty, value); }
        }
        /// <summary>
        /// 显示刻度值
        /// <para>默认值：false</para>
        /// </summary>
        [Category("扩展")]
        [Description("显示刻度值")]
        public bool ShowTrackText
        {
            get { return (bool)GetValue(ShowTrackTextProperty); }
            set { SetValue(ShowTrackTextProperty, value); }
        }
        /// <summary>
        /// 标题
        /// <para>默认值：未设置</para>
        /// </summary>
        [Category("扩展")]
        [Description("标题")]
        public string Title
        {
            get { return (string)GetValue(TitleProperty); }
            set { SetValue(TitleProperty, value); }
        }
        /// <summary>
        /// 标题最小长度
        /// <para>默认值：未设置</para>
        /// </summary>
        [Category("扩展")]
        [Description("标题最小长度")]
        public double TitleMinWidth
        {
            get { return (double)GetValue(TitleMinWidthProperty); }
            set { SetValue(TitleMinWidthProperty, value); }
        }
        /// <summary>
        /// 按钮图标
        /// <para>默认值：无</para>
        /// </summary>
        [Category("扩展")]
        [Description("按钮图标")]
        public ImageSource ButtonImage
        {
            get { return (ImageSource)GetValue(ButtonImageProperty); }
            set { SetValue(ButtonImageProperty, value); }
        }

        #endregion

        #region 动画进度
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty AnimationValueProperty =
            DependencyProperty.RegisterAttached(nameof(AnimationValue), typeof(double), typeof(SliderEXT), new FrameworkPropertyMetadata(0d, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnAnimationValueChanged));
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
        /// <summary>
        /// 正在把 Value 同步到 AnimationValue（避免触发反向动画）
        /// </summary>
        private bool _syncingAnimationValue;
        private static void OnAnimationValueChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e)
        {
            if (obj is SliderEXT slider)
            {
                //ValueChanged 把拖动结果同步回 AnimationValue 时不要反过来再启动一次动画
                if (slider._syncingAnimationValue) return;
                var target = (double)e.NewValue;
                //回调触发时 Value 已经是新值，原写法 (NewValue - Value) 恒为 0，动画时长永远是 375ms
                var fromValue = slider.Value;
                //原实现用 HoldEnd 动画直接写 Value：动画结束后时钟一直压制该属性，
                //之后用户拖动滑块、绑定赋值全部无效。
                //这里不再写本地值（Value=target 会顶掉 TwoWay/OneWay 绑定，实测绑定被移除），
                //过渡与释放逻辑统一在 RangeValueAnimator（撤时钟 + SetCurrentValue，保绑定）
                var animTime = PMethod.AnimTime(target - fromValue) * 1.5;
                RangeValueAnimator.Animate(slider, fromValue, target, animTime);
            }
        }

        #endregion

        #region ToolTip值更新路由事件
        /// <summary>
        /// ToolTip值更新路由事件
        /// </summary>
        public event EventHandler<ValueChangeEventArgs> TipValueChanged;
        /// <summary>
        /// ToolTip值更新路由事件
        /// </summary>
        private double OnTipValueChanged(double value, RoutedEvent routedEvent)
        {
            var args = new ValueChangeEventArgs(value, routedEvent, this);
            TipValueChanged?.Invoke(this, args);
            return args.Value;
        }
        /// <summary>
        /// ToolTip值更新显示路由事件
        /// </summary>
        public event EventHandler<ValueChangeEventArgs> TipValuesChanged;
        /// <summary>
        /// ToolTip值更新显示路由事件
        /// </summary>
        private void OnTipValuesChanged(double value, RoutedEvent routedEvent)
        {
            if (TipValuesChanged != null)
            {
                var args = new ValuesChangeEventArgs(value, this.AutoToolTipPrecision, routedEvent, this);
                TipValuesChanged.Invoke(this, args);
                this.ToolTip = args.Values;
            }
            else
            {
                this.ToolTip = value.Rounds(this.AutoToolTipPrecision, this.AutoToolTipPrecision);
            }
            if (toolTip != null) toolTip.Content = this.ToolTip;
        }

        #endregion
        #region 刻度值重写路由事件
        /// <summary>
        /// 刻度值重写路由事件
        /// </summary>
        public event EventHandler<ValueChangeEventArgs> TrackValueChanged;
        /// <summary>
        /// 刻度值重写路由事件
        /// </summary>
        private void OnTrackValueChanged(ValueChangeEventArgs e)
        {
            TrackValueChanged?.Invoke(this, e);
        }

        #endregion

        /// <summary>
        /// </summary>
        public SliderEXT()
        {
            DefaultStyleKey = typeof(SliderEXT);
            this.ValueChanged += SliderEXT_ValueChanged;
        }

        #region 刻度值
        /// <summary>
        /// 注册刻度值重写路由事件
        /// </summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            if (this.Child(out TickBarEXT tickBar, "TopTick"))
            {
                tickBar.TrackValueChanged -= TickBar_TrackValue;
                tickBar.TrackValueChanged += TickBar_TrackValue;
            }
        }
        private void TickBar_TrackValue(object sender, ValueChangeEventArgs e)
        {
            OnTrackValueChanged(e);
        }

        #endregion

        #region ToolTip
        private ToolTip toolTip;
        /// <summary>
        /// 点击移动到指定位置
        /// </summary>
        protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            //动画进行中按下时先撤掉动画并保留当前显示值：否则拖动被动画时钟压制，
            //且动画完成时会把值改成动画目标，覆盖这次的拖动结果。
            //过期动画的完成回调由 RangeValueAnimator 的代次令牌丢弃
            RangeValueAnimator.Cancel(this);
            base.OnPreviewMouseLeftButtonDown(e);
            var value = OnToolTipValueChanged(e.RoutedEvent);
            if (this.AutoToolTipPlacement == AutoToolTipPlacement.None) return;
            again:
            if (toolTip == null)
            {
                if (this.Child(out Thumb thumb))
                {
                    toolTip = new ToolTip
                    {
                        Placement = PlacementMode.Custom,
                        PlacementTarget = thumb,
                        CustomPopupPlacementCallback = AutoToolTipCustomPlacementCallbackTemp
                    };
                    thumb.ToolTip = toolTip;
                }
            }
            //模板无 Thumb 或自定义模板时 toolTip 仍为 null，原代码直接解引用会抛 NullReferenceException
            if (toolTip == null) return;
            OnTipValuesChanged(value, e.RoutedEvent);
            if (toolTip.IsOpen)
            {
                toolTip.IsOpen = false;
                //再次=True时位置不更新，需重置
                toolTip = null;
                goto again;
            }
            toolTip.IsOpen = true;
            PMethod.ExecuteMethod(toolTip.Parent, "Reposition");
        }
        private CustomPopupPlacement[] AutoToolTipCustomPlacementCallbackTemp(Size popupSize, Size targetSize, Point offset)
        {
            if (PMethod.ExecuteMethod(this, "AutoToolTipCustomPlacementCallback", out object result, popupSize, targetSize, offset))
            {
                return result as CustomPopupPlacement[];
            }
            return null;
        }
        /// <summary>
        /// 鼠标离开
        /// </summary>
        protected override void OnMouseLeave(MouseEventArgs e)
        {
            base.OnMouseLeave(e);
            if (this.toolTip != null) this.toolTip.IsOpen = false;
        }

        /// <summary>
        /// 拖动开始
        /// </summary>
        protected override void OnThumbDragStarted(DragStartedEventArgs e)
        {
            base.OnThumbDragStarted(e);
            if (this.toolTip != null) this.toolTip.IsOpen = false;
        }
        /// <summary>
        /// 拖动到指定位置
        /// </summary>
        protected override void OnThumbDragDelta(DragDeltaEventArgs e)
        {
            base.OnThumbDragDelta(e);
            OnToolTipValueChanged(e.RoutedEvent);
            if (this.Child(out Thumb thumb))
            {
                if (thumb.ToolTip is ToolTip toolTip)
                {
                    toolTip.Content = this.ToolTip;
                }
            }
        }

        private void SliderEXT_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            OnToolTipValueChanged(e.RoutedEvent);
            //动画之外的取值变化（用户拖动、外部直接赋值）必须同步回 AnimationValue：
            //AnimationValue 是"目标值"，不同步的话它一直停在旧目标上，
            //外部再次设置同一个目标时依赖属性无变化、动画回调不触发 —— 表现为"动画只有第一次有效"。
            //动画自身逐帧驱动的 Value 不能回写，否则会把目标值改掉、动画被打断。
            if (_syncingAnimationValue || RangeValueAnimator.IsAnimating(this)) return;
            _syncingAnimationValue = true;
            try
            {
                //SetCurrentValue：保留 AnimationValue 上的绑定，同时把新值推给绑定源
                this.SetCurrentValue(AnimationValueProperty, this.Value);
            }
            finally
            {
                _syncingAnimationValue = false;
            }
        }
        private double OnToolTipValueChanged(RoutedEvent routedEvent)
        {
            if (this.AutoToolTipPlacement == AutoToolTipPlacement.None) return this.Value;
            var value = OnTipValueChanged(this.Value, routedEvent);
            OnTipValuesChanged(value, routedEvent);
            return value;
        }

        #endregion
    }
}
