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
    /// TestPathPage.xaml 的交互逻辑
    /// </summary>
    public partial class TestPathPage : Page
    {
        Path pathRed, pathBlue;
        public TestPathPage()
        {
            InitializeComponent();
        }
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            //实测：同一个 Page 实例重复装入 Frame、切页再回来时，OnApplyTemplate 只触发一次，
            //重入只走 Loaded；保留判空是为模板真被替换（换皮肤/显式换 Template）时，
            //不会把已切换成 pathRed 的 Content 误当作 pathBlue，导致两个字段指向同一实例
            if (this.pathBlue != null) return;
            this.pathBlue = transition.Content as Path;
            this.pathRed = new Path
            {
                Style = this.FindResource("PathRound") as Style,
                Fill = new SolidColorBrush(Colors.Red),
                Width = 28,
            };
        }
        private void ButtonEXT_Click(object sender, RoutedEventArgs e)
        {
            var type = (TransitionType)Method.Random((int)TransitionType.Left, (int)TransitionType.Bottom + 1);
            transition.TransitionType = type;
            if (transition.Content != pathBlue) transition.Content = this.pathBlue;
            else transition.Content = this.pathRed;
        }
    }
}
