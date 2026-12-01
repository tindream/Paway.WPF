using Paway.Helper;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media.TextFormatting;

namespace Paway.WPF
{
    /// <summary>
    /// ComboBox扩展搜索(DataGrid)
    /// </summary>
    public class ComboQuery : ComboBoxEXT
    {
        #region 扩展
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ColumnHeaderProperty =
            DependencyProperty.RegisterAttached(nameof(ColumnHeader), typeof(bool), typeof(ComboQuery), new PropertyMetadata(false));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ColumnWidthProperty =
            DependencyProperty.RegisterAttached(nameof(ColumnWidth), typeof(DataGridLength), typeof(ComboQuery), new PropertyMetadata(new DataGridLength(1, DataGridLengthUnitType.Star)));
        /// <summary>
        /// </summary>
        public static readonly new DependencyProperty SelectedValueProperty =
            DependencyProperty.RegisterAttached(nameof(SelectedValue), typeof(object), typeof(ComboQuery), new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedValueChanged));
        /// <summary>
        /// </summary>
        public static readonly new DependencyProperty SelectedItemProperty =
            DependencyProperty.RegisterAttached(nameof(SelectedItem), typeof(object), typeof(ComboQuery),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedItemChanged));

        /// <summary>
        /// 下拉列表是否显示列
        /// <para>默认值：false</para>
        /// </summary>
        [Category("扩展")]
        [Description("下拉列表是否显示列标题")]
        public bool ColumnHeader
        {
            get { return (bool)GetValue(ColumnHeaderProperty); }
            set { SetValue(ColumnHeaderProperty, value); }
        }
        /// <summary>
        /// 下拉列表列宽度
        /// <para>默认值：未设置</para>
        /// </summary>
        [Category("扩展")]
        [Description("下拉列表列宽度")]
        public DataGridLength ColumnWidth
        {
            get { return (DataGridLength)GetValue(ColumnWidthProperty); }
            set { SetValue(ColumnWidthProperty, value); }
        }
        /// <summary>
        /// 获取或设置的值 System.Windows.Controls.Primitives.Selector.SelectedItem, ，获得通过 System.Windows.Controls.Primitives.Selector.SelectedValuePath。
        /// <para>重写</para>
        /// </summary>
        public new object SelectedValue
        {
            get { return (object)GetValue(SelectedValueProperty); }
            set { SetValue(SelectedValueProperty, value); }
        }
        /// <summary>
        /// 获取或设置当前所选内容中的第一项或如果所选内容为空则返回 null
        /// <para>重写</para>
        /// </summary>
        public new object SelectedItem
        {
            get { return (object)GetValue(SelectedItemProperty); }
            set { SetValue(SelectedItemProperty, value); }
        }

        #endregion

        #region 事件
        /// <summary>
        /// DataGrid数据绑定刷新事件
        /// </summary>
        public event Action<DataGridEXT> RefreshEvent;
        /// <summary>
        /// 搜索过滤事件
        /// </summary>
        public event EventHandler<CustomFilterEventArgs> FilterEvent;

        #endregion

        /// <summary>
        /// </summary>
        public ComboQuery()
        {
            DefaultStyleKey = typeof(ComboQuery);
            //Window 生命周期长于本控件，订阅必须随 Unloaded 解绑，否则控件被移出可视树后无法回收
            Loaded += ComboQuery_Loaded;
            Unloaded += ComboQuery_Unloaded;
        }
        private static void OnSelectedItemChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ComboQuery view && e.NewValue != null)
            {
                //外部只赋 SelectedItem 时同步 SelectedValue 与显示文本，否则该属性写完没有任何效果
                view.SelectedValue = view.SelectedValuePath.IsEmpty() ? e.NewValue : e.NewValue.GetValue(view.SelectedValuePath);
                //SelectedValue 的回调会按路径重新 Find 并覆盖 SelectedItem，可能为 null，这里必须重读
                if (view.SelectedItem != null) view.InitText();
            }
        }
        private static void OnSelectedValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            if (d is ComboQuery view)
            {
                if (!view.SelectedValuePath.IsEmpty())
                {
                    //赋值会触发 OnSelectedItemChanged 同步文本，这里不再重复调用 InitText
                    view.SelectedItem = view.ItemsSource?.Find(view.SelectedValuePath, view.SelectedValue);
                }
                else if (view.SelectedItem != null)
                {
                    //未设 SelectedValuePath 时 SelectedItem 不变、回调不会触发，文本只能在这里刷新
                    view.InitText();
                }
            }
        }
        private void InitText()
        {
            this.last = this.DisplayMemberPath.IsEmpty() ? this.SelectedItem.ToString() : this.SelectedItem.GetValue(this.DisplayMemberPath).ToStrings();
            this.Text = this.last;
            if (this.List != null) this.ItemsSource = this.List;
        }

        #region 关联选择
        private DataGridEXT gridView;
        /// <summary>
        /// </summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            IsEditable = false;
            if (Template.FindName("PART_Popup", this) is Popup popup)
            {
                popup.Opened -= Popup_Opened;
                popup.Opened += Popup_Opened;
            }
            if (Template.FindName("PART_DataGrid", this) is DataGridEXT gridView)
            {
                this.gridView = gridView;
                if (!ColumnHeader) gridView.ColumnHeaderHeight = 0;
                gridView.RefreshEvent -= GridView_RefreshEvent;
                gridView.RefreshEvent += GridView_RefreshEvent;
                gridView.RowDoubleEvent -= GridView_RowDoubleEvent;
                gridView.RowDoubleEvent += GridView_RowDoubleEvent;
            }
            //Window.LocationChanged 的订阅改到 Loaded/Unloaded 中成对处理，这里不再重复订阅
            this.KeyUp -= ComboQuery_KeyUp;
            this.KeyUp += ComboQuery_KeyUp;
            if (this.ItemsSource != null && this.List == null)
            {
                this.List = this.ItemsSource.GenericType().GenericList();
                foreach (var item in this.ItemsSource) this.List.Add(item);
            }
        }
        private Window watchWindow;
        private void ComboQuery_Loaded(object sender, RoutedEventArgs e)
        {
            ReleaseWindow();
            if (this.Parent(out Window window))
            {
                this.watchWindow = window;
                window.LocationChanged += Window_LocationChanged;
            }
        }
        private void ComboQuery_Unloaded(object sender, RoutedEventArgs e)
        {
            ReleaseWindow();
        }
        private void ReleaseWindow()
        {
            if (this.watchWindow == null) return;
            this.watchWindow.LocationChanged -= Window_LocationChanged;
            this.watchWindow = null;
        }
        private void Window_LocationChanged(object sender, EventArgs e)
        {
            this.IsDropDownOpen = false;
        }
        private void TextBox_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            IsDropDownOpen = !IsDropDownOpen;
        }
        private void GridView_RowDoubleEvent(object arg1, SelectItemEventArgs arg2)
        {
            if (gridView.SelectedItem != null)
            {
                //SelectedItem 的 setter 会立刻同步 SelectedValue，必须先按旧值判断是否重复选中，
                //否则判定恒为 true；重复选中时 SelectedItem 不变、DP 回调不触发，需手动恢复显示文本
                var value = this.SelectedValuePath.IsEmpty() ? arg2.Item : arg2.Item.GetValue(this.SelectedValuePath);
                if (this.SelectedValue?.Equals(value) == true) this.InitText();
                this.SelectedItem = gridView.SelectedItem;
            }
            IsDropDownOpen = false;
            //自定义模板可能不含 PART_EditableTextBox
            textBox?.Focus();
        }
        private void Popup_Opened(object sender, EventArgs e)
        {
            //自定义模板可能不含 PART_DataGrid，此时 gridView 为 null
            if (gridView == null) return;
            var result = false;
            if (this.SelectedValuePath.IsEmpty())
            {
                result = gridView.Select(this.SelectedValue);
            }
            else
            {
                result = gridView.Select(this.SelectedValuePath, this.SelectedValue);
            }
            if (result) textBox?.Focus();
        }
        private void GridView_RefreshEvent(DataGridEXT obj)
        {
            RefreshEvent?.Invoke(obj);
        }

        #endregion

        #region 搜索
        private IList List;
        private string last;
        private void ComboQuery_KeyUp(object sender, KeyEventArgs e)
        {
            if (textBox == null) return;
            var text = textBox.Text;
            if (last == text) return;
            last = text;
            var index = textBox.SelectionStart;
            if (text.IsEmpty())
            {
                this.ItemsSource = this.List;
            }
            else
            {
                if (FilterEvent != null)
                {
                    var args = new CustomFilterEventArgs(text, e.RoutedEvent, gridView);
                    FilterEvent.Invoke(this, args);
                    if (args.List != null)
                    {
                        this.ItemsSource = args.List;
                    }
                }
                else if (this.List != null && gridView != null)
                {
                    //去掉 dynamic + PLINQ：每次按键都要经过 DLR 调用点与线程池调度，
                    //下拉数据量下比顺序遍历慢一个量级，且连续输入会反复抖动线程池
                    var type = this.ItemsSource.GenericType();
                    var p = type.Predicate<object>(gridView.Columns, text);
                    var resultList = type.GenericList();
                    for (var i = 0; i < this.List.Count; i++)
                    {
                        var item = this.List[i];
                        if (item != null && p(item)) resultList.Add(item);
                    }
                    this.ItemsSource = resultList;
                }
                if (textBox.Text != text)
                {//第一次搜索绑定出现输入框被清空
                    textBox.Text = text;
                    textBox.SelectionStart = index;
                }
            }
            IsDropDownOpen = true;
        }
        /// <summary>
        /// 按键快捷响应
        /// </summary>
        protected override void OnPreviewKeyDown(KeyEventArgs e)
        {
            if (gridView == null || textBox == null)
            {
                base.OnPreviewKeyDown(e);
                return;
            }
            switch (e.Key)
            {
                case Key.Right:
                    if (textBox.IsFocused && textBox.SelectionStart == textBox.Text.Length)
                    {
                        IsDropDownOpen = true;
                    }
                    break;
                case Key.Up:
                    if (IsDropDownOpen)
                    {
                        if (gridView.SelectedIndex == 0)
                        {
                            textBox.Focus();
                            return;
                        }
                        if (textBox.IsFocused && Selected())
                        {
                            e.Handled = true;
                            return;
                        }
                    }
                    break;
                case Key.Down:
                    if (textBox.IsFocused)
                    {
                        if (!IsDropDownOpen)
                        {
                            IsDropDownOpen = true;
                            e.Handled = true;
                            return;
                        }
                        if (Selected())
                        {
                            e.Handled = true;
                            return;
                        }
                    }
                    break;
                case Key.Enter:
                    if (this.Items.Count > 0)
                    {
                        var index = gridView.SelectedIndex;
                        if (index < 0) index = 0;
                        if (index >= this.Items.Count) index = this.Items.Count - 1;
                        GridView_RowDoubleEvent(gridView, new SelectItemEventArgs(this.Items[index], e.RoutedEvent, gridView));
                    }
                    break;
            }
            base.OnPreviewKeyDown(e);
        }
        private bool Selected()
        {
            if (gridView == null) return false;
            if (gridView.SelectedItem is IId item)
            {
                return gridView.Select(item.Id, true);
            }
            if (this.Items.Count > 0 && this.Items[0] is IId item2)
            {
                return gridView.Select(item2.Id, true);
            }
            return false;
        }

        #endregion
    }
}
