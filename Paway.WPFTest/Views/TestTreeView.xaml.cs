using Paway.Helper;
using Paway.WPF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Paway.Test
{
    /// <summary>
    /// TestTreeView.xaml 的交互逻辑
    /// </summary>
    public partial class TestTreeView : Page
    {
        private bool userMode;
        private bool showCheck = true;

        public TestTreeView()
        {
            InitializeComponent();
            this.Loaded += (s, e) => { this.Dispatcher.BeginInvoke(new Action(Read)); };
        }
        private TestTreeViewModel Model => this.DataContext as TestTreeViewModel;

        private static void Walk(IEnumerable<TreeViewItemModel> items, Action<TreeViewItemModel> action)
        {
            foreach (var item in items)
            {
                action(item);
                Walk(item.Children.OfType<TreeViewItemModel>(), action);
            }
        }

        private void Read()
        {
            var model = Model;
            if (model == null) return;
            var total = 0;
            var check = 0;
            Walk(model.TreeList, item =>
            {
                total++;
                if (item.IsChecked == true) check++;
            });
            this.stateText.Text = "勾选：" + check + "　节点数：" + total + "　选中 Id：" + model.TreeId +
                                  "　勾选框：" + (this.showCheck ? "显示" : "隐藏") +
                                  "　UserMode：" + (this.userMode ? "是" : "否");
        }

        private void ToggleCheck_Click(object sender, RoutedEventArgs e)
        {
            this.showCheck = !this.showCheck;
            this.tree.ICheckBox = this.showCheck ? Visibility.Visible : Visibility.Collapsed;
            this.checkBtn.Content = "勾选框：" + (this.showCheck ? "显示" : "隐藏");
            Read();
        }
        private void ToggleUser_Click(object sender, RoutedEventArgs e)
        {
            this.userMode = !this.userMode;
            this.tree.UserMode = this.userMode;
            this.userBtn.Content = "UserMode：" + (this.userMode ? "是" : "否");
            Read();
        }

        private void SetExpanded(ItemsControl parent, bool expanded)
        {
            foreach (var item in parent.Items)
            {
                if (!(parent.ItemContainerGenerator.ContainerFromItem(item) is TreeViewItem container)) continue;
                container.IsExpanded = expanded;
                //子级容器只有展开后才会生成
                if (expanded) container.UpdateLayout();
                SetExpanded(container, expanded);
            }
        }
        private void ExpandAll_Click(object sender, RoutedEventArgs e)
        {
            SetExpanded(this.tree, true);
            Read();
        }
        private void CollapseAll_Click(object sender, RoutedEventArgs e)
        {
            SetExpanded(this.tree, false);
            Read();
        }

        private void CheckAll_Click(object sender, RoutedEventArgs e)
        {
            var model = Model;
            if (model == null) return;
            foreach (var item in model.TreeList) item.CheckedChild(true);
            Read();
        }
        private void ClearCheck_Click(object sender, RoutedEventArgs e)
        {
            var model = Model;
            if (model == null) return;
            Walk(model.TreeList, item => item.Checked(null));
            Read();
        }
        private void Read_Click(object sender, RoutedEventArgs e)
        {
            Read();
        }
    }
}
