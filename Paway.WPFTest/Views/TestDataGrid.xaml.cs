using CommunityToolkit.Mvvm.Messaging;
using Paway.Helper;
using Paway.WPF;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Paway.Test
{
    /// <summary>
    /// TestDataGrid.xaml 的交互逻辑
    /// </summary>
    public partial class TestDataGrid : Page
    {
        private DispatcherTimer refreshTimer;

        /// <summary>
        /// 合并行测试
        /// </summary>
        public TestDataGrid()
        {
            InitializeComponent();
            //列不在可视树里，拿不到继承的 DataContext；ProxyElement 是列的绑定源，这里显式接上模型，
            //否则 IsSelected 列的 Visibility 只会在 DataContext 为空时算一次，永远是折叠
            if (this.Resources["ProxyElement"] is FrameworkElement proxy) proxy.DataContext = this.DataContext;
            this.Loaded += (s, e) =>
            {
                this.refreshTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(200) };
                this.refreshTimer.Tick += (s2, e2) => Read();
                this.refreshTimer.Start();
                if (this.Resources["ProxyElement"] is FrameworkElement proxy2 && proxy2.DataContext == null)
                    proxy2.DataContext = this.DataContext;
                Read();
            };
            this.Unloaded += (s, e) => this.refreshTimer?.Stop();
        }
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            WeakReferenceMessenger.Default.Send(new TestDataGridLoadMessage() { Obj = Root });
        }
        private TestDataGridModel Model => this.DataContext as TestDataGridModel;

        private void Read()
        {
            var model = Model;
            if (model == null) return;
            var page = this.dataPager.PageIndex + 1;
            this.stateText.Text = "第 " + page + "/" + this.dataPager.PageCount + " 页　共 " + this.dataPager.ItemCount +
                                  " 条　页大小 " + this.dataPager.PageSize +
                                  "　IValue " + model.IValue + "　全选 " + (model.IsSelected ? "是" : "否") +
                                  "　排序 " + (this.datagrid1.Columns.Count > 0 && this.datagrid1.Columns[0].SortDirection != null
                                      ? this.datagrid1.Columns[0].SortDirection.ToString()
                                      : "无");
        }

        private void PageSize2_Click(object sender, RoutedEventArgs e) { this.dataPager.PageSize = 2; Read(); }
        private void PageSize5_Click(object sender, RoutedEventArgs e) { this.dataPager.PageSize = 5; Read(); }
        private void PageSize10_Click(object sender, RoutedEventArgs e) { this.dataPager.PageSize = 10; Read(); }

        private void First_Click(object sender, RoutedEventArgs e) { this.dataPager.PageIndex = 0; Read(); }
        private void Prev_Click(object sender, RoutedEventArgs e)
        {
            if (this.dataPager.PageIndex > 0) this.dataPager.PageIndex--;
            Read();
        }
        private void Next_Click(object sender, RoutedEventArgs e)
        {
            if (this.dataPager.PageIndex < this.dataPager.PageCount - 1) this.dataPager.PageIndex++;
            Read();
        }
        private void Last_Click(object sender, RoutedEventArgs e)
        {
            this.dataPager.PageIndex = Math.Max(0, this.dataPager.PageCount - 1);
            Read();
        }

        private void ToggleColumn_Click(object sender, RoutedEventArgs e)
        {
            var column = this.datagrid1.Columns.FirstOrDefault(c => c.Header?.ToString() == "IsSelected");
            if (column == null) return;
            column.Visibility = column.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
            this.colBtn.Content = "选择列：" + (column.Visibility == Visibility.Visible ? "显示" : "隐藏");
        }

        private void HeaderCheck_Click(object sender, RoutedEventArgs e)
        {
            //表头勾选联动到所有行
            if (Model == null) return;
            var selected = Model.IsSelected;
            foreach (var info in Model.GridList) info.IsSelected = selected;
            Read();
        }

        private void SelectAll_Click(object sender, RoutedEventArgs e)
        {
            if (Model != null) Model.IsSelected = !Model.IsSelected;
            Read();
        }
        private void Read_Click(object sender, RoutedEventArgs e)
        {
            Read();
        }
    }
}
