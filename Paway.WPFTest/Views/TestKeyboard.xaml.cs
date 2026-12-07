using Paway.Helper;
using Paway.WPF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Paway.Test
{
    /// <summary>
    /// TestKeyboard.xaml 的交互逻辑
    /// </summary>
    public partial class TestKeyboard : Page
    {
        public TestKeyboard()
        {
            InitializeComponent();
        }
        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            //虚拟键盘默认关闭，进入本页时启用；主题窗口里也能切换
            Config.Keyboard = EnableType.Enable;
        }
        private void Adorner_Click(object sender, RoutedEventArgs e)
        {
            Config.KeyboardMode = KeyboardMode.Adorner;
            Method.Notice(this, "已切换到装饰器键盘");
        }
        private void Window_Click(object sender, RoutedEventArgs e)
        {
            Config.KeyboardMode = KeyboardMode.Window;
            Method.Notice(this, "已切换到窗体键盘");
        }
    }
}
