using Paway.Helper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;

namespace Paway.WPF
{
    /// <summary>
    /// 绑定自定义虚拟键盘
    /// </summary>
    public class KeyboardMonitor
    {
        private CustomAdorner keyboardAdorner;
        private Window keyboardWindow;
        /// <summary>打开键盘时记录的宿主窗体：元素卸载后 element.Parent 已经取不到窗体，关闭时必须用这个</summary>
        private Window keyboardOwner;
        private Rect boxRect;
        private Rect keyboardRect;
        private readonly FrameworkElement element;
        private readonly KeyboardType Keyboard;

        /// <summary>
        /// 绑定自定义虚拟键盘
        /// </summary>
        public KeyboardMonitor(FrameworkElement element, KeyboardType type = KeyboardType.All)
        {
            element.PreviewMouseDown -= Element_PreviewMouseDown;
            element.PreviewMouseDown += Element_PreviewMouseDown;
            element.GotFocus -= Element_GotFocus;
            element.GotFocus += Element_GotFocus;
            element.LostFocus -= Element_LostFocus;
            element.LostFocus += Element_LostFocus;
            element.Unloaded -= Element_Unloaded;
            element.Unloaded += Element_Unloaded;
            this.element = element;
            this.Keyboard = type;
        }
        /// <summary>
        /// 鼠标点击时自动打开虚拟键盘
        /// </summary>
        private void Element_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            this.OpenKeyboard(e.ClickCount);
        }
        /// <summary>
        /// 获取焦点时自动打开虚拟键盘
        /// </summary>
        private void Element_GotFocus(object sender, RoutedEventArgs e)
        {
            this.OpenKeyboard(0);
        }
        private void OpenKeyboard(int clickCount)
        {
            if (!element.IsLoaded || !element.IsEnabled) return;
            if (PConfig.Keyboard == EnableType.None) return;
            if (keyboardAdorner != null || keyboardWindow != null)
            {
                if (clickCount == 2) this.CloseKeyboard(this, new RoutedEventArgs());
                return;
            }
            var keyboardType = Keyboard;
            if (element is TextBoxEXT textBoxEXT)
            {
                keyboardType = textBoxEXT.Keyboard;
                if (textBoxEXT.IsReadOnly) return;
            }
            else if (element is TextBoxNumeric textBoxNumeric)
            {
                keyboardType = textBoxNumeric.Keyboard;
                if (textBoxNumeric.IsReadOnly) return;
            }
            else if (element is PasswordBox passwordBox)
            {
                keyboardType = PasswordBoxEXT.GetKeyboard(passwordBox);
            }
            if (keyboardType == KeyboardType.None) return;

            if (element.Parent(out Window owner) && owner.Content is FrameworkElement content)
            {
                this.keyboardOwner = owner;
                if (keyboardType == KeyboardType.Auto && element is TextBoxBase)
                {
                    Binding binding = BindingOperations.GetBinding(element, TextBox.TextProperty);
                    if (binding != null && element.DataContext != null)
                    {
                        var property = element.DataContext.Property(binding.Path.Path);
                        if (property != null && property.PropertyType == typeof(string)) keyboardType = KeyboardType.All;
                        else keyboardType = KeyboardType.Num;
                    }
                    else keyboardType = KeyboardType.All;
                }
                //先退订：装饰层创建失败时 CloseKeyboard 不会走到退订，重复打开会叠加同名处理器
                owner.PreviewMouseLeftButtonDown -= Owner_PreviewMouseLeftButtonDown;
                owner.PreviewMouseLeftButtonDown += Owner_PreviewMouseLeftButtonDown;
                FrameworkElement keyboardElement = null;
                var iKeyboardWindow = true;
                switch (keyboardType)
                {
                    case KeyboardType.Num:
                        switch (PConfig.KeyboardMode)
                        {
                            case KeyboardMode.Auto: iKeyboardWindow = owner.Handle() != Application.Current.MainWindow.Handle(); break;
                            case KeyboardMode.Adorner: iKeyboardWindow = false; break;
                            case KeyboardMode.Window: iKeyboardWindow = true; break;
                        }
                        if (iKeyboardWindow)
                        {
                            var keyboardNum = new KeyboardNumWindow(element); keyboardWindow = keyboardNum; keyboardNum.CloseEvent += CloseKeyboard;
                        }
                        else
                        {
                            var keyboardNum = new KeyboardNum(); keyboardElement = keyboardNum; keyboardNum.CloseEvent += CloseKeyboard;
                        }
                        break;
                    default:
                    case KeyboardType.All:
                        switch (PConfig.KeyboardMode)
                        {
                            case KeyboardMode.Auto: iKeyboardWindow = owner.Handle() != Application.Current.MainWindow.Handle(); break;
                            case KeyboardMode.Adorner: iKeyboardWindow = false; break;
                            case KeyboardMode.Window: iKeyboardWindow = true; break;
                        }
                        if (iKeyboardWindow)
                        {
                            var keyboardAll = new KeyboardAllWindow(element, false, keyboardType == KeyboardType.All_Num); keyboardWindow = keyboardAll; keyboardAll.CloseEvent += CloseKeyboard;
                        }
                        else
                        {
                            var keyboardAll = new KeyboardAll().IKeyboardNum(keyboardType == KeyboardType.All_Num); keyboardElement = keyboardAll; keyboardAll.CloseEvent += CloseKeyboard;
                        }
                        break;
                }
                Point point;
                if (iKeyboardWindow)
                {
                    point = element.TransformToAncestor(owner).Transform(new Point(0, 0));
                }
                else if (element.Parent(out Adorner adorner))
                {
                    point = element.TransformToAncestor(adorner).Transform(new Point(0, 0));
                }
                else
                {
                    point = element.TransformToAncestor(content).Transform(new Point(0, 0));
                }
                var ownerPoint = element.TransformToAncestor(owner).Transform(new Point(0, 0));
                this.boxRect = new Rect(ownerPoint.X, ownerPoint.Y, element.ActualWidth, element.ActualHeight);
                if (keyboardElement != null) keyboardAdorner = PMethod.CustomAdorner(owner, keyboardElement, true, false);
                if (keyboardAdorner != null)
                {
                    var x = point.X;
                    if (content.ActualWidth < keyboardElement.Width + x)
                    {
                        x = content.ActualWidth - keyboardElement.Width;
                    }
                    if (x < 0) x = 0;
                    var y = point.Y + element.ActualHeight + 1;
                    if (content.ActualHeight < keyboardElement.Height + y)
                    {
                        //下方空间不足，改到输入框上方；输入框本身靠下时上方也放不下，会算出负的顶边把键盘顶出可见区
                        y = point.Y - keyboardElement.Height - 1;
                        if (y < 0) y = 0;
                    }
                    Canvas.SetLeft(keyboardElement, x);
                    Canvas.SetTop(keyboardElement, y);
                    var ownerPoint2 = content.TransformToAncestor(owner).Transform(new Point(x, y));
                    this.keyboardRect = new Rect(ownerPoint2.X, ownerPoint2.Y, keyboardElement.Width, keyboardElement.Height);
                }
                if (keyboardWindow != null)
                {
                    if (owner.WindowState != WindowState.Maximized) point = new Point(point.X + owner.Left, point.Y + owner.Top);
                    var hwnd = owner.Handle();
                    var current = System.Windows.Forms.Screen.FromHandle(hwnd);
                    var top = !(owner is WindowEXT) && owner.WindowStyle != System.Windows.WindowStyle.None ? 30 : 0;

                    var x = point.X;
                    if (current.WorkingArea.Width < keyboardWindow.Width + x)
                    {
                        x = current.WorkingArea.Width - keyboardWindow.Width;
                    }
                    if (x < 0) x = 0;
                    var y = point.Y + element.ActualHeight + top + 1;
                    if (current.WorkingArea.Height < keyboardWindow.Height + y)
                    {
                        //同上：改为上方显示时可能越过屏幕顶边，钳制到工作区顶部
                        y = point.Y + top - keyboardWindow.Height - 1;
                        if (y < current.WorkingArea.Top) y = current.WorkingArea.Top;
                    }
                    keyboardWindow.Left = x;
                    keyboardWindow.Top = y;
                    keyboardWindow.Show();
                    var ownerPoint2 = content.TransformToAncestor(owner).Transform(new Point(x, y));
                    this.keyboardRect = new Rect(ownerPoint2.X, ownerPoint2.Y, keyboardWindow.Width, keyboardWindow.Height);
                }
            }
        }

        /// <summary>
        /// 失去焦点时自动关闭虚拟键盘
        /// </summary>
        private void Element_LostFocus(object sender, RoutedEventArgs e)
        {
            this.CloseKeyboard(sender, e);
        }
        /// <summary>
        /// 元素从可视树卸载（切页/关闭）时关闭键盘
        /// <para>卸载时不会再触发可用的 LostFocus，键盘装饰器会一直留在窗体上盖住新页面</para>
        /// </summary>
        private void Element_Unloaded(object sender, RoutedEventArgs e)
        {
            this.CloseKeyboard(sender, e);
        }
        private void Owner_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is IInputElement element)
            {
                var point = e.GetPosition(element);
                if (!boxRect.Contains(point) && !keyboardRect.Contains(point))
                {
                    this.CloseKeyboard(sender, e);
                }
            }
        }
        private void CloseKeyboard(object sender, RoutedEventArgs e)
        {
            //元素卸载（切页）后 element.Parent 已取不到窗体，用打开时记录的宿主
            var owner = this.keyboardOwner;
            if (keyboardAdorner != null && owner != null && owner.Content is FrameworkElement content)
            {
                owner.PreviewMouseLeftButtonDown -= Owner_PreviewMouseLeftButtonDown;
                var myAdornerLayer = PMethod.ReloadAdorner(content);
                if (myAdornerLayer == null) return;

                lock (myAdornerLayer) myAdornerLayer.Remove(keyboardAdorner);
                keyboardAdorner = null;
                KeyboardHelper.StopHook();
            }
            if (keyboardWindow != null && owner != null)
            {
                owner.PreviewMouseLeftButtonDown -= Owner_PreviewMouseLeftButtonDown;
                keyboardWindow.Close();
                keyboardWindow = null;
                KeyboardHelper.StopHook();
            }
            if (keyboardAdorner == null && keyboardWindow == null) this.keyboardOwner = null;
        }
    }
}
