using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Paway.Helper;

namespace Paway.WPF
{
    /// <summary>
    /// 一些帮助方法 - 装饰器
    /// </summary>
    public partial class PMethod
    {
        private static FrameworkElement LastWaterElement;
        private static readonly string NameWater = $"{nameof(PMethod)}_{nameof(WaterAdornerFixed)}";
        private static readonly string NameHit = $"{nameof(PMethod)}_{nameof(Hit)}";
        private static readonly string NameToast = $"{nameof(PMethod)}_{nameof(Toast)}";

        /// <summary>
        /// 计算动画时间
        /// </summary>
        public static double AnimTime(double value, int minTime = 250)
        {
            var animTime = (int)(Math.Pow(Math.Abs(value), 1.0 / 4) * 100);
            if (animTime < minTime) animTime = minTime;
            if (animTime > 1000) animTime = 1000;
            return animTime;
        }

        #region 装饰器-空白
        /// <summary>
        /// 装饰器-空白画板
        /// <para>element:当前控件</para>
        /// <para>hitTest=true 不路由事件（不穿透）</para>
        /// <para>hitTest=false 路由事件（穿透）</para>
        /// <para>iBingAllSize:绑定到父窗体大小</para>
        /// <para>iTop:置于项层</para>
        /// </summary>
        public static CustomAdorner CustomAdorner(FrameworkElement element, FrameworkElement content = null, bool hitTest = false, bool iBingParentSize = true, bool iTop = false)
        {
            return Invoke(() =>
            {
                if (element is Window window && window.Content is FrameworkElement temp) element = temp;
                {
                    var myAdornerLayer = ReloadAdorner(element);
                    if (myAdornerLayer == null) return null;

                    var customAdorner = new CustomAdorner(element, hitTest: hitTest);
                    customAdorner.ITop = iTop;
                    lock (myAdornerLayer)
                    {
                        myAdornerLayer.Add(customAdorner);
                        var list = myAdornerLayer.GetAdorners(element);
                        if (list != null)
                        {
                            //GetAdorners 返回该元素上的全部 Adorner，其中可能包含第三方 Adorner；
                            //原先 ConvertAll 强制转换会在存在第三方 Adorner 时抛 InvalidCastException
                            if (list.OfType<CustomAdorner>().Any(c => c.ITop))
                            {
                                var topList = new List<Adorner>();
                                var normalList = new List<Adorner>();
                                for (var i = 0; i < list.Length; i++)
                                {
                                    if (list[i] is CustomAdorner adorner && adorner.ITop) topList.Add(list[i]);
                                    else normalList.Add(list[i]);
                                    myAdornerLayer.Remove(list[i]);
                                }
                                for (var i = 0; i < normalList.Count; i++) myAdornerLayer.Add(normalList[i]);
                                for (var i = 0; i < topList.Count; i++) myAdornerLayer.Add(topList[i]);
                            }
                        }
                    }
                    if (content != null)
                    {
                        var canvas = customAdorner.GetCanvas();
                        canvas.Children.Add(content);
                        if (iBingParentSize)
                        {
                            var widthBinding = new Binding
                            {
                                Source = canvas,
                                Path = new PropertyPath(nameof(canvas.ActualWidth)),
                            };
                            var heightBinding = new Binding
                            {
                                Source = canvas,
                                Path = new PropertyPath(nameof(canvas.ActualHeight)),
                            };
                            content.SetBinding(FrameworkElement.WidthProperty, widthBinding);
                            content.SetBinding(FrameworkElement.HeightProperty, heightBinding);
                        }
                    }
                    return customAdorner;
                }
            });
        }
        /// <summary>
        /// 清除指定装饰器
        /// </summary>
        public static void ClearAdorner(FrameworkElement element, CustomAdorner adorner)
        {
            if (adorner == null) return;
            Invoke(() =>
            {
                if (element is Window window && window.Content is FrameworkElement temp) element = temp;
                {
                    var myAdornerLayer = ReloadAdorner(element);
                    if (myAdornerLayer == null) return;

                    lock (myAdornerLayer) myAdornerLayer.Remove(adorner);
                }
            });
        }
        /// <summary>
        /// 控件装饰器显示到Window
        /// <para>模拟弹框</para>
        /// <para>支持移动</para>
        /// </summary>
        public static CustomAdorner AdornerWindow(Window window, FrameworkElement content, int backAlpha = 100, bool iTop = false)
        {
            var adorner = CustomAdorner(window, content, true, false, iTop);
            //Invoke 失败（非UI线程或Application未创建）时返回 null
            var canvas = adorner?.GetCanvas();
            if (canvas == null) return null;
            canvas.Background = Colors.Black.ToAlpha(backAlpha).ToBrush();
            MoveAdorner(adorner);
            return adorner;
        }
        /// <summary>
        /// 控件装饰器显示到Window
        /// <para>模拟弹框</para>
        /// <para>支持移动</para>
        /// </summary>
        public static void PageFullAdorner(Window window, IWindowAdorner page, int backAlpha = 100, bool iBingParentSize = true, bool iTop = false, bool iMove = false)
        {
            if (!(page is FrameworkElement element)) throw new WarningException("page 不是有效的 FrameworkElement");
            CustomAdorner adorner = null;
            var iExit = false;
            var exitTime = DateTime.MinValue;

            //统一关闭：移除装饰器并退订窗体按键监听
            //原实现只移除装饰器，PreviewKeyDown 的匿名委托会永久留在窗体上（每预览一次图片累积一个，
            //并且一直持有装饰器与页面实例），这里改为显式退订。
            Action close = null;
            KeyEventHandler keyDown = (sender, e) =>
            {
                if (e.Key != Key.Escape) return;
                if (iExit && DateTime.Now.Subtract(exitTime).TotalMilliseconds < PConfig.DoubleInterval)
                {
                    var handle = adorner != null;
                    if (close != null) close();
                    e.Handled = handle;
                    return;
                }
                iExit = true;
                exitTime = DateTime.Now;
            };
            close = () =>
            {
                window.PreviewKeyDown -= keyDown;
                if (adorner != null && Parent(adorner.GetElement(), out Window ower))
                {
                    PMethod.ClearAdorner(ower, adorner);
                    adorner = null;
                }
            };
            page.CloseEvent += (sender, e) => { if (close != null) close(); };
            window.PreviewKeyDown += keyDown;

            adorner = PMethod.CustomAdorner(window, element, true, iBingParentSize, iTop);
            if (adorner == null)
            {
                //装饰器创建失败（非UI线程等），不要把按键监听留在窗体上
                window.PreviewKeyDown -= keyDown;
                return;
            }
            var canvas = adorner.GetCanvas();
            canvas.Background = Colors.Black.ToAlpha(backAlpha).ToBrush();
            if (iMove) MoveAdorner(adorner);
        }
        /// <summary>
        /// 移动装饰器内控件
        /// </summary>
        private static void MoveAdorner(CustomAdorner adorner)
        {
            var canvas = adorner.GetCanvas();
            var element = adorner.GetElement();
            //正在拖动标记
            bool iMoving = false;
            //拖拽起点
            Point moveStart = new Point(0, 0);
            var imagePoint = new Point();
            adorner.Loaded += (sender, e) =>
            {
                imagePoint.X = canvas.ActualWidth / 2 - element.ActualWidth / 2;
                imagePoint.Y = canvas.ActualHeight / 2 - element.ActualHeight / 2;
                Canvas.SetLeft(element, imagePoint.X);
                Canvas.SetTop(element, imagePoint.Y);
            };
            element.MouseDown += (sender, e) =>
            {
                if (e.LeftButton == MouseButtonState.Pressed)
                {
                    iMoving = true;
                    moveStart = e.GetPosition(canvas);
                    //尝试将鼠标强制捕获到控件
                    element.CaptureMouse();
                    e.Handled = true;
                }
            };
            element.PreviewMouseUp += (sender, e) =>
            {
                if (iMoving)
                {
                    iMoving = false;
                    //当控件具有鼠标捕获的话，则释放该捕获。
                    element.ReleaseMouseCapture();
                }
            };
            element.MouseMove += (sender, e) =>
            {
                if (iMoving)
                {
                    //Width/Height 未显式指定时为 NaN，用 NaN 做边界比较恒为 false，
                    //夹取失效后会把 NaN 写进 Canvas.Left/Top，控件直接从画板上消失
                    var elementWidth = double.IsNaN(element.Width) ? element.ActualWidth : element.Width;
                    var elementHeight = double.IsNaN(element.Height) ? element.ActualHeight : element.Height;
                    var point = e.GetPosition(canvas);
                    var x = imagePoint.X + point.X - moveStart.X;
                    {
                        if (x > canvas.ActualWidth) x = canvas.ActualWidth;
                        if (x < -elementWidth) x = -elementWidth;
                    }
                    var y = imagePoint.Y + point.Y - moveStart.Y;
                    {
                        if (y > canvas.ActualHeight) y = canvas.ActualHeight;
                        if (y < -elementHeight) y = -elementHeight;
                    }
                    imagePoint.X = x;
                    imagePoint.Y = y;
                    Canvas.SetLeft(element, imagePoint.X);
                    Canvas.SetTop(element, imagePoint.Y);

                    moveStart = point;
                }
            };
        }

        #endregion

        #region 装饰器-通知消息
        /// <summary>
        /// 装饰器-通知消息
        /// <para>取父窗体</para>
        /// <para>tag为hitAction点击参数，且具体排它性，会移除上一条tag</para>
        /// </summary>
        public static void Notice(DependencyObject parent, object msg, ColorType type = ColorType.Color, double? fontSize = null, int bottom = 35, object tag = null, Action<object> hitAction = null, Action completed = null)
        {
            Notice(parent, msg, 0, type, fontSize, bottom, tag, hitAction, completed);
        }
        /// <summary>
        /// 装饰器-通知消息
        /// <para>取父窗体</para>
        /// </summary>
        public static void Notice(DependencyObject parent, object msg, int time, ColorType type = ColorType.Color, double? fontSize = null, int bottom = 35, object tag = null, Action<object> hitAction = null, Action completed = null)
        {
            Invoke(() =>
            {
                if (!Parent(parent, out Window window)) return;
                if (window.Content is FrameworkElement element)
                {
                    var myAdornerLayer = ReloadAdorner(element);
                    if (myAdornerLayer == null) return;

                    var border = new Border
                    {
                        CornerRadius = new CornerRadius(3),
                    };
                    if (hitAction != null)
                    {
                        var block = new ButtonEXT()
                        {
                            Content = msg.ToStrings(),
                            HorizontalContentAlignment = HorizontalAlignment.Left,
                            Padding = new Thickness(10),
                            Margin = new Thickness(0),
                            Type = type,
                            MinWidth = 200,
                            MaxWidth = 600
                        };
                        if (fontSize != null) block.FontSize = fontSize.Value;
                        block.Click += (sender, e) =>
                        {
                            hitAction.Invoke(tag);
                            //原实现只做退场动画：列表项与装饰器都留在原地，
                            //常驻消息（time<0）点掉后仍占着一份高度，之后每条新消息都会按它往上偏移，
                            //并且这个装饰器连同消息内容一直被静态列表与装饰层持有
                            NoticeClose(border);
                        };
                        border.Child = block;
                    }
                    else
                    {
                        border.Background = type.Color().ToAlpha(PConfig.Alpha).ToBrush();
                        var block = new TextBlock()
                        {
                            Text = msg.ToStrings(),
                            Padding = new Thickness(10),
                            TextWrapping = TextWrapping.Wrap,
                            Foreground = Colors.White.ToBrush(),
                            MinWidth = 200,
                            MaxWidth = 600
                        };
                        if (fontSize != null) block.FontSize = fontSize.Value;
                        border.Child = block;
                    }
                    if (time == 0) time = 3000;
                    else if (time < 0) time = int.MaxValue - 125;
                    if (tag != null) NoticeClear(tag);
                    CustomAdorner noticeAdorner = null;
                    noticeAdorner = new CustomAdorner(element, border,
                        xFunc: () =>
                        {
                            var right = window is WindowEXT || (window.WindowStyle == System.Windows.WindowStyle.None && window.ResizeMode == ResizeMode.NoResize) ? 2 : 16;
                            return window.ActualWidth - border.ActualWidth - right;
                        },
                        yFunc: () =>
                        {
                            var code = border.GetHashCode();
                            var location = 0d;
                            lock (adornerNoticeLock)
                            {
                                var temp = adornerNoticeList.Find(c => c.Code == code);
                                if (temp == null && border.ActualHeight > 0)
                                {
                                    adornerIndex++;
                                    temp = new AdornerNoticeInfo(adornerIndex, code, border, tag);
                                    //记录所属装饰器，关闭时才能一并从装饰层移除（常驻消息不会走到自动完成分支）
                                    temp.Adorner = noticeAdorner;
                                    adornerNoticeList.Add(temp);
                                }
                                location = adornerNoticeList.Where(c => c.Index < temp?.Index).Sum(c => c.Height);
                            }
                            var top = window.WindowStyle != System.Windows.WindowStyle.None ? (window is WindowEXT windowEXT) ? windowEXT.HeaderHeight : 30 : 0;
                            var bottom2 = window is WindowEXT || (window.WindowStyle == System.Windows.WindowStyle.None && window.ResizeMode == ResizeMode.NoResize) ? 4 : 11;
                            return window.ActualHeight - border.ActualHeight - bottom - top - bottom2 - location;
                        },
                        completedFunc: () =>
                        {
                            var code = border.GetHashCode();
                            lock (adornerNoticeLock)
                            {
                                var temp = adornerNoticeList.Find(c => c.Code == code);
                                if (temp != null) adornerNoticeList.Remove(temp);
                            }
                            completed?.Invoke();
                        },
                        storyboardFunc: () =>
                        {
                            var storyboard = new Storyboard();
                            border.Tag = storyboard;

                            var tt = new TranslateTransform();
                            border.RenderTransform = tt;
                            var animIn = new DoubleAnimation(border.ActualWidth, -2, new Duration(TimeSpan.FromMilliseconds(125)));
                            var propertyX = new DependencyProperty[] { UIElement.RenderTransformProperty, TranslateTransform.XProperty };
                            Storyboard.SetTargetProperty(animIn, new PropertyPath("(0).(1)", propertyX));
                            storyboard.Children.Add(animIn);

                            var animOut = new DoubleAnimation(0, border.ActualHeight, new Duration(TimeSpan.FromMilliseconds(125)))
                            {
                                BeginTime = TimeSpan.FromMilliseconds(time + 125)
                            };
                            var propertyY2 = new DependencyProperty[] { UIElement.RenderTransformProperty, TranslateTransform.YProperty };
                            Storyboard.SetTargetProperty(animOut, new PropertyPath("(0).(1)", propertyY2));
                            storyboard.Children.Add(animOut);

                            return storyboard;
                        }, hitTest: hitAction != null);
                    noticeAdorner.ITop = true;
                    lock (myAdornerLayer) myAdornerLayer.Add(noticeAdorner);
                }
            });
        }
        /// <summary>
        /// 清空指定tag消息列表装饰器
        /// </summary>
        public static bool NoticeClear(object tag, Action completed = null)
        {
            //锁内只取快照：下面的关闭流程要切到 UI 线程做退场动画，
            //若持锁同步 Invoke，而 UI 线程正卡在 Notice 的 yFunc（同样取这把锁），双方互等即死锁
            List<AdornerNoticeInfo> list;
            lock (adornerNoticeLock) list = adornerNoticeList.FindAll(c => c.Tag != null && c.Tag.Equals(tag));
            for (var i = 0; i < list.Count; i++)
            {
                NoticeClear(list[i], i == list.Count - 1 ? completed : null);
            }
            return list.Count > 0;
        }
        /// <summary>
        /// 点击关闭：按控件找到堆叠记录，走统一关闭流程
        /// </summary>
        private static void NoticeClose(Border border)
        {
            AdornerNoticeInfo info;
            lock (adornerNoticeLock) info = adornerNoticeList.Find(c => c.Border == border);
            if (info != null)
            {
                NoticeClear(info, null);
                return;
            }
            //尚未测量完就点击（还没进列表），只做退场动画，交给主 Storyboard 的完成回调收尾
            AnimationHelper.Start(border, TransitionType.ToRight);
        }
        private static void NoticeClear(AdornerNoticeInfo adornerNotice, Action completed)
        {
            var border = adornerNotice.Border;
            if (border == null) return;
            Action action = () => AnimationHelper.Start(border, TransitionType.ToRight, completed: () =>
            {
                if (border.Tag is Storyboard storyboard1)
                {
                    storyboard1.Remove(border);
                }
                //原实现只做退场动画：列表项与装饰器都留在原地，
                //常驻消息（time<0）走不到自动完成分支，会永久占用静态列表并影响后续消息的堆叠位置
                NoticeRemove(adornerNotice);
                completed?.Invoke();
            });
            //原实现在调用线程直接 BeginAnimation，后台线程调用 NoticeClear 会跨线程访问 UI 抛异常；
            //这里不再走同步 Invoke（与 yFunc 争同一把锁会互等），已在 UI 线程就直接执行，否则排队
            if (border.CheckAccess()) action();
            else BeginInvoke(action);
        }
        /// <summary>
        /// 从通知列表与装饰层移除
        /// </summary>
        private static void NoticeRemove(AdornerNoticeInfo adornerNotice)
        {
            lock (adornerNoticeLock)
            {
                adornerNoticeList.Remove(adornerNotice);
            }
            var adorner = adornerNotice.Adorner;
            if (adorner == null) return;
            var myAdornerLayer = AdornerLayer.GetAdornerLayer(adorner.AdornedElement);
            if (myAdornerLayer == null) return;
            lock (myAdornerLayer) myAdornerLayer.Remove(adorner);
        }
        private static readonly object adornerNoticeLock = new object();
        /// <summary>
        /// 通知消息计数器，作为唯一顺序标识
        /// </summary>
        private static int adornerIndex;
        private static readonly List<AdornerNoticeInfo> adornerNoticeList = new List<AdornerNoticeInfo>();

        #endregion

        #region 装饰器-特效
        /// <summary>
        /// 装饰器-收到消息装入列表
        /// <para>当前控件</para>
        /// </summary>
        public static void SlowIn(FrameworkElement parent, object msg, int time = 500, double xMove = 0, double yMove = 0, double size = 36, Color? color = null, Color? backColor = null, Action completed = null)
        {
            Invoke(() =>
            {
                var myAdornerLayer = ReloadAdorner(parent);
                if (myAdornerLayer == null) return;

                var block = new TextBlock()
                {
                    Text = msg.ToStrings(),
                    FontSize = size,
                    Padding = new Thickness(10, 2, 10, 2),
                };
                if (color != null) block.Foreground = color.Value.ToBrush();
                if (backColor != null) block.Background = backColor.Value.ToBrush();
                else block.Background = Colors.White.ToAlpha(100).ToBrush();
                var slowInAdorner = new CustomAdorner(parent, block, storyboardFunc: () =>
                {
                    var storyboard = new Storyboard();

                    var animTime = AnimTime(block.FontSize - 12) * 3;
                    var animation = new DoubleAnimation(block.FontSize, 12, new Duration(TimeSpan.FromMilliseconds(animTime)))
                    {
                        BeginTime = TimeSpan.FromMilliseconds(time),
                        AccelerationRatio = 0.9,
                        DecelerationRatio = 0.1
                    };
                    Storyboard.SetTargetProperty(animation, new PropertyPath(TextBlock.FontSizeProperty));
                    storyboard.Children.Add(animation);

                    var tt = new TranslateTransform();
                    block.RenderTransform = tt;
                    if (xMove != 0)
                    {
                        var wMove = (parent.ActualWidth / 2 - block.ActualWidth / 2) * xMove;
                        var animX = new DoubleAnimation(0, wMove, new Duration(TimeSpan.FromMilliseconds(animTime)))
                        {
                            BeginTime = TimeSpan.FromMilliseconds(time),
                            AccelerationRatio = 0.9,
                            DecelerationRatio = 0.1
                        };
                        var propertyX = new DependencyProperty[] { TextBlock.RenderTransformProperty, TranslateTransform.XProperty };
                        Storyboard.SetTargetProperty(animX, new PropertyPath("(0).(1)", propertyX));
                        storyboard.Children.Add(animX);
                    }
                    if (yMove != 0)
                    {
                        var hMove = (parent.ActualHeight / 2 - block.ActualHeight / 2) * yMove;
                        var animY = new DoubleAnimation(0, hMove, new Duration(TimeSpan.FromMilliseconds(animTime)))
                        {
                            AccelerationRatio = 0.1,
                            DecelerationRatio = 0.9,
                            BeginTime = TimeSpan.FromMilliseconds(time)
                        };
                        var propertyY = new DependencyProperty[] { TextBlock.RenderTransformProperty, TranslateTransform.YProperty };
                        Storyboard.SetTargetProperty(animY, new PropertyPath("(0).(1)", propertyY));
                        storyboard.Children.Add(animY);
                    }

                    return storyboard;
                }, completedFunc: completed);
                lock (myAdornerLayer) myAdornerLayer.Add(slowInAdorner);
            });
        }

        /// <summary>
        /// 装饰器-移动触发水波纹底色
        /// </summary>
        public static void WaterAdornerFixed(FrameworkElement element, MouseEventArgs e, double width = 100)
        {
            var myAdornerLayer = ReloadAdorner(element);
            if (myAdornerLayer == null) return;

            var point = e.GetPosition(element);
            var x = Math.Max(element.ActualWidth - point.X, point.X);
            var y = Math.Max(element.ActualHeight - point.Y, point.Y);
            var autoWidth = Math.Sqrt(Math.Pow(x, 2) + Math.Pow(y, 2)) * 2;
            if (width == 0 || width > autoWidth) width = autoWidth;

            var ellipse = new Ellipse() { Width = width, Height = width, Fill = Colors.Black.ToAlpha(20).ToBrush() };
            if (LastWaterElement != null) ClearAdorner(ReloadAdorner(LastWaterElement), LastWaterElement, NameWater);
            var waterAdornerFixed = new CustomAdorner(element, ellipse, null, () => point.X - ellipse.ActualWidth / 2, () => point.Y - ellipse.ActualHeight / 2, hitTest: false) { Name = NameWater };
            lock (myAdornerLayer) myAdornerLayer.Add(waterAdornerFixed);
            LastWaterElement = element;
        }
        /// <summary>
        /// 装饰器-点击触发水波纹特效
        /// </summary>
        public static void WaterAdorner(MouseEventArgs e, FrameworkElement element = null, double width = 0, double maxWidth = 300)
        {
            if (element == null)
            {
                if (e.OriginalSource is FrameworkElement temp) element = temp;
                else return;
            }
            if (element is Adorner adorner)
            {//暂未使用(响应事件时?)
                if (adorner.AdornedElement is FrameworkElement framework)
                {
                    element = framework;
                }
            }
            if (element is TextBlock textBlock)
            {
                if (textBlock.Parent is FrameworkElement framework)
                {
                    element = framework;
                }
                else if (Parent(textBlock, out ContentPresenter content) && content.Parent is FrameworkElement framework2)
                {
                    element = framework2;
                }
            }
            var myAdornerLayer = WaterAdorner(element, e, null, width, maxWidth);
            if (myAdornerLayer == null)
            {
                if (!Parent(element, out Window window)) return;
                if (window.Content is FrameworkElement element2)
                {
                    WaterAdorner(element2, e, null, width, maxWidth);
                }
            }
        }
        /// <summary>
        /// 装饰器-点击触发水波纹特效
        /// </summary>
        private static AdornerLayer WaterAdorner(FrameworkElement element, MouseEventArgs e, Color? color = null, double width = 0, double maxWidth = 300)
        {
            var myAdornerLayer = ReloadAdorner(element);
            if (myAdornerLayer == null) return null;

            var point = e.GetPosition(element);
            var x = Math.Max(element.ActualWidth - point.X, point.X);
            var y = Math.Max(element.ActualHeight - point.Y, point.Y);
            var autoWidth = Math.Sqrt(Math.Pow(x, 2) + Math.Pow(y, 2)) * 2;
            if (width == 0 || width > autoWidth) width = autoWidth;
            if (maxWidth > 0 && width > maxWidth) width = maxWidth;

            if (color == null) color = PConfig.Color;
            var ellipse = new Ellipse() { Width = 10, Height = 10, Fill = color.Value.ToBrush() };
            var waterAdorner = new CustomAdorner(element, ellipse, null, () => point.X - ellipse.ActualWidth / 2, () => point.Y - ellipse.ActualHeight / 2, () =>
            {
                var storyboard = new Storyboard();
                var animTime = AnimTime(width) * 1.3;

                var animWidth = new DoubleAnimation(10, width, new Duration(TimeSpan.FromMilliseconds(animTime)));
                Storyboard.SetTargetProperty(animWidth, new PropertyPath(FrameworkElement.WidthProperty));
                storyboard.Children.Add(animWidth);

                var animHeight = new DoubleAnimation(10, width, new Duration(TimeSpan.FromMilliseconds(animTime)));
                Storyboard.SetTargetProperty(animHeight, new PropertyPath(FrameworkElement.HeightProperty));
                storyboard.Children.Add(animHeight);

                var animColor = new ColorAnimation(color.Value, color.Value.ToAlpha(10), new Duration(TimeSpan.FromMilliseconds(300)));
                //ellipse.Fill.BeginAnimation(SolidColorBrush.ColorProperty, animColor);
                var propertyChain = new DependencyProperty[] { Ellipse.FillProperty, SolidColorBrush.ColorProperty };
                Storyboard.SetTargetProperty(animColor, new PropertyPath("(0).(1)", propertyChain));
                storyboard.Children.Add(animColor);

                return storyboard;
            });
            lock (myAdornerLayer) myAdornerLayer.Add(waterAdorner);
            return myAdornerLayer;
        }
        /// <summary>
        /// 清除装饰器上指定名称装饰
        /// </summary>
        private static void ClearAdorner(AdornerLayer myAdornerLayer, FrameworkElement element, string name)
        {
            if (myAdornerLayer == null) return;
            lock (myAdornerLayer)
            {
                var list = myAdornerLayer.GetAdorners(element);
                while (list != null)
                {
                    var last = list.FirstOrDefault(c => c.Name == name);
                    if (last == null) break;
                    myAdornerLayer.Remove(last);
                    list = myAdornerLayer.GetAdorners(element);
                }
            }
        }

        #endregion

        #region 装饰器-提示信息
        /// <summary>
        /// 装饰器-自定义吐泡消息框-Toast
        /// <para>取父窗体</para>
        /// </summary>
        public static void Toast(DependencyObject parent, object msg, ColorType type = ColorType.Color, int? fontSize = null, Action completed = null)
        {
            Toast(parent, msg, 0, type, fontSize, completed);
        }
        /// <summary>
        /// 装饰器-自定义吐泡消息框-Toast
        /// <para>取父窗体</para>
        /// </summary>
        public static void Toast(DependencyObject parent, object msg, int time, ColorType type = ColorType.Color, int? fontSize = null, Action completed = null)
        {
            Invoke(() =>
            {
                if (!Parent(parent, out Window window)) return;
                if (window.Content is FrameworkElement element)
                {
                    var myAdornerLayer = ReloadAdorner(element);
                    if (myAdornerLayer == null) return;

                    var color = type.Color().ToAlpha(PConfig.Alpha);
                    var border = new Border
                    {
                        CornerRadius = new CornerRadius(3),
                        Background = color.ToBrush(),
                    };
                    var block = new TextBlock()
                    {
                        Text = msg.ToStrings(),
                        Padding = new Thickness(10),
                        TextWrapping = TextWrapping.Wrap,
                        TextAlignment = TextAlignment.Center,
                        Foreground = Colors.White.ToBrush(),
                        MinWidth = 200,
                        MaxWidth = 600
                    };
                    if (fontSize != null) block.FontSize = fontSize.Value;
                    border.Child = block;
                    if (time == 0) time = 3000;

                    ToastClear(myAdornerLayer, element, NameToast);
                    var toastAdorner = new CustomAdorner(element, border, yFunc: () =>
                    {
                        var top = window.ActualHeight - border.ActualHeight;
                        var bottom = top * 3 / 20;
                        if (bottom < 68) bottom = 68;
                        top -= bottom;
                        return top;
                    }, storyboardFunc: () =>
                    {
                        var storyboard = new Storyboard();
                        border.Tag = storyboard;

                        var tt = new TranslateTransform();
                        border.RenderTransform = tt;
                        var animIn = new DoubleAnimation(-border.ActualHeight, 0, new Duration(TimeSpan.FromMilliseconds(125)));
                        var propertyY = new DependencyProperty[] { UIElement.RenderTransformProperty, TranslateTransform.YProperty };
                        Storyboard.SetTargetProperty(animIn, new PropertyPath("(0).(1)", propertyY));
                        storyboard.Children.Add(animIn);

                        var animTime = AnimTime(border.ActualHeight);
                        var animColor = new ColorAnimation(color, color.ToAlpha(0), new Duration(TimeSpan.FromMilliseconds(animTime)))
                        {
                            BeginTime = TimeSpan.FromMilliseconds(time + 125)
                        };
                        var propertyChain = new DependencyProperty[] { Border.BackgroundProperty, SolidColorBrush.ColorProperty };
                        Storyboard.SetTargetProperty(animColor, new PropertyPath("(0).(1)", propertyChain));
                        storyboard.Children.Add(animColor);

                        var animOut = new DoubleAnimation(0, border.ActualHeight + 0, new Duration(TimeSpan.FromMilliseconds(animTime)))
                        {
                            BeginTime = TimeSpan.FromMilliseconds(time + 125)
                        };
                        var propertyY2 = new DependencyProperty[] { UIElement.RenderTransformProperty, TranslateTransform.YProperty };
                        Storyboard.SetTargetProperty(animOut, new PropertyPath("(0).(1)", propertyY2));
                        storyboard.Children.Add(animOut);

                        return storyboard;
                    }, completedFunc: completed)
                    { Name = NameToast };
                    lock (myAdornerLayer) myAdornerLayer.Add(toastAdorner);
                }
            });
        }
        private static void ToastClear(AdornerLayer myAdornerLayer, FrameworkElement element, string name)
        {
            Adorner[] list = null;
            lock (myAdornerLayer) list = myAdornerLayer.GetAdorners(element);
            if (list == null) return;
            for (var i = 0; i < list.Length; i++)
            {
                if (list[i].Name == name && list[i] is CustomAdorner customAdorner)
                {
                    var element2 = customAdorner.GetElement();
                    AnimationHelper.Start(element2, TransitionType.ToBottom, completed: () =>
                    {
                        if (element2.Tag is Storyboard storyboard1)
                        {
                            storyboard1.Remove(element2);
                        }
                    });
                }
            }
        }
        /// <summary>
        /// 装饰器-自定义提示框-Hit
        /// <para>取父窗体</para>
        /// </summary>
        public static void Hit(DependencyObject parent, object msg, ColorType type = ColorType.Color, int? fontSize = null, Action completed = null)
        {
            Hit(parent, msg, 0, type, fontSize, completed);
        }
        /// <summary>
        /// 装饰器-自定义提示框-Hit
        /// <para>取父窗体</para>
        /// </summary>
        public static void Hit(DependencyObject parent, object msg, int time, ColorType type = ColorType.Color, int? fontSize = null, Action completed = null)
        {
            Invoke(() =>
            {
                if (!Parent(parent, out Window window)) return;
                if (window.Content is FrameworkElement element)
                {
                    var myAdornerLayer = ReloadAdorner(element);
                    if (myAdornerLayer == null) return;

                    var color = type.Color().ToAlpha(PConfig.Alpha);
                    var border = new Border
                    {
                        CornerRadius = new CornerRadius(3),
                        Background = color.ToBrush(),
                    };
                    var block = new TextBlock()
                    {
                        Text = msg.ToStrings(),
                        Padding = new Thickness(10),
                        TextWrapping = TextWrapping.Wrap,
                        TextAlignment = TextAlignment.Center,
                        Foreground = Colors.White.ToBrush(),
                        MinWidth = 200,
                        MaxWidth = 600
                    };
                    if (fontSize != null) block.FontSize = fontSize.Value;
                    border.Child = block;
                    if (time == 0) time = 3000;

                    ClearAdorner(myAdornerLayer, element, NameHit);
                    var hitAdorner = new CustomAdorner(element, border, storyboardFunc: () =>
                    {
                        var storyboard = HitStoryboard(border, color, time);
                        return storyboard;
                    }, completedFunc: completed)
                    { Name = NameHit };
                    lock (myAdornerLayer) myAdornerLayer.Add(hitAdorner);
                }
            });
        }
        /// <summary>
        /// 自定义提示框-Hit动画
        /// </summary>
        public static Storyboard HitStoryboard(FrameworkElement element, Color backColor, int time = 3000)
        {
            var storyboard = new Storyboard();

            var animInColor = new ColorAnimation(backColor.ToAlpha(0), backColor, new Duration(TimeSpan.FromMilliseconds(125)));
            var propertyChain = new DependencyProperty[] { Border.BackgroundProperty, SolidColorBrush.ColorProperty };
            Storyboard.SetTargetProperty(animInColor, new PropertyPath("(0).(1)", propertyChain));
            storyboard.Children.Add(animInColor);

            //放大
            var scale = new ScaleTransform
            {
                CenterX = element.ActualWidth / 2,
                CenterY = element.ActualHeight / 2,
            };
            element.RenderTransform = scale;
            var animInX = new DoubleAnimation(0.1, 1, new Duration(TimeSpan.FromMilliseconds(125)))
            {
                AccelerationRatio = 0.1,
                DecelerationRatio = 0.9
            };
            //var animInY = new DoubleAnimation(0.8, 1, new Duration(TimeSpan.FromMilliseconds(100)));
            var propertyX = new PropertyPath("(0).(1)", new DependencyProperty[] { FrameworkElement.RenderTransformProperty, ScaleTransform.ScaleXProperty });
            //var propertyY = new PropertyPath("(0).(1)", new DependencyProperty[] { FrameworkElement.RenderTransformProperty, ScaleTransform.ScaleYProperty });
            Storyboard.SetTargetProperty(animInX, propertyX);
            //Storyboard.SetTargetProperty(animInY, propertyY);
            storyboard.Children.Add(animInX);
            //storyboard.Children.Add(animInY);

            var animTime = AnimTime(Math.Max(element.ActualWidth, element.ActualHeight));
            var animColor = new ColorAnimation(backColor, backColor.ToAlpha(0), new Duration(TimeSpan.FromMilliseconds(animTime)))
            {
                BeginTime = TimeSpan.FromMilliseconds(time + 125)
            };
            Storyboard.SetTargetProperty(animColor, new PropertyPath("(0).(1)", propertyChain));
            storyboard.Children.Add(animColor);

            return storyboard;
        }

        #endregion

        #region 装饰器-Window忙碌提示
        /// <summary>
        /// 模式显示Window忙提示框，执行完成后关闭
        /// </summary>
        public static Task ProgressAsync(FrameworkElement element, Action action, Action success = null,
            Action<Exception> error = null, Action completed = null, bool iProgressBar = false, bool iProgressRound = true, int? fontSize = null,
            HorizontalAlignment? alignment = HorizontalAlignment.Center, int? width = null)
        {
            return ProgressAsync(element, null, adorner => action?.Invoke(), success, error, completed, iProgressBar, iProgressRound, fontSize, alignment, width);
        }
        /// <summary>
        /// 模式显示Window忙提示框，执行完成后关闭
        /// </summary>
        public static Task ProgressAsync(FrameworkElement element, Action<CustomAdorner> action, Action success = null,
            Action<Exception> error = null, Action completed = null, bool iProgressBar = false, bool iProgressRound = true, int? fontSize = null,
            HorizontalAlignment? alignment = HorizontalAlignment.Center, int? width = null)
        {
            return ProgressAsync(element, null, action, success, error, completed, iProgressBar, iProgressRound, fontSize, alignment, width);
        }
        /// <summary>
        /// 模式显示Window忙提示框，执行完成后关闭
        /// </summary>
        public static Task ProgressAsync(FrameworkElement element, object msg, Action<CustomAdorner> action, Action success = null,
            Action<Exception> error = null, Action completed = null, bool iProgressBar = false, bool iProgressRound = true, int? fontSize = null,
            HorizontalAlignment? alignment = HorizontalAlignment.Center, int? width = null)
        {
            //原实现把整个流程包在 Invoke(Func<Task>) 里：Invoke 捕获异常后 return default，
            //即返回 null Task，await 调用方必 NRE，且失败原因被吞掉
            Exception invokeError = null;
            var progress = Invoke(() => ProgressAdorner(element, msg, iProgressBar, iProgressRound, fontSize, alignment, width), ex => invokeError = ex);
            if (progress == null)
            {
                var ex = invokeError ?? (Exception)new WarningException("Decorator not found on control");
                InvokeError(error, ex);
                completed?.Invoke();
                //保证契约：任何情况下都不返回 null Task
                return Task.FromException(ex);
            }
            return Task.Run(() =>
            {
                try
                {
                    action.Invoke(progress);
                    if (success != null)
                    {
                        BeginInvoke(() =>
                        {
                            success.Invoke();
                        }, ex => InvokeError(error, ex));
                    }
                }
                catch (Exception ex)
                {
                    BeginInvoke(() =>
                    {
                        if (error != null)
                        {
                            error.Invoke(ex);
                        }
                        else
                        {
                            ex.Log();
                            Show(element, ex.Message(), LevelType.Error);
                        }
                    });
                }
                finally
                {
                    ProgressClose(progress);
                    if (completed != null)
                    {
                        BeginInvoke(() => completed.Invoke(), ex => InvokeError(error, ex));
                    }
                }
            });
        }
        private static void InvokeError(Action<Exception> error, Exception ex)
        {
            if (error != null) BeginInvoke(() => error.Invoke(ex));
            else ex.Log();
        }
        /// <summary>
        /// 装饰器-同步显示Window进度条
        /// <para>当前控件</para>
        /// </summary>
        public static CustomAdorner ProgressAdorner(FrameworkElement element, object msg = null, bool iProgressBar = false,
            bool iProgressRound = true, int? fontSize = null, HorizontalAlignment? alignment = HorizontalAlignment.Center, int? width = null)
        {
            if (element != null)
            {
                if (element is Window window && window.Content is FrameworkElement temp) element = temp;
                var myAdornerLayer = ReloadAdorner(element);
                if (myAdornerLayer == null) return null;

                var border = new Border
                {
                    CornerRadius = new CornerRadius(3),
                    BorderBrush = Colors.LightGray.ToBrush(),
                    BorderThickness = new Thickness(1),
                    Background = Colors.White.ToAlpha(PConfig.Alpha).ToBrush(),
                    Width = width ?? 350,
                };
                Panel panel = new DockPanel();
                if (!iProgressRound) panel = new Grid();
                border.Child = panel;
                {
                    var tbProgress = new TextBlock()
                    {
                        Text = msg == null ? PConfig.Loading : msg.ToStrings(),
                        Foreground = Colors.Black.ToBrush(),
                        Padding = new Thickness(15),
                        HorizontalAlignment = alignment ?? HorizontalAlignment.Center,
                        TextTrimming = TextTrimming.WordEllipsis,
                    };
                    if (fontSize != null) tbProgress.FontSize = fontSize.Value;
                    DockPanel.SetDock(tbProgress, Dock.Bottom);
                    panel.Children.Add(tbProgress);
                }
                if (iProgressRound)
                {
                    var progressBar = new ProgressBarEXT
                    {
                        IText = false,
                        Margin = new Thickness(0),
                        Radius = new CornerRadius(0),
                        ForegroundColorLinear = new ColorLinear(PConfig.Color, PConfig.Color),
                        Height = 1,
                    };
                    DockPanel.SetDock(progressBar, Dock.Bottom);
                    panel.Children.Add(progressBar);
                }
                else if (iProgressBar)
                {
                    border.MinWidth = 0;
                    panel.Children.Add(new ProgressRound
                    {
                        IText = false,
                        Margin = new Thickness(20),
                        Width = 150,
                        BorderThickness = new Thickness(1),
                    });
                }
                if (iProgressRound)
                {
                    panel.Children.Add(new ProgressAnimation
                    {
                        Margin = new Thickness(30),
                        Width = 120,
                        Height = 120,
                    });
                }
                var progressAdorner = new CustomAdorner(element, border, Colors.Black.ToAlpha(0));
                lock (myAdornerLayer) myAdornerLayer.Add(progressAdorner);
                progressAdorner.Tag = myAdornerLayer;
                return progressAdorner;
            }
            return null;
        }
        /// <summary>
        /// 装饰器-关闭Window进度条
        /// </summary>
        public static void ProgressClose(CustomAdorner progress)
        {
            if (progress == null) return;
            BeginInvoke(() =>
            {
                if (progress.Tag is AdornerLayer adorner)
                {
                    adorner.Remove(progress);
                    progress.Tag = null;
                }
            });
        }
        /// <summary>
        /// 重复一次获取装饰器
        /// </summary>
        internal static AdornerLayer ReloadAdorner(UIElement element, int count = 1)
        {
            var myAdornerLayer = AdornerLayer.GetAdornerLayer(element);
            while (myAdornerLayer == null && count > 0)
            {
                DoEvents();
                myAdornerLayer = AdornerLayer.GetAdornerLayer(element);
                count--;
            }
            return myAdornerLayer;
        }

        #endregion
    }
}
