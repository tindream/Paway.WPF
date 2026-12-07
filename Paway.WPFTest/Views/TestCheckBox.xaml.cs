using Paway.Helper;
using Paway.WPF;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Paway.Test
{
    /// <summary>
    /// TestCheckBox.xaml 的交互逻辑
    /// </summary>
    public partial class TestCheckBox : Page
    {
        private readonly Random random = new Random();

        public TestCheckBox()
        {
            InitializeComponent();
            this.Loaded += (s, e) => Read();
        }

        private WrapPanel[] Panels => new[] { this.panelA, this.panelB, this.panelC };

        private void Read()
        {
            //XAML 解析到第一个 IsChecked=True 时 Checked 会冒泡，此时 panelB/panelC/stateText 还没赋值
            if (this.panelA == null || this.panelB == null || this.panelC == null || this.stateText == null) return;
            var all = Panels.SelectMany(p => p.Children.OfType<CheckBox>()).ToList();
            var on = all.Count(c => c.IsChecked == true);
            var half = all.Count(c => c.IsChecked == null);
            this.stateText.Text = $"勾选：{on} / {all.Count}　半选：{half}　" +
                                  $"明细：{string.Join("、", all.Where(c => c.IsChecked == true).Select(c => c.Content))}";
        }
        private void Check_Changed(object sender, RoutedEventArgs e)
        {
            Read();
        }

        private void All_Click(object sender, RoutedEventArgs e)
        {
            foreach (var box in Panels.SelectMany(p => p.Children.OfType<CheckBox>()))
                if (box.IsEnabled) box.IsChecked = true;
            Read();
        }
        private void None_Click(object sender, RoutedEventArgs e)
        {
            foreach (var box in Panels.SelectMany(p => p.Children.OfType<CheckBox>()))
                if (box.IsEnabled) box.IsChecked = false;
            Read();
        }
        private void Random_Click(object sender, RoutedEventArgs e)
        {
            foreach (var box in Panels.SelectMany(p => p.Children.OfType<CheckBox>()))
                if (box.IsEnabled) box.IsChecked = random.Next(2) == 0;
            Read();
        }
        private void Indeterminate_Click(object sender, RoutedEventArgs e)
        {
            //三态项循环：null → true → false → null
            var box = this.panelA.Children.OfType<CheckBox>().FirstOrDefault(c => c.IsThreeState);
            if (box != null) box.IsChecked = box.IsChecked == null ? true : (box.IsChecked == true ? (bool?)false : null);
            Read();
        }
    }
}
