using Paway.Helper;
using Paway.WPF;
using System;
using System.Windows;
using System.Windows.Controls;

namespace Paway.Test
{
    /// <summary>
    /// TestExpander.xaml 的交互逻辑
    /// </summary>
    public partial class TestExpander : Page
    {
        private bool moveResizer = true;
        private System.Windows.Threading.DispatcherTimer readTimer;

        public TestExpander()
        {
            InitializeComponent();
            //Loaded 时模板还没走完一遍布局，同步读到的尺寸是中间值
            this.Loaded += (s, e) => ReadDeferred();
        }

        private ExpanderEXT[] All => new[] { this.expDown, this.expRight, this.expUp, this.expLeft };

        private void Read()
        {
            var text = "";
            foreach (var exp in All)
                text += exp.Name + "：" + (exp.IsExpanded ? "展开 " : "折叠 ") +
                        exp.ActualWidth.ToString("0") + "×" + exp.ActualHeight.ToString("0") + "　";
            this.stateText.Text = text;
        }

        private void ExpandAll_Click(object sender, RoutedEventArgs e)
        {
            foreach (var exp in All) exp.IsExpanded = true;
            ReadDeferred();
        }
        private void CollapseAll_Click(object sender, RoutedEventArgs e)
        {
            foreach (var exp in All) exp.IsExpanded = false;
            ReadDeferred();
        }
        private void ToggleResizer_Click(object sender, RoutedEventArgs e)
        {
            this.moveResizer = !this.moveResizer;
            foreach (var exp in All) exp.MoveResizer = this.moveResizer;
            this.resizerBtn.Content = "MoveResizer：" + (this.moveResizer ? "是" : "否");
            ReadDeferred();
        }
        private void Read_Click(object sender, RoutedEventArgs e)
        {
            ReadDeferred();
        }
        private void Expander_Resize(object sender, EventArgs e)
        {
            //拖动边缘调整大小完成后触发，尺寸在下一个布局周期才是最终值
            ReadDeferred();
        }
        /// <summary>
        /// 展开/折叠模板动画的 KeyTime 是 0:0:0.2，且 IsExpanded 只是改属性：
        /// 同步读 ActualWidth/Height 会拿到上一次或动画中间的值（折叠后还显示 200×73），
        /// 所以等动画结束后再读
        /// </summary>
        private void ReadDeferred()
        {
            if (this.readTimer == null)
            {
                this.readTimer = new System.Windows.Threading.DispatcherTimer(
                    TimeSpan.FromMilliseconds(260), System.Windows.Threading.DispatcherPriority.Background,
                    (s, e) => { this.readTimer.Stop(); Read(); }, this.Dispatcher);
            }
            this.readTimer.Stop();
            this.readTimer.Start();
        }
    }
}
