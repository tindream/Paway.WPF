using Paway.Helper;
using Paway.WPF;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Paway.Test
{
    /// <summary>
    /// TestRadio.xaml 的交互逻辑
    /// </summary>
    public partial class TestRadio : Page
    {
        private readonly Random random = new Random();

        public TestRadio()
        {
            InitializeComponent();
            this.Loaded += (s, e) => Read();
        }

        private static string Selected(WrapPanel panel)
        {
            var radio = panel.Children.OfType<RadioButton>().FirstOrDefault(r => r.IsChecked == true);
            return radio == null ? "（无）" : radio.Content?.ToString();
        }
        private void Read()
        {
            //XAML 解析到第一个 IsChecked=True 时 Checked 会冒泡，此时后面的面板/文本字段还没赋值
            if (this.groupA == null || this.groupB == null || this.groupC == null || this.groupD == null || this.stateText == null) return;
            this.stateText.Text = $"A：{Selected(this.groupA)}　B：{Selected(this.groupB)}\r\n" +
                                  $"C：{Selected(this.groupC)}　D：{Selected(this.groupD)}";
        }
        private void Radio_Changed(object sender, RoutedEventArgs e)
        {
            //分组内的选中变化由 ToggleButton.Checked 冒泡到面板
            Read();
        }

        private void Random_Click(object sender, RoutedEventArgs e)
        {
            foreach (var panel in new[] { this.groupA, this.groupB, this.groupC, this.groupD })
            {
                var list = panel.Children.OfType<RadioButton>().Where(r => r.IsEnabled).ToList();
                if (list.Count == 0) continue;
                list[random.Next(list.Count)].IsChecked = true;
            }
            Read();
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            foreach (var panel in new[] { this.groupA, this.groupB, this.groupC, this.groupD })
                foreach (var radio in panel.Children.OfType<RadioButton>()) radio.IsChecked = false;
            Read();
        }
    }
}
