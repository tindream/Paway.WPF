using Paway.Helper;
using Paway.WPF;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Paway.Test
{
    /// <summary>
    /// TestListView.xaml 的交互逻辑
    /// </summary>
    public partial class TestListView : Page
    {
        private bool extended;
        private bool light = true;
        private bool oneColumn = true;
        private int added;

        public TestListView()
        {
            InitializeComponent();
            this.Loaded += (s, e) => Read();
        }

        private void Read()
        {
            if (this.listPlain == null || this.stateText == null) return;   //项初始化时 SelectionChanged 可能早于字段赋值
            var list = this.listPlain;
            var selected = list.SelectedItems.Cast<object>().Select(i => (i as ListBoxItemEXT)?.Text ?? i.ToString());
            var names = string.Join("、", selected);
            this.stateText.Text = "右侧选中：" + list.SelectedItems.Count + " 项" + (names == "" ? "" : "（" + names + "）") +
                                  "　模式：" + (this.extended ? "多选" : "单选") +
                                  "　IsLight：" + (this.light ? "是" : "否") +
                                  "　列宽：" + (this.oneColumn ? "OneColumn" : "CustomRow") +
                                  "　项数：" + list.Items.Count;
        }
        private void List_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Read();
        }

        private void ToggleMode_Click(object sender, RoutedEventArgs e)
        {
            this.extended = !this.extended;
            var mode = this.extended ? SelectionMode.Extended : SelectionMode.Single;
            this.listColor.SelectionMode = mode;
            this.listPlain.SelectionMode = mode;
            this.modeBtn.Content = "选择模式：" + (this.extended ? "多选" : "单选");
            Read();
        }
        private void SelectFirst_Click(object sender, RoutedEventArgs e)
        {
            if (this.listPlain.Items.Count > 0) this.listPlain.SelectedIndex = 0;
            Read();
        }
        private void ClearSelect_Click(object sender, RoutedEventArgs e)
        {
            this.listPlain.SelectedItems.Clear();
            Read();
        }
        private void AddItem_Click(object sender, RoutedEventArgs e)
        {
            added++;
            this.listPlain.Items.Add(new ListBoxItemEXT { Text = "新增项 " + added, Desc = "动态添加" });
            Read();
        }
        private void ToggleLight_Click(object sender, RoutedEventArgs e)
        {
            this.light = !this.light;
            this.listColor.IsLight = this.light;
            this.lightBtn.Content = "IsLight：" + (this.light ? "是" : "否");
            Read();
        }
        private void ToggleWidth_Click(object sender, RoutedEventArgs e)
        {
            this.oneColumn = !this.oneColumn;
            this.listPlain.ItemWidthType = this.oneColumn ? ItemWidthType.OneColumn : ItemWidthType.CustomRow;
            this.listPlain.Row = 2;
            this.widthBtn.Content = "列宽：" + (this.oneColumn ? "OneColumn" : "CustomRow");
            Read();
        }
        private void Read_Click(object sender, RoutedEventArgs e)
        {
            Read();
        }
    }
}
