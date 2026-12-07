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
    /// TestListBox.xaml 的交互逻辑
    /// </summary>
    public partial class TestListBox : Page
    {
        public TestListBox()
        {
            InitializeComponent();
        }
        private void ScrollTop_Click(object sender, RoutedEventArgs e)
        {
            scroll.ScrollToTop();
        }
        private void ScrollEnd_Click(object sender, RoutedEventArgs e)
        {
            scroll.ScrollToEnd();
        }
        private void AutoScroll_Click(object sender, RoutedEventArgs e)
        {
            //平滑滚动到末尾，鼠标按下时自动暂停
            ScrollViewerBehavior.AutoScroll(scroll, 3, 0.2, false);
        }
    }
}
