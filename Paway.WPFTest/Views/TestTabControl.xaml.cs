using Paway.Helper;
using Paway.WPF;
using System;
using System.Windows;
using System.Windows.Controls;

namespace Paway.Test
{
    /// <summary>
    /// TestTabControl.xaml 的交互逻辑
    /// </summary>
    public partial class TestTabControl : Page
    {
        private int added;

        public TestTabControl()
        {
            InitializeComponent();
            this.Loaded += (s, e) => Read();
        }

        private void Read()
        {
            if (this.tab == null || this.stateText == null) return;
            this.stateText.Text = "当前页：" + (this.tab.SelectedIndex + 1) + "/" + this.tab.Items.Count +
                                  "　MenuMode：" + (this.tab.MenuMode ? "是" : "否") +
                                  "　标题：" + (this.tab.SelectedItem as TabItem)?.Header;
        }

        private void Tab_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Read();
        }

        private void ToggleMenu_Click(object sender, RoutedEventArgs e)
        {
            this.tab.MenuMode = !this.tab.MenuMode;
            this.menuBtn.Content = "MenuMode：" + (this.tab.MenuMode ? "是" : "否");
            Read();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            added++;
            this.tab.Items.Add(new TabItem
            {
                Header = "新增 " + added,
                Cursor = System.Windows.Input.Cursors.Hand,
                Content = new TextBlock { Text = "动态页签 " + added, Margin = new Thickness(12) }
            });
            this.tab.SelectedIndex = this.tab.Items.Count - 1;
            Read();
        }

        private void Remove_Click(object sender, RoutedEventArgs e)
        {
            if (this.tab.Items.Count > 1) this.tab.Items.RemoveAt(this.tab.Items.Count - 1);
            Read();
        }

        private void Next_Click(object sender, RoutedEventArgs e)
        {
            this.tab.SelectedIndex = (this.tab.SelectedIndex + 1) % this.tab.Items.Count;
            Read();
        }

        private void Read_Click(object sender, RoutedEventArgs e)
        {
            Read();
        }
    }
}
