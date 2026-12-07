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
    /// TestSlider.xaml 的交互逻辑
    /// </summary>
    public partial class TestSlider : Page
    {
        public TestSlider()
        {
            InitializeComponent();
        }
        private void Animate_Click(object sender, RoutedEventArgs e)
        {
            //改绑定源，AnimationValue 收到变更后由控件做过渡动画
            ViewModelLocator.Default.TestSlider.Value = 80;
        }
        private void AnimateBack_Click(object sender, RoutedEventArgs e)
        {
            //与"动画到 80"交替点击即可反复演示；同一个目标值连点在滑块已在目标位时是空操作
            ViewModelLocator.Default.TestSlider.Value = 20;
        }
    }
}
