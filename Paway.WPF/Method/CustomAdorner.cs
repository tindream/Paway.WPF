using Paway.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace Paway.WPF
{
    /// <summary>
    /// 自定义动画装饰器
    /// </summary>
    public class CustomAdorner : Adorner
    {
        private readonly Canvas canvas;
        /// <summary>
        /// 自定义动画装饰器
        /// <para>hitTest=true 不路由事件（不穿透）</para>
        /// <para>hitTest=false 路由事件（穿透）</para>
        /// </summary>
        public CustomAdorner(FrameworkElement adornedElement, FrameworkElement element = null, Color? color = null, Func<double> xFunc = null, Func<double> yFunc = null, Func<Storyboard> storyboardFunc = null, Action completedFunc = null, bool? hitTest = null) : base(adornedElement)
        {
            //true:不路由事件（不穿透）
            //false:路由事件（穿透）
            if (hitTest == null) hitTest = element != null && storyboardFunc == null;
            IsHitTestVisible = hitTest.Value;
            canvas = new Canvas() { ClipToBounds = true };
            if (color != null) canvas.Background = color.Value.ToBrush();
            //添加到可视化树中
            var visCollec = new VisualCollection(this)
            {
                canvas
            };

            if (element == null) return;
            canvas.Children.Add(element);
            this.Loaded += (sender, e) =>
            {
                Canvas.SetLeft(element, xFunc != null ? xFunc() : (canvas.ActualWidth - element.ActualWidth) / 2);
                Canvas.SetTop(element, yFunc != null ? yFunc() : (canvas.ActualHeight - element.ActualHeight) / 2);
            };
            element.Loaded += (sender, e) =>
            {
                //Loaded 会在每次重新挂回可视树时再次触发；置顶重排会把 Adorner 移除再加回，
                //若不加守卫，动画会整体重播，且旧时钟被替换后不再触发 Completed，导致通知框永久残留
                if (storyboardFunc == null || this.animationStarted) return;
                this.animationStarted = true;
                var storyboard = storyboardFunc();
                storyboard.CurrentTimeInvalidated += (sender2, e2) =>
                {
                    Canvas.SetLeft(element, xFunc != null ? xFunc() : (canvas.ActualWidth - element.ActualWidth) / 2);
                    Canvas.SetTop(element, yFunc != null ? yFunc() : (canvas.ActualHeight - element.ActualHeight) / 2);
                };
                storyboard.Completed += (sender2, e2) =>
                {
                    completedFunc?.Invoke();
                    //可控动画(Begin(element,true))完成后时钟仍被计时器持有，不清除会随每次弹框累积（时钟与目标控件无法回收）
                    storyboard.Remove(element);
                    var myAdornerLayer = PMethod.ReloadAdorner(adornedElement);
                    myAdornerLayer?.Remove(this);
                };
                storyboard.Begin(element, true);
            };
        }

        /// <summary>
        /// 入场动画是否已启动，保证只启动一次
        /// </summary>
        private bool animationStarted;

        #region 对外提供接口
        /// <summary>
        /// 置顶
        /// </summary>
        public bool ITop { get; set; }
        /// <summary>
        /// 获取画板
        /// </summary>
        public Canvas GetCanvas()
        {
            return canvas;
        }
        /// <summary>
        /// 获取画板下的第一个控件(主控件)
        /// </summary>
        public FrameworkElement GetElement()
        {
            if (canvas.Children.Count > 0 && canvas.Children[0] is FrameworkElement element) return element;
            return null;
        }
        /// <summary>
        /// 装饰器-Window进度条提示信息
        /// </summary>
        public void Text(object msg = null, Action<TextBlock> action = null)
        {
            if (canvas != null)
            {
                this.BeginInvoke(() =>
                {
                    if (canvas.Child(out TextBlock textBlock))
                    {
                        if (action != null) action(textBlock);
                        else textBlock.Text = msg == null ? PConfig.Loading : msg.ToStrings();
                    }
                });
            }
        }
        /// <summary>
        /// 装饰器-Window进度条进度
        /// </summary>
        public void Progress(double value, Action<ProgressBar> action = null)
        {
            if (canvas != null)
            {
                this.BeginInvoke(() =>
                {
                    if (canvas.Child(out ProgressBarEXT progressBar))
                    {
                        if (action != null) action(progressBar);
                        else progressBar.AnimationValue = value;
                    }
                    else if (canvas.Child(out ProgressRound progressRound))
                    {
                        if (action != null) action(progressRound);
                        else progressRound.AnimationValue = value;
                    }
                });
            }
        }

        #endregion

        /// <summary>
        /// 指定子元素
        /// </summary>
        protected override Visual GetVisualChild(int index)
        {
            return canvas;
        }
        /// <summary>
        /// 获取此元素内可视子元素的数目
        /// </summary>
        protected override int VisualChildrenCount { get { return 1; } }
        /// <summary>
        /// 为控件指定位置和大小 
        /// </summary>
        protected override Size ArrangeOverride(Size finalSize)
        {
            canvas?.Arrange(new Rect(finalSize));
            return base.ArrangeOverride(finalSize);
        }
    }
}
