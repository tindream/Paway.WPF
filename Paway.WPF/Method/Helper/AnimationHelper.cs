using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Paway.WPF
{
    /// <summary>
    /// 动画辅助
    /// </summary>
    public class AnimationHelper
    {
        /// <summary>
        /// 使控件立即进行透明度从0至1的渐变动画。若控件尚未加载完成，则将在其加载完成后再执行动画。
        /// </summary>
        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.RegisterAttached(nameof(Value), typeof(TransitionType), typeof(AnimationHelper), new PropertyMetadata(OnValueChanged));
        /// <summary>
        /// 动画类型
        /// </summary>
        public TransitionType Value { get; set; }
        /// <summary>
        /// Set动画类型
        /// </summary>
        public static TransitionType GetValue(DependencyObject obj)
        {
            return (TransitionType)obj.GetValue(ValueProperty);
        }
        /// <summary>
        /// Get动画类型
        /// </summary>
        public static void SetValue(DependencyObject obj, TransitionType value)
        {
            obj.SetValue(ValueProperty, value);
        }
        /// <summary>
        /// 控件尚未加载时暂存的动画类型
        /// </summary>
        private static readonly DependencyProperty PendingTypeProperty =
            DependencyProperty.RegisterAttached("PendingType", typeof(TransitionType?), typeof(AnimationHelper));
        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (!(d is FrameworkElement element) || !(e.NewValue is TransitionType type)) return;
            if (element.IsLoaded)
            {
                Start(element, type);
                return;
            }
            //原实现每次设置都往 Loaded 上叠一个匿名委托（Loaded 会在每次重新挂回可视树时触发，
            //且匿名委托无法退订），重复设置会累积执行；这里只保留一个待执行回调
            element.SetValue(PendingTypeProperty, type);
            element.Loaded -= Element_Loaded;
            element.Loaded += Element_Loaded;
        }
        private static void Element_Loaded(object sender, RoutedEventArgs e)
        {
            if (!(sender is FrameworkElement element)) return;
            element.Loaded -= Element_Loaded;
            if (element.GetValue(PendingTypeProperty) is TransitionType pending)
            {
                //Loaded 阶段元素还在初始化，此时 BeginAnimation 会被随后的样式/本地值应用覆盖掉
                //（实测：Loaded 内启动动画后 HasAnimatedProperties 立刻回到 false，界面看不到任何过渡）；
                //延后一次调度，让动画落在最终值之上
                element.BeginInvoke(() => Start(element, pending));
            }
        }
        /// <summary>
        /// 启动动画
        /// </summary>
        public static void Start(FrameworkElement element, TransitionType type, double toValue, int time, Action completed = null, bool iReset = true)
        {
            Start(element, type, toValue, null, time, completed, iReset);
        }
        /// <summary>
        /// 启动动画
        /// </summary>
        public static void Start(FrameworkElement element, TransitionType type, double toValue = 0, double? fromValue = null, int time = 0, Action completed = null, bool iReset = true)
        {
            if (element == null) return;
            switch (type)
            {
                case TransitionType.Width:
                    Start(element, FrameworkElement.WidthProperty, fromValue ?? element.ActualWidth, toValue, time, completed, iReset);
                    break;
                case TransitionType.Height:
                    Start(element, FrameworkElement.HeightProperty, fromValue ?? element.ActualHeight, toValue, time, completed, iReset);
                    break;
                case TransitionType.Opacity:
                    Start(element, UIElement.OpacityProperty, fromValue ?? element.Opacity, toValue, time, completed, iReset);
                    break;
                case TransitionType.FadeIn:
                    Start(element, UIElement.OpacityProperty, 0, 1, time, completed, iReset);
                    break;
                case TransitionType.FadeOut:
                    Start(element, UIElement.OpacityProperty, 1, 0, time, completed, iReset);
                    break;
                #region TranslateTransform 平移
                case TransitionType.Left:
                case TransitionType.Right:
                case TransitionType.Top:
                case TransitionType.Bottom:
                case TransitionType.ToLeft:
                case TransitionType.ToRight:
                case TransitionType.ToTop:
                case TransitionType.ToBottom:
                    //原实现每次都新建变换并追加到 TransformGroup.Children：
                    //同一元素（如 TransitionControl 的 ContentPresenter）反复切换时子项无限增长，渲染越来越慢
                    var translateTransform = GetAnimationTransform<TranslateTransform>(element, TranslateAnimationProperty);
                    switch (type)
                    {
                        case TransitionType.Left:
                            Start(translateTransform, element, TranslateTransform.XProperty, fromValue ?? -element.ActualWidth, toValue, time, completed, iReset);
                            break;
                        case TransitionType.Right:
                            Start(translateTransform, element, TranslateTransform.XProperty, fromValue ?? element.ActualWidth, toValue, time, completed, iReset);
                            break;
                        case TransitionType.Top:
                            Start(translateTransform, element, TranslateTransform.YProperty, fromValue ?? -element.ActualHeight, toValue, time, completed, iReset);
                            break;
                        case TransitionType.Bottom:
                            Start(translateTransform, element, TranslateTransform.YProperty, fromValue ?? element.ActualHeight, toValue, time, completed, iReset);
                            break;
                        case TransitionType.ToLeft:
                            Start(translateTransform, element, TranslateTransform.XProperty, toValue, fromValue ?? -element.ActualWidth, time, completed, iReset);
                            break;
                        case TransitionType.ToRight:
                            Start(translateTransform, element, TranslateTransform.XProperty, toValue, fromValue ?? element.ActualWidth, time, completed, iReset);
                            break;
                        case TransitionType.ToTop:
                            Start(translateTransform, element, TranslateTransform.YProperty, toValue, fromValue ?? -element.ActualHeight, time, completed, iReset);
                            break;
                        case TransitionType.ToBottom:
                            Start(translateTransform, element, TranslateTransform.YProperty, toValue, fromValue ?? element.ActualHeight, time, completed, iReset);
                            break;
                    }
                    break;

                #endregion
                #region ScaleTransform 缩放
                case TransitionType.ScanX:
                case TransitionType.ScanY:
                    //同 TranslateTransform：复用一个变换，避免 TransformGroup 子项随动画次数增长
                    var scaleTransform = GetAnimationTransform<ScaleTransform>(element, ScaleAnimationProperty);
                    switch (type)
                    {
                        case TransitionType.ScanX:
                            Start(scaleTransform, element, ScaleTransform.ScaleXProperty, fromValue ?? 0, toValue, time, completed);
                            break;
                        case TransitionType.ScanY:
                            Start(scaleTransform, element, ScaleTransform.ScaleYProperty, fromValue ?? 0, toValue, time, completed);
                            break;
                    }
                    break;

                #endregion
                #region RotateTransform 旋转
                case TransitionType.Rotate:
                    //同 TranslateTransform：复用一个旋转，避免 TransformGroup 子项随动画次数增长
                    var rotateTransform = GetAnimationTransform<RotateTransform>(element, RotateAnimationProperty);
                    Start(rotateTransform, element, RotateTransform.AngleProperty, fromValue ?? 0, toValue, time, completed);
                    break;

                    #endregion
            }
        }
        /// <summary>
        /// 元素上复用的平移变换
        /// </summary>
        private static readonly DependencyProperty TranslateAnimationProperty =
            DependencyProperty.RegisterAttached("TranslateAnimation", typeof(TranslateTransform), typeof(AnimationHelper));
        /// <summary>
        /// 元素上复用的缩放变换
        /// </summary>
        private static readonly DependencyProperty ScaleAnimationProperty =
            DependencyProperty.RegisterAttached("ScaleAnimation", typeof(ScaleTransform), typeof(AnimationHelper));
        /// <summary>
        /// 元素上复用的旋转变换
        /// </summary>
        private static readonly DependencyProperty RotateAnimationProperty =
            DependencyProperty.RegisterAttached("RotateAnimation", typeof(RotateTransform), typeof(AnimationHelper));
        /// <summary>
        /// 取得(必要时创建)本类挂在元素上的指定类型变换
        /// <para>已存在且仍挂在 RenderTransform 上则复用，否则新建并挂接</para>
        /// </summary>
        private static T GetAnimationTransform<T>(FrameworkElement element, DependencyProperty property) where T : Transform, new()
        {
            if (element.GetValue(property) is T cache)
            {
                if (ReferenceEquals(element.RenderTransform, cache)) return cache;
                if (element.RenderTransform is TransformGroup cacheGroup && cacheGroup.Children.Contains(cache)) return cache;
            }
            var transform = new T();
            element.SetValue(property, transform);
            if (element.RenderTransform is TransformGroup group)
            {
                group.Children.Add(transform);
            }
            else if (element.RenderTransform != null && element.RenderTransform.GetType() == typeof(T))
            {
                var newGroup = new TransformGroup();
                newGroup.Children.Add(element.RenderTransform);
                newGroup.Children.Add(transform);
                element.RenderTransform = newGroup;
            }
            else
            {
                //与原有实现一致：已有的非同类变换会被覆盖(原实现直接替换成新变换)
                element.RenderTransform = transform;
            }
            return transform;
        }
        /// <summary>
        /// 直接启动二维动画
        /// <para>iReset:还原动画</para>
        /// </summary>
        public static void Start(Transform transform, FrameworkElement element, DependencyProperty property, double fromValue, double toValue, int time = 0, Action completed = null, bool iReset = true)
        {
            transform.BeginAnimation(property, GetDoubleAnimation(fromValue, toValue, element, time, () => { if (iReset) transform.BeginAnimation(property, null); completed?.Invoke(); }));
        }
        /// <summary>
        /// 直接启动动画
        /// <para>iReset:还原动画</para>
        /// </summary>
        public static void Start(FrameworkElement element, DependencyProperty property, double fromValue, double toValue, int time = 0, Action completed = null, bool iReset = true)
        {
            if (element == null) return;
            element.BeginAnimation(property, GetDoubleAnimation(fromValue, toValue, element, time, () => { if (iReset) element.BeginAnimation(property, null); completed?.Invoke(); }));
        }

        #region Function
        private static DoubleAnimation GetDoubleAnimation(double from, double to, FrameworkElement element, double animTime = 0, Action completed = null)
        {
            if (animTime == 0)
            {
                var value = Math.Abs(from - to);
                if (value <= 1) value = Math.Max(element.ActualWidth, element.ActualHeight);
                animTime = PMethod.AnimTime(value);
            }
            var animation = new DoubleAnimation()
            {
                From = from,
                To = to,
                Duration = TimeSpan.FromMilliseconds(animTime),
            };
            animation.Completed += delegate
            {
                completed?.Invoke();
                element.RaiseEvent(new RoutedEventArgs(CompletedEvent));
            };
            return animation;
        }

        #endregion

        #region (Event) 
        /// <summary>
        /// 完成事件
        /// </summary>
        public static readonly RoutedEvent CompletedEvent = EventManager.RegisterRoutedEvent("Completed", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(AnimationHelper));
        /// <summary>
        /// Add
        /// </summary>
        public static void AddCompletedHandler(DependencyObject d, RoutedEventHandler handler)
        {
            if (d is UIElement uie)
            {
                uie.AddHandler(CompletedEvent, handler);
            }
        }
        /// <summary>
        /// Remove
        /// </summary>
        public static void RemoveCompletedHandler(DependencyObject d, RoutedEventHandler handler)
        {
            if (d is UIElement uie)
            {
                uie.RemoveHandler(CompletedEvent, handler);
            }
        }

        #endregion
    }
}
