using Paway.Helper;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Paway.WPF
{
    /// <summary>
    /// ButtonEXT扩展
    /// </summary>
    public partial class ButtonEXT : Button
    {
        #region 依赖属性
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty RadiusProperty =
                DependencyProperty.RegisterAttached(nameof(Radius), typeof(CornerRadius), typeof(ButtonEXT), new PropertyMetadata(new CornerRadius(4)));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ItemBorderProperty =
            DependencyProperty.RegisterAttached(nameof(ItemBorder), typeof(ThicknessEXT), typeof(ButtonEXT));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ItemForegroundProperty =
            DependencyProperty.RegisterAttached(nameof(ItemForeground), typeof(BrushEXT), typeof(ButtonEXT),
            new PropertyMetadata(new BrushEXT(Colors.White, Colors.White, Colors.White)));

        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ItemBackgroundProperty =
            DependencyProperty.RegisterAttached(nameof(ItemBackground), typeof(BrushEXT), typeof(ButtonEXT),
            new PropertyMetadata(new BrushEXT(PConfig.Alpha)));

        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ImageWidthProperty =
            DependencyProperty.RegisterAttached(nameof(ImageWidth), typeof(double), typeof(ButtonEXT), new PropertyMetadata(double.NaN));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ImageHeightProperty =
            DependencyProperty.RegisterAttached(nameof(ImageHeight), typeof(double), typeof(ButtonEXT), new PropertyMetadata(double.NaN));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ImageDockProperty =
            DependencyProperty.RegisterAttached(nameof(ImageDock), typeof(Dock), typeof(ButtonEXT), new PropertyMetadata(Dock.Left));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ImageMarginProperty =
            DependencyProperty.RegisterAttached(nameof(ImageMargin), typeof(Thickness), typeof(ButtonEXT), new PropertyMetadata(new Thickness(0, 0, 2, 0)));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ImageStretchProperty =
            DependencyProperty.RegisterAttached(nameof(ImageStretch), typeof(Stretch), typeof(ButtonEXT),
            new PropertyMetadata(Stretch.Uniform));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ImageProperty =
            DependencyProperty.RegisterAttached(nameof(Image), typeof(ImageSourceEXT), typeof(ButtonEXT));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty KeysProperty =
            DependencyProperty.RegisterAttached(nameof(Keys), typeof(string), typeof(ButtonEXT));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ShortcutControlProperty =
            DependencyProperty.RegisterAttached(nameof(ShortcutControl), typeof(ModifierKeys), typeof(ButtonEXT), new PropertyMetadata(ModifierKeys.Control));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ShortcutKeyProperty =
            DependencyProperty.RegisterAttached(nameof(ShortcutKey), typeof(Key), typeof(ButtonEXT), new PropertyMetadata(Key.None, OnKeyChangedCallback));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ShortKeyProperty =
            DependencyProperty.RegisterAttached(nameof(ShortKey), typeof(Key), typeof(ButtonEXT), new PropertyMetadata(Key.None, OnKeyChangedCallback));

        /// <summary>
        /// </summary>
        public static readonly DependencyProperty IsLightProperty =
            DependencyProperty.RegisterAttached(nameof(IsLight), typeof(bool), typeof(ButtonEXT), new PropertyMetadata(false, OnColorTypeChangedCallback));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty IsLightAllProperty =
            DependencyProperty.RegisterAttached(nameof(IsLightAll), typeof(bool), typeof(ButtonEXT), new PropertyMetadata(false, OnColorTypeChangedCallback));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty TypeProperty =
            DependencyProperty.RegisterAttached(nameof(Type), typeof(ColorType), typeof(ButtonEXT), new PropertyMetadata(ColorType.Color, OnColorTypeChangedCallback));

        private static void OnColorTypeChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as ButtonEXT)?.OnColorTypeChanged(d, EventArgs.Empty);
        }
        private static void OnKeyChangedCallback(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            (d as ButtonEXT)?.OnKeyChanged(d, EventArgs.Empty);
        }

        /// <summary>
        /// </summary>
        public static readonly DependencyProperty IMoveWindowProperty =
            DependencyProperty.RegisterAttached(nameof(IMoveWindow), typeof(bool), typeof(ButtonEXT));

        #endregion

        #region 扩展
        /// <summary>
        /// 自定义边框圆角
        /// <para>默认值：4</para>
        /// </summary>
        [Category("扩展")]
        [Description("自定义边框圆角")]
        public CornerRadius Radius
        {
            get { return (CornerRadius)GetValue(RadiusProperty); }
            set { SetValue(RadiusProperty, value); }
        }
        /// <summary>
        /// 自定义边框线
        /// <para>默认值：0</para>
        /// </summary>
        [Category("扩展")]
        [Description("自定义边框线")]
        public ThicknessEXT ItemBorder
        {
            get { return (ThicknessEXT)GetValue(ItemBorderProperty); }
            set { SetValue(ItemBorderProperty, value); }
        }
        /// <summary>
        /// 自定义文本颜色
        /// <para>默认值：White, White, White</para>
        /// </summary>
        [Category("扩展")]
        [Description("自定义文本颜色")]
        public BrushEXT ItemForeground
        {
            get { return (BrushEXT)GetValue(ItemForegroundProperty); }
            set { SetValue(ItemForegroundProperty, value); }
        }

        /// <summary>
        /// 自定义背景颜色
        /// <para>默认值：200</para>
        /// </summary>
        [Category("扩展")]
        [Description("自定义背景颜色")]
        public BrushEXT ItemBackground
        {
            get { return (BrushEXT)GetValue(ItemBackgroundProperty); }
            set { SetValue(ItemBackgroundProperty, value); }
        }

        /// <summary>
        /// 背景图片宽度
        /// <para>默认值：double.NaN</para>
        /// </summary>
        [Category("扩展")]
        [Description("背景图片宽度")]
        [TypeConverter(typeof(LengthConverter))]
        public double ImageWidth
        {
            get { return (double)GetValue(ImageWidthProperty); }
            set { SetValue(ImageWidthProperty, value); }
        }
        /// <summary>
        /// 背景图片高度
        /// <para>默认值：double.NaN</para>
        /// </summary>
        [Category("扩展")]
        [Description("背景图片高度")]
        [TypeConverter(typeof(LengthConverter))]
        public double ImageHeight
        {
            get { return (double)GetValue(ImageHeightProperty); }
            set { SetValue(ImageHeightProperty, value); }
        }
        /// <summary>
        /// 背景图片位置
        /// <para>默认值：Left</para>
        /// </summary>
        [Category("扩展")]
        [Description("背景图片位置")]
        public Dock ImageDock
        {
            get { return (Dock)GetValue(ImageDockProperty); }
            set { SetValue(ImageDockProperty, value); }
        }
        /// <summary>
        /// 背景图片外边距
        /// <para>默认值：0, 0, 2, 0</para>
        /// </summary>
        [Category("扩展")]
        [Description("背景图片外边距")]
        public Thickness ImageMargin
        {
            get { return (Thickness)GetValue(ImageMarginProperty); }
            set { SetValue(ImageMarginProperty, value); }
        }
        /// <summary>
        /// 背景图片的内容如何拉伸才适合其磁贴
        /// <para>默认值：Uniform</para>
        /// </summary>
        [Category("扩展")]
        [Description("背景图片的内容如何拉伸才适合其磁贴")]
        public Stretch ImageStretch
        {
            get { return (Stretch)GetValue(ImageStretchProperty); }
            set { SetValue(ImageStretchProperty, value); }
        }
        /// <summary>
        /// 背景图片
        /// <para>默认值：无</para>
        /// </summary>
        [Category("扩展")]
        [Description("背景图片")]
        public ImageSourceEXT Image
        {
            get { return (ImageSourceEXT)GetValue(ImageProperty); }
            set { SetValue(ImageProperty, value); }
        }
        /// <summary>
        /// 控制键
        /// <para>默认值：Control</para>
        /// </summary>
        [Category("扩展")]
        [Description("控制键")]
        public ModifierKeys ShortcutControl
        {
            get { return (ModifierKeys)GetValue(ShortcutControlProperty); }
            set { SetValue(ShortcutControlProperty, value); }
        }
        /// <summary>
        /// 快捷键(与控制件键一起使用)
        /// <para>默认值：None</para>
        /// </summary>
        [Category("扩展")]
        [Description("快捷键(有控制键)")]
        public Key ShortcutKey
        {
            get { return (Key)GetValue(ShortcutKeyProperty); }
            set { SetValue(ShortcutKeyProperty, value); }
        }
        /// <summary>
        /// 短键(独立，无控制键)
        /// <para>默认值：None</para>
        /// </summary>
        [Category("扩展")]
        [Description("短键(无控制键)")]
        public Key ShortKey
        {
            get { return (Key)GetValue(ShortKeyProperty); }
            set { SetValue(ShortKeyProperty, value); }
        }
        /// <summary>
        /// 短键(独立，无控制键)
        /// <para>默认值：None</para>
        /// </summary>
        [Category("扩展")]
        [Description("短键(无控制键)"), Browsable(false)]
        public string Keys
        {
            get { return (string)GetValue(KeysProperty); }
            private set { SetValue(KeysProperty, value); }
        }

        /// <summary>
        /// 轻颜色样式
        /// <para>默认值：false</para>
        /// </summary>
        [Category("扩展")]
        [Description("轻颜色样式")]
        public bool IsLight
        {
            get { return (bool)GetValue(IsLightProperty); }
            set { SetValue(IsLightProperty, value); }
        }
        /// <summary>
        /// 轻颜色样式，无边框
        /// <para>默认值：false</para>
        /// </summary>
        [Category("扩展")]
        [Description("轻颜色样式，无边框")]
        public bool IsLightAll
        {
            get { return (bool)GetValue(IsLightAllProperty); }
            set { SetValue(IsLightAllProperty, value); }
        }
        /// <summary>
        /// 颜色样式
        /// <para>默认值：Color</para>
        /// </summary>
        [Category("扩展")]
        [Description("颜色样式")]
        public ColorType Type
        {
            get { return (ColorType)GetValue(TypeProperty); }
            set { SetValue(TypeProperty, value); }

        }
        /// <summary>
        /// 允许移动外层Window
        /// <para>默认值：false</para>
        /// </summary>
        [Category("扩展")]
        [Description("允许移动外层Window")]
        public bool IMoveWindow
        {
            get { return (bool)GetValue(IMoveWindowProperty); }
            set { SetValue(IMoveWindowProperty, value); }
        }

        #endregion

        /// <summary>
        /// </summary>
        public ButtonEXT()
        {
            DefaultStyleKey = typeof(ButtonEXT);
            this.Unloaded += ButtonEXT_Unloaded;
        }
        private void OnKeyChanged(object sender, EventArgs e)
        {
            if (this.ShortcutKey != Key.None)
            {
                this.Keys = $"({this.ShortcutKey})";
                if (this.Keys.Length > 5) this.Keys = $"({this.ShortcutKey.ToString().Substring(0, 3)})";
            }
            else if (this.ShortKey != Key.None)
            {
                if (this.ShortKey != Key.None) this.Keys = $"({this.ShortKey})";
                if (this.Keys.Length > 5) this.Keys = $"({this.ShortKey.ToString().Substring(0, 3)})";
            }
            else if (this.Keys != null)
            {
                this.Keys = null;
            }
        }
        private void OnColorTypeChanged(object sender, EventArgs e)
        {
            if (this.Type != ColorType.None)
            {
                var color = this.Type.Color();
                this.ItemBackground = new BrushEXT(color.ToAlpha(PConfig.Alpha));
            }
            if (this.IsLightAll)
            {
                this.ItemBorder = new ThicknessEXT(0);
            }
            else if (this.IsLight)
            {
                this.ItemBorder = new ThicknessEXT(1, 0);
            }
            if (this.IsLight || this.IsLightAll)
            {
                this.BorderBrush = Colors.LightGray.ToBrush();
                this.ItemForeground = new BrushEXT(null, Colors.White, Colors.White);
                this.ItemBackground.Normal = new ThemeForeground(Colors.Transparent);
            }
        }
        /// <summary>
        /// 监听顶层窗体按键
        /// </summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            ReleaseKeyWindow();
            //Command 多由绑定在模板应用之后才赋值，此处若要求 Command 非空会导致快捷键永久不注册；
            if (this.Parent(out Window window))
            {
                this.keyWindow = window;
                window.KeyDown -= Window_PreviewKeyDown;
                window.KeyDown += Window_PreviewKeyDown;
            }
        }
        private Window keyWindow;
        private void ReleaseKeyWindow()
        {
            if (this.keyWindow == null) return;
            this.keyWindow.KeyDown -= Window_PreviewKeyDown;
            this.keyWindow = null;
        }
        private void ButtonEXT_Unloaded(object sender, RoutedEventArgs e)
        {
            ReleaseKeyWindow();
        }
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (!this.IsLoaded) return;
            //按住 Alt 时 WPF 不会把字母报在 e.Key 上，而是报 Key.System，真实按键在 e.SystemKey：
            //原实现直接比较 e.Key，Alt+字母 永远匹配不上（不是被其它应用抢走）
            var key = e.Key == Key.System ? e.SystemKey : e.Key;
            if (key == Key.None) return;
            var modifiers = e.KeyboardDevice.Modifiers;
            //系统键本身就意味着 Alt 处于按下状态，个别输入法/远程桌面下 Modifiers 可能取不到 Alt
            if (e.Key == Key.System) modifiers |= ModifierKeys.Alt;
            //原实现只在 Command 非空时响应快捷键：只用 Click 的按钮界面上会显示 "(D)" 提示，但按键毫无反应。
            //这里补上 Click 回退，Command 与 Click 两种用法行为一致（OnClick 内部会触发 Click 事件与操作日志）。
            if (ShortKey != Key.None && key == ShortKey)
            {
                //短键(独立无控制键)：按住 Ctrl/Alt 时不再顺带触发，避免 Ctrl+E 同时命中 E 与 Ctrl+E 两个按钮
                if (modifiers != ModifierKeys.None) return;
                ExecuteShortcut();
                e.Handled = true;
            }
            else if (ShortcutKey != Key.None && (modifiers & ShortcutControl) == ShortcutControl && key == ShortcutKey)
            {
                ExecuteShortcut();
                e.Handled = true;
            }
        }
        private void ExecuteShortcut()
        {
            if (this.Command != null && this.Command.CanExecute(this.CommandParameter)) this.Command.Execute(this.CommandParameter);
            this.OnClick();
        }

        /// <summary>
        /// 事件日志记录
        /// </summary>
        protected override void OnClick()
        {
            var desc = this.ToolTip.ToStrings();
            if (desc.IsEmpty()) desc = this.Content.ToStrings();
            PConfig.AddOperateLog(this, desc);
            base.OnClick();
        }

        #region 拖拽节点
        /// <summary>
        /// 拖拽起点
        /// </summary>
        private Point? _lastMouseDown;
        /// <summary>
        /// 按下记录位置
        /// </summary>
        protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed && e.ClickCount == 1)
            {
                _lastMouseDown = e.GetPosition(this);
            }
            base.OnPreviewMouseLeftButtonDown(e);
        }
        /// <summary>
        /// 抬起停止拖动
        /// </summary>
        protected override void OnPreviewMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            if (_lastMouseDown != null)
            {
                _lastMouseDown = null;
            }
            base.OnPreviewMouseLeftButtonUp(e);
        }
        /// <summary>
        /// 启动拖动
        /// </summary>
        protected override void OnPreviewMouseMove(MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && _lastMouseDown != null)
            {
                Point currentPosition = e.GetPosition(this);
                if ((Math.Abs(currentPosition.X - _lastMouseDown.Value.X) > SystemParameters.MinimumHorizontalDragDistance) ||
                    (Math.Abs(currentPosition.Y - _lastMouseDown.Value.Y) > SystemParameters.MinimumVerticalDragDistance))
                {
                    _lastMouseDown = null;
                    if (this.AllowDrop)
                    {
                        DragDrop.DoDragDrop(this, this, DragDropEffects.Move);
                    }
                    else if (IMoveWindow)
                    {
                        this.ReleaseMouseCapture();
                        if (this.Parent(out Window window))
                        {
                            if ((bool)window.GetValue(WindowMonitor.IsDragMoveEnabledProperty))
                            {
                                window.DragMove();
                            }
                        }
                    }
                }
            }
            base.OnPreviewMouseMove(e);
        }
        /// <summary>
        /// 拖动进入时检查状态
        /// </summary>
        protected override void OnDragEnter(DragEventArgs e)
        {
            DragCheck(e, DragType.Enter);
            base.OnDragEnter(e);
        }
        /// <summary>
        /// 拖动过程中检查状态
        /// </summary>
        protected override void OnDragOver(DragEventArgs e)
        {
            DragCheck(e, DragType.Over);
            base.OnDragOver(e);
        }
        /// <summary>
        /// 拖动离开时检查状态
        /// </summary>
        protected override void OnDragLeave(DragEventArgs e)
        {
            DragCheck(e, DragType.Leave);
            base.OnDragLeave(e);
        }
        private void DragCheck(DragEventArgs e, DragType type)
        {
            e.Effects = DragDropEffects.None;
            e.Handled = true;
        }

        #endregion
    }
}
