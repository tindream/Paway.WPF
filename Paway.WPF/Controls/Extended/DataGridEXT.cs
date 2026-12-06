using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using Paway.Helper;

namespace Paway.WPF
{
    /// <summary>
    /// DataGrid扩展
    /// </summary>
    public partial class DataGridEXT : DataGrid
    {
        #region 扩展
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty RadiusProperty =
                DependencyProperty.RegisterAttached(nameof(Radius), typeof(CornerRadius), typeof(DataGridEXT));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ItemBrushProperty =
            DependencyProperty.RegisterAttached(nameof(ItemBrush), typeof(BrushEXT), typeof(DataGridEXT),
                new PropertyMetadata(new BrushEXT(PConfig.Alpha - PConfig.Interval * 2)));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty HeaderBrushProperty =
            DependencyProperty.RegisterAttached(nameof(HeaderBrush), typeof(BrushEXT), typeof(DataGridEXT),
                new PropertyMetadata(new BrushEXT() { Normal = new ThemeForeground(PConfig.Background, 15, true) }));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ICustomColumnHeaderProperty =
            DependencyProperty.RegisterAttached(nameof(ICustomColumnHeader), typeof(bool), typeof(DataGridEXT), new PropertyMetadata(false));

        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ScrollBarWidthProperty =
            DependencyProperty.RegisterAttached(nameof(ScrollBarWidth), typeof(double), typeof(DataGridEXT), new PropertyMetadata(8d));
        /// <summary>
        /// </summary>
        public static readonly DependencyProperty ScrollBarColorProperty =
            DependencyProperty.RegisterAttached(nameof(ScrollBarColor), typeof(Brush), typeof(DataGridEXT), new PropertyMetadata(Colors.Black.ToBrush()));
        /// <summary>
        /// </summary>
        internal static readonly DependencyProperty IFullRowProperty =
            DependencyProperty.RegisterAttached(nameof(IFullRow), typeof(bool), typeof(DataGridEXT), new PropertyMetadata(true));

        /// <summary>
        /// 自定义边框圆角
        /// <para>默认值：未设置</para>
        /// </summary>
        [Category("扩展")]
        [Description("自定义边框圆角")]
        public CornerRadius Radius
        {
            get { return (CornerRadius)GetValue(RadiusProperty); }
            set { SetValue(RadiusProperty, value); }
        }
        /// <summary>
        /// 自定义项背景色
        /// <para>默认值：120</para>
        /// </summary>
        [Category("扩展")]
        [Description("自定义项背景色")]
        public BrushEXT ItemBrush
        {
            get { return (BrushEXT)GetValue(ItemBrushProperty); }
            set { SetValue(ItemBrushProperty, value); }
        }
        /// <summary>
        /// 鼠标移动时绘制整行样式
        /// </summary>
        [Category("扩展")]
        [Description("鼠标移动时绘制整行样式")]
        internal bool IFullRow
        {
            get { return (bool)GetValue(IFullRowProperty); }
            set { SetValue(IFullRowProperty, value); }
        }
        /// <summary>
        /// 标题列背景颜色
        /// <para>默认值：主题背景, 默认, 默认</para>
        /// </summary>
        [Category("扩展")]
        [Description("标题列背景颜色")]
        public BrushEXT HeaderBrush
        {
            get { return (BrushEXT)GetValue(HeaderBrushProperty); }
            set { SetValue(HeaderBrushProperty, value); }
        }
        /// <summary>
        /// 自定义列头
        /// <para>默认值：false</para>
        /// <para>自带样式已设置为：true</para>
        /// </summary>
        [Category("扩展")]
        [Description("自定义列头")]
        public bool ICustomColumnHeader
        {
            get { return (bool)GetValue(ICustomColumnHeaderProperty); }
            set { SetValue(ICustomColumnHeaderProperty, value); }
        }

        /// <summary>
        /// 滚动条高度(宽度)
        /// <para>默认值：8</para>
        /// </summary>
        [Category("扩展")]
        [Description("滚动条高度(宽度)(未应用：动画不可设置参数)")]
        public double ScrollBarWidth
        {
            get { return (double)GetValue(ScrollBarWidthProperty); }
            set { SetValue(ScrollBarWidthProperty, value); }
        }
        /// <summary>
        /// 滚动条颜色
        /// <para>默认值：Black</para>
        /// </summary>
        [Category("扩展")]
        [Description("滚动条颜色")]
        public Brush ScrollBarColor
        {
            get { return (Brush)GetValue(ScrollBarColorProperty); }
            set { SetValue(ScrollBarColorProperty, value); }
        }

        #endregion

        #region 事件
        /// <summary>
        /// 数据绑定刷新事件
        /// </summary>
        public event Action<DataGridEXT> RefreshEvent;
        /// <summary>
        /// 行双击路由事件
        /// </summary>
        public event EventHandler<SelectItemEventArgs> RowDoubleEvent;
        #region 节点拖动检查过滤路由事件
        /// <summary>
        /// 节点拖动检查过滤路由事件
        /// </summary>
        public event EventHandler<DataGridDragEventArgs> DragFilter;
        /// <summary>
        /// 节点拖动检查过滤路由事件
        /// </summary>
        private bool? OnDragFilter(DataGridRow fromItem, DataGridRow toItem, DragType type, RoutedEvent routed)
        {
            var args = new DataGridDragEventArgs(fromItem, toItem, type, routed, this);
            if (DragFilter != null)
            {
                DragFilter.Invoke(this, args);
                return args.Result;
            }
            return null;
        }

        #endregion
        #region 节点拖动完成路由事件
        /// <summary>
        /// 节点拖动完成路由事件
        /// </summary>
        public event EventHandler<DataGridDragEventArgs> DragCompleted;
        /// <summary>
        /// 节点拖动完成路由事件
        /// </summary>
        private void OnDragCompleted(DataGridRow fromItem, DataGridRow toItem, RoutedEvent routed)
        {
            var args = new DataGridDragEventArgs(fromItem, toItem, DragType.Completed, routed, this);
            DragCompleted?.Invoke(this, args);
        }

        #endregion
        #region 节点拖动外部路由事件
        /// <summary>
        /// 节点拖动外部路由事件
        /// </summary>
        public event EventHandler<DragEventArgs> DragExternal;
        /// <summary>
        /// 节点拖动外部路由事件
        /// </summary>
        private void OnDragExternal(DragEventArgs e)
        {
            DragExternal?.Invoke(this, e);
        }

        #endregion

        #endregion

        #region 构造
        /// <summary>
        /// DataGrid扩展
        /// </summary>
        public DataGridEXT()
        {
            //AutoGenerateColumns = true;
            //this.ColumnWidth = new DataGridLength(1, DataGridLengthUnitType.Star);
            //this.ColumnHeaderHeight = 42;
            System.Windows.Controls.ScrollViewer.SetCanContentScroll(this, true);
            VirtualizingPanel.SetScrollUnit(this, ScrollUnit.Pixel);
            this.MouseDoubleClick += DataGridEXT_MouseDoubleClick;
        }
        /// <summary>
        /// 属性更新时重加载
        /// </summary>
        protected override void OnPropertyChanged(DependencyPropertyChangedEventArgs e)
        {
            base.OnPropertyChanged(e);
            if (base.ItemsSource != null && ScrollViewer != null)
            {
                if (e.Property == ItemsSourceProperty || e.Property == ICustomColumnHeaderProperty || e.Property == GridLinesVisibilityProperty)
                {
                    LoadColumns();
                }
            }
        }
        private void DataGridEXT_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (e.OriginalSource is DependencyObject dependency && dependency.Parent(out DataGridRow row))
            {
                RowDoubleEvent?.Invoke(this, new SelectItemEventArgs(row.Item, e.RoutedEvent, this));
            }
        }

        #endregion

        #region 自定义排序
        /// <summary>
        /// 自定义排序-字符串
        /// </summary>
        protected override void OnSorting(DataGridSortingEventArgs eventArgs)
        {
            var column = eventArgs.Column;
            //use a ListCollectionView to do the sort.
            var source = CollectionViewSource.GetDefaultView(this.ItemsSource);
            //ItemsSource 为空时 type 可能未初始化，自定义列的 SortMemberPath 也可能不在实体里，Property 会返回 null
            var property = this.type?.Property(column.SortMemberPath);
            if (source is ListCollectionView list && property != null && property.PropertyType.Name == nameof(String))
            {
                //i do some custom checking based on column to get the right comparer
                //i have different comparers for different columns. I also handle the sort direction
                //in my comparer

                // prevent the built-in sort from sorting
                //eventArgs.Handled = true;

                var direction = (column.SortDirection != ListSortDirection.Ascending) ? ListSortDirection.Ascending : ListSortDirection.Descending;
                //set the sort order on the column
                column.SortDirection = direction;

                //this is my custom sorter it just derives from IComparer and has a few properties
                //you could just apply the comparer but i needed to do a few extra bits and pieces
                var comparer = new StringComparer(column.SortMemberPath, column.SortDirection == ListSortDirection.Ascending);

                //apply the sort
                list.CustomSort = comparer;
            }
            else
            {
                base.OnSorting(eventArgs);
            }
        }
        /// <summary>
        /// 字符串比较
        /// </summary>
        internal class StringComparer : IComparer
        {
            private readonly string Name;
            private readonly int Comparer = 1;
            public StringComparer(string name, bool asc)
            {
                this.Name = name;
                this.Comparer = asc ? 1 : -1;
            }
            /// <summary>
            /// 重写字符串比较方法
            /// </summary>
            public int Compare(object x, object y)
            {
                //单元格为空时 GetValue 返回 null，原先 (… as string).Compare(…) 会抛 NullReferenceException
                var valueX = x?.GetValue(Name) as string;
                var valueY = y?.GetValue(Name) as string;
                if (valueX == null) return valueY == null ? 0 : -Comparer;
                if (valueY == null) return Comparer;
                return Comparer * string.Compare(valueX, valueY, StringComparison.CurrentCulture);
            }
        }

        #endregion

        #region 绑定数据，自动列
        /// <summary>
        /// 当前绑定的数据类型
        /// </summary>
        private Type type;
        /// <summary>
        /// 获取或设置控件的边框宽度（记录原始值）
        /// </summary>
        private Thickness NormalBorder { get; set; }
        /// <summary>
        /// 外部自定义列
        /// </summary>
        private readonly List<DataGridColumn> columnsReady = new List<DataGridColumn>();
        /// <summary>
        /// 初始化时缓存自定义列样式
        /// </summary>
        protected override void OnInitialized(EventArgs e)
        {
            columnsReady.AddRange(this.Columns);
            base.OnInitialized(e);
        }
        /// <summary>
        /// 手动添加预定义列
        /// </summary>
        internal void AddColumn(string header, DataTemplate template)
        {
            //OnApplyTemplate 在换主题/重建模板时会再次调用，重复调用会累积出重复列
            if (columnsReady.Exists(c => c is DataGridTemplateColumn temp && temp.CellTemplate == template && object.Equals(temp.Header, header))) return;
            columnsReady.Add(new DataGridTemplateColumn() { Header = header, CellTemplate = template, Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
        }
        /// <summary>
        /// 加载列
        /// </summary>
        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            this.IFullRow = SelectionUnit == DataGridSelectionUnit.FullRow;
            this.NormalBorder = this.BorderThickness;
            //OnApplyTemplate 在切换主题/重建模板时会被多次调用，必须先解绑旧的 ScrollViewer 再订阅
            if (this.ScrollViewer != null) this.ScrollViewer.ScrollableHeightChangedEvent -= ScrollViewer_ScrollableHeightChangedEvent;
            ScrollViewer = Template.FindName("Part_ScrollViewer", this) as ScrollViewerEXT;
            if (ScrollViewer != null) ScrollViewer.ScrollableHeightChangedEvent += ScrollViewer_ScrollableHeightChangedEvent;
            if (base.ItemsSource != null)
            {
                LoadColumns();
            }
        }
        private void ScrollViewer_ScrollableHeightChangedEvent()
        {
            if (this.ScrollViewer?.ScrollableHeight > 0)
            {
                var iBorder = this.GridLinesVisibility == DataGridGridLinesVisibility.All || this.GridLinesVisibility == DataGridGridLinesVisibility.Vertical;
                iBorder &= this.NormalBorder.Bottom == 0;
                if (iBorder)
                {
                    var borderThickness = new Thickness(this.BorderThickness.Left, this.BorderThickness.Top, this.BorderThickness.Right, Math.Max(1, this.BorderThickness.Top));
                    if (this.BorderThickness != borderThickness)
                    {
                        this.BorderThickness = borderThickness;
                    }
                }
            }
            else if (this.BorderThickness != this.NormalBorder)
            {
                this.BorderThickness = this.NormalBorder;
            }
        }
        private void LoadColumns()
        {
            if (base.ItemsSource is PagedCollectionView paged)
            {
                this.type = paged.SourceCollection.GetType().GenericType();
            }
            else
            {
                this.type = base.ItemsSource.GetType().GenericType();
            }
            //ItemsSource 可以是 DataView、ArrayList 等非泛型集合，GenericType() 返回 null，
            //原先直接 type.Properties() 会抛 NullReferenceException
            if (this.type == null) return;
            var columns = new List<DataGridColumn>();
            var properties = this.type.Properties();
            foreach (var property in properties)
            {
                var iReady = false;
                var column = columnsReady.Find(c => (c.ClipboardContentBinding is Binding binding && binding.Path.Path == property.Name) ||
                                                    (c.Header is FrameworkElement obj && obj.Name == property.Name) ||
                                                    (c.Header is string header && (header == property.Name || header == property.Text())));
                if (column != null)
                {
                    if (columns.Any(c => c == column)) continue;
                    iReady = true;
                    columns.Add(column);
                }
                else
                {
                    column = new DataGridTextColumn { Binding = new Binding(property.Name) };
                    if (property.FillSize()) column.Width = new DataGridLength(1, DataGridLengthUnitType.Star);
                    else if (property.AllCells()) column.Width = DataGridLength.Auto;
                    if (property.DataGridColumn(out DataGridColumnAttribute mode))
                    {
                        if (mode.Width > 1) column.Width = mode.Width;
                        if (mode.MinWidth > 1) column.MinWidth = mode.MinWidth;
                        if (mode.MaxWidth > 1) column.MaxWidth = mode.MaxWidth;
                    }
                    columns.Add(column);
                }
                //column.MinWidth = 64; 
                if (column.Header == null) column.Header = property.Text(); //if (!(column.Header is FrameworkElement)) 
                //ElementStyle 未显式设置时为 null(自动生成的列)，直接取 Setters 会 NRE
                if (column is DataGridTextColumn text && text.ElementStyle != null && text.ElementStyle.Setters.Count == 1 &&
                    (text.ElementStyle.Setters[0] as Setter)?.Property.Name == "Margin")
                {
                    if (TryFindResource("Text" + this.HorizontalContentAlignment) is Style style)
                    {
                        if (property.DataGridColumn(out DataGridColumnAttribute mode) && mode.WrapMode)
                        {
                            var newStyle = new Style(typeof(TextBlock), style); // 基于现有样式
                            newStyle.Setters.Add(new Setter(TextBlock.TextWrappingProperty, TextWrapping.Wrap));
                            newStyle.Setters.Add(new Setter(TextBlock.TextTrimmingProperty, TextTrimming.None));
                            text.ElementStyle = newStyle; // 替换为新样式
                        }
                        else text.ElementStyle = style;
                    }
                }
                if (!iReady) column.Visibility = property.IShow() ? Visibility.Visible : Visibility.Collapsed;
            }
            var firstColumn = columns.Find(c => c.Visibility == Visibility.Visible);
            var lastColumn = columns.FindLast(c => c.Visibility == Visibility.Visible);
            if (ICustomColumnHeader)
            {
                var fill = this.ColumnWidth.UnitType == DataGridLengthUnitType.Star || columns.Any(c => c.Width.UnitType == DataGridLengthUnitType.Star);
                var iNoBorder = this.BorderThickness == new Thickness();
                var iBorderStyleName = iNoBorder ? "NoBorder" : null;
                if (fill)
                {
                    if (firstColumn != null && lastColumn != null)
                    {
                        if (firstColumn.Equals(lastColumn))
                        {
                            lastColumn.HeaderStyle = (Style)TryFindResource("OnlyOneColumnHeaderStyle" + iBorderStyleName);
                        }
                        else
                        {
                            firstColumn.HeaderStyle = (Style)TryFindResource("FirstColumnHeaderStyle" + iBorderStyleName);
                            lastColumn.HeaderStyle = (Style)TryFindResource("LastColumnHeaderStyle" + iBorderStyleName);
                        }
                    }
                    if (TryFindResource("NormalColumnHeaderStyle" + iBorderStyleName) is Style normalColumnHeaderStyle)
                    {
                        foreach (var column in columns)
                        {
                            if (!column.Equals(firstColumn) && !column.Equals(lastColumn)) column.HeaderStyle = normalColumnHeaderStyle;
                        }
                    }
                }
                else
                {
                    if (firstColumn != null) firstColumn.HeaderStyle = (Style)TryFindResource("FirstColumnHeaderStyle" + iBorderStyleName);
                    if (TryFindResource("NormalColumnHeaderStyle" + iBorderStyleName) is Style normalColumnHeaderStyle)
                    {
                        foreach (var column in columns)
                        {
                            if (!column.Equals(firstColumn)) column.HeaderStyle = normalColumnHeaderStyle;
                        }
                    }
                }
            }
            if (firstColumn != null && this.BorderThickness.Left == 0)
            {
                if (this.GridLinesVisibility == DataGridGridLinesVisibility.All || this.GridLinesVisibility == DataGridGridLinesVisibility.Vertical)
                    firstColumn.CellStyle = (Style)TryFindResource("FirstColumnContentStyle");
            }
            if (lastColumn != null && this.BorderThickness.Right != 0)
            {
                if (this.GridLinesVisibility == DataGridGridLinesVisibility.All || this.GridLinesVisibility == DataGridGridLinesVisibility.Vertical)
                    lastColumn.CellStyle = (Style)TryFindResource("LastColumnContentStyle");
            }
            this.Columns.Clear();
            RefreshEvent?.Invoke(this);
            foreach (var column in columns)
            {
                this.Columns.Add(column);
            }
        }

        #endregion

        #region 扩展公共方法
        /// <summary>
        /// 获取指定名称列
        /// </summary>
        public DataGridColumn GetColumn(string name)
        {
            foreach (var item in Columns)
            {
                if (item.ClipboardContentBinding is Binding binding && binding.Path.Path == name)
                {
                    return item;
                }
            }
            return new DataGridTextColumn();
        }
        /// <summary>
        /// 选中行
        /// </summary>
        public bool Select(int id, bool iCell = false)
        {
            for (int i = 0; i < this.Items.Count; i++)
            {
                if (this.Items[i] is IId item && item.Id == id)
                {
                    return Select(item, iCell);
                }
            }
            return false;
        }
        /// <summary>
        /// 选中行
        /// </summary>
        public bool Select(string name, object value, bool iCell = false)
        {
            for (int i = 0; i < this.Items.Count; i++)
            {
                var item = this.Items[i];
                //单元格为空时 GetValue 返回 null，原先 X.Equals(value) 会在空值列上抛 NullReferenceException
                if (item != null && object.Equals(item.GetValue(name), value))
                {
                    return Select(item, iCell);
                }
            }
            return false;
        }
        /// <summary>
        /// 选中最后一行
        /// </summary>
        public bool SelectLast()
        {
            if (this.Items.Count > 0)
            {
                return Select(this.Items[this.Items.Count - 1]);
            }
            return false;
        }
        /// <summary>
        /// 选中行或列
        /// </summary>
        public bool Select(object item, bool iCell = false)
        {
            if (item == null) return false;
            this.ScrollIntoView(item);
            if (this.ItemContainerGenerator.ContainerFromItem(item) is DataGridRow row)
            {
                return SelectRow(row, iCell);
            }
            //虚拟化下 ScrollIntoView 只是登记滚动请求，行容器尚未生成，立即取必为 null；
            //原实现因此总是返回 false（ComboView 打开下拉后当前项从不高亮）
            this.BeginInvoke(arg =>
            {
                if (this.ItemContainerGenerator.ContainerFromItem(arg) is DataGridRow delayRow)
                {
                    SelectRow(delayRow, iCell);
                }
            }, item);
            return false;
        }
        private bool SelectRow(DataGridRow row, bool iCell)
        {
            if (this.SelectionUnit == DataGridSelectionUnit.FullRow) row.IsSelected = true;
            row.Focus();
            if (!iCell) return true;
            if (row.Child(out DataGridCellsPresenter presenter))
            {
                for (int i = 0; i < this.Columns.Count; i++)
                {
                    if (this.Columns[i].Visibility == Visibility.Visible)
                    {
                        if (presenter.ItemContainerGenerator.ContainerFromIndex(i) is DataGridCell cell)
                        {
                            cell.IsSelected = true;
                            cell.Focus();
                        }
                        return true;
                    }
                }
            }
            return false;
        }
        /// <summary>
        /// 鼠标操作行
        /// </summary>
        public DataGridRow CurrentRow(MouseEventArgs e)
        {
            var point = e.GetPosition(this);
            var obj = this.InputHitTest(point);
            if (obj is DependencyObject dependency && dependency.Parent(out DataGridRow row))
            {
                return row;
            }
            return null;
        }

        #endregion

        #region 拖拽节点
        /// <summary>
        /// 拖拽起点
        /// </summary>
        private Point? _lastMouseDown;
        /// <summary>
        /// 拖拽起始行
        /// </summary>
        private DataGridRow fromItem;
        /// <summary>
        /// 按下记录位置
        /// </summary>
        protected override void OnPreviewMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            if (e.ButtonState == MouseButtonState.Pressed && e.ClickCount == 1 && e.OriginalSource is DependencyObject dependency)
            {
                _lastMouseDown = e.GetPosition(this);
                if (this.AllowDrop)
                {
                    if (dependency.Parent(out DataGridRow row))
                    {
                        if (this.SelectedItem != null && this.SelectedItem.Equals(row.Item))
                        {
                            e.Handled = true;
                        }
                    }
                }
                else if (this.SelectionMode == DataGridSelectionMode.Single && dependency.Parent<DataGridRow>(out _))
                {
                    //直接拖动控件滚动条
                    var eventArg = new MouseButtonEventArgs(e.MouseDevice, e.Timestamp, e.ChangedButton)
                    {
                        RoutedEvent = UIElement.MouseLeftButtonDownEvent,
                        Source = this
                    };
                    this.BeginInvoke(arg =>
                    {
                        //ScrollViewer 只在 OnApplyTemplate 里赋值，自定义模板/主题切换期间为 null
                        if (!arg.Handled) ScrollViewer?.RaiseEvent(eventArg);
                    }, e);
                }
            }
            base.OnPreviewMouseLeftButtonDown(e);
        }
        /// <summary>
        /// 抬起停止拖动
        /// </summary>
        protected override void OnPreviewMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            if (_lastMouseDown != null)
            {
                _lastMouseDown = null;
            }
            base.OnPreviewMouseLeftButtonUp(e);
        }
        /// <summary>
        /// 启动拖动
        /// </summary>
        protected override void OnPreviewMouseMove(MouseEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed && _lastMouseDown != null)
            {
                Point currentPosition = e.GetPosition(this);
                if (this.AllowDrop)
                {
                    if ((Math.Abs(currentPosition.X - _lastMouseDown.Value.X) > SystemParameters.MinimumHorizontalDragDistance) ||
                        (Math.Abs(currentPosition.Y - _lastMouseDown.Value.Y) > SystemParameters.MinimumVerticalDragDistance))
                    {
                        try
                        {
                            if (e.OriginalSource is DependencyObject dependency && dependency.Parent(out fromItem))
                            {
                                DragDrop.DoDragDrop(this, fromItem, DragDropEffects.Move);
                            }
                        }
                        finally
                        {
                            fromItem = null;
                        }
                    }
                }
            }
            base.OnPreviewMouseMove(e);
        }
        /// <summary>
        /// 拖动进入时检查状态
        /// </summary>
        protected override void OnDragEnter(DragEventArgs e)
        {
            DragCheck(e, DragType.Enter);
            base.OnDragEnter(e);
        }
        /// <summary>
        /// 拖动过程中检查状态
        /// </summary>
        protected override void OnDragOver(DragEventArgs e)
        {
            DragCheck(e, DragType.Over);
            base.OnDragOver(e);
        }
        /// <summary>
        /// 拖动离开时检查状态
        /// </summary>
        protected override void OnDragLeave(DragEventArgs e)
        {
            DragCheck(e, DragType.Leave);
            base.OnDragLeave(e);
        }
        private void DragCheck(DragEventArgs e, DragType type)
        {
            if (this.fromItem != null && e.OriginalSource is DependencyObject dependency && dependency.Parent(out DataGridRow toItem))
            {
                if (IsFilter(fromItem, toItem, type, e.RoutedEvent))
                {
                    e.Effects = DragDropEffects.None;
                    e.Handled = true;
                }
            }
            else if (DragExternal == null)
            {
                e.Effects = DragDropEffects.None;
                e.Handled = true;
            }
        }
        private bool IsFilter(DataGridRow fromItem, DataGridRow toItem, DragType type, RoutedEvent routed)
        {
            var result = OnDragFilter(fromItem, toItem, type, routed);
            if (result != null) return result.Value;
            if (fromItem.Equals(toItem)) return true;
            return false;
        }
        /// <summary>
        /// 开始拖动-完成
        /// </summary>
        protected override void OnDrop(DragEventArgs e)
        {
            if (this.fromItem != null)
            {
                var source = CollectionViewSource.GetDefaultView(this.ItemsSource);
                if (source is ListCollectionView list)
                {
                    //type 仅由 LoadColumns 赋值，非泛型数据源时为 null，后面 type.GenericList() 会 NRE
                    if (this.type == null)
                    {
                        base.OnDrop(e);
                        return;
                    }
                    var fromInfo = fromItem.Item;
                    if (fromInfo == null)
                    {
                        base.OnDrop(e);
                        return;
                    }
                    list.Remove(fromInfo);
                    DataGridRow toItem = null;
                    if (e.OriginalSource is DependencyObject dependency) dependency.Parent(out toItem);
                    //toItem.Item 可能不在当前视图（占位行/已翻页），IndexOf 返回 -1；
                    //原实现的 while (list.Count > toIndex) 在 toIndex=-1 时恒真，会把列表搬空后抛越界
                    var toIndex = toItem != null ? list.IndexOf(toItem.Item) : -1;
                    if (toIndex < 0 || toIndex >= list.Count)
                    {
                        list.AddNewItem(fromInfo);
                        list.CommitNew();
                        OnDragCompleted(fromItem, toItem, e.RoutedEvent);
                    }
                    else
                    {
                        var moveList = this.type.GenericList();
                        while (list.Count > toIndex)
                        {
                            moveList.Add(list.GetItemAt(toIndex));
                            list.RemoveAt(toIndex);
                        }
                        list.AddNewItem(fromInfo);
                        foreach (var item in moveList)
                        {
                            list.AddNewItem(item);
                        }
                        list.CommitNew();
                        moveList.Clear();
                        OnDragCompleted(fromItem, toItem, e.RoutedEvent);
                    }
                }
            }
            else OnDragExternal(e);
            base.OnDrop(e);
        }

        #endregion

        #region 抛出滚动事件
        private ScrollViewerEXT ScrollViewer;
        /// <summary>
        /// 当控件无需滚动时，抛出滚动事件
        /// </summary>
        protected override void OnPreviewMouseWheel(MouseWheelEventArgs e)
        {
            if (ScrollViewer != null && ScrollViewer.ScrollableHeight == 0 && ScrollViewer.ScrollableWidth == 0)
            {
                var eventArg = new MouseWheelEventArgs(e.MouseDevice, e.Timestamp, e.Delta)
                {
                    RoutedEvent = UIElement.MouseWheelEvent,
                    Source = this
                };
                this.RaiseEvent(eventArg);
            }
            base.OnPreviewMouseWheel(e);
        }
        /// <summary>
        /// 自动滚动
        /// <param name="time">滚动耗时(s)(-1时默认30距离/s)</param>
        /// </summary>
        public void AutoScroll(int time = -1)
        {
            ScrollViewer?.AutoScroll(time);
        }

        #endregion
    }
}
