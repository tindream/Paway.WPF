using Xunit;
using Paway.WPF.UnitTest.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows.Data;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// 分页视图（从 Silverlight 移植的 PagedCollectionView）的纯数据逻辑：
    /// 分页、排序、过滤、分组、定位。控件层的 DataPager 用的就是它，
    /// 但界面测试只能看到“翻页按钮点得动”，看不到边界与计数到底对不对。
    /// </summary>
    public class PagedCollectionViewTests
    {
        private class Row
        {
            public string Name { get; set; }
            public string Category { get; set; }
            public int Age { get; set; }
        }

        private static List<int> Numbers()
        {
            return new List<int> { 5, 3, 1, 4, 2 };
        }

        private static string Join(PagedCollectionView view)
        {
            var list = new List<string>();
            foreach (var item in view) list.Add(item.ToString());
            return string.Join(",", list);
        }

        [Fact]
        public void EmptySource_IsEmpty()
        {
            UiThread.Invoke(() =>
            {
                var view = new PagedCollectionView(new List<int>());
                Assert.Equal(0, view.Count);
                Assert.True(view.IsEmpty);
            });
        }

        [Fact]
        public void DefaultPageSize_ShowsAllItems()
        {
            UiThread.Invoke(() =>
            {
                var view = new PagedCollectionView(Numbers());
                Assert.Equal(0, view.PageSize);  // 0 表示不分页
                Assert.Equal(5, view.Count);
                Assert.Equal(5, view.TotalItemCount);
                Assert.Equal(-1, view.PageIndex);
                Assert.Equal("5,3,1,4,2", Join(view));
            });
        }

        [Fact]
        public void PageSize_SlicesItems()
        {
            UiThread.Invoke(() =>
            {
                var view = new PagedCollectionView(Numbers());
                view.PageSize = 2;
                Assert.Equal(2, view.Count);  // 页内条数按 PageSize 截断
                Assert.Equal(5, view.TotalItemCount);  // 总条数不受分页影响
                Assert.Equal(5, view.ItemCount);
                Assert.Equal(0, view.PageIndex);
                Assert.True(view.CanChangePage);
                Assert.Equal("5,3", Join(view));
            });
        }

        [Fact]
        public void Paging_NavigatesAcrossPages()
        {
            UiThread.Invoke(() =>
            {
                var view = new PagedCollectionView(Numbers()) { PageSize = 2 };
                Assert.True(view.MoveToNextPage());
                Assert.Equal(1, view.PageIndex);
                Assert.Equal("1,4", Join(view));

                Assert.True(view.MoveToLastPage());
                Assert.Equal(2, view.PageIndex);  // 5 条 2/页 共 3 页
                Assert.Equal(1, view.Count);  // 最后一页只剩 1 条
                Assert.Equal("2", Join(view));

                Assert.False(view.MoveToNextPage(), "已在最后一页");
                Assert.True(view.MoveToFirstPage());
                Assert.Equal(0, view.PageIndex);
                Assert.False(view.MoveToPreviousPage(), "已在第一页");
                Assert.Equal("5,3", Join(view));
            });
        }

        [Fact]
        public void MoveToPage_RejectsOutOfRange()
        {
            UiThread.Invoke(() =>
            {
                var view = new PagedCollectionView(Numbers()) { PageSize = 2 };
                Assert.True(view.MoveToPage(2));
                Assert.Equal(2, view.PageIndex);
                Assert.False(view.MoveToPage(3), "越界页返回 false");
                Assert.False(view.MoveToPage(-1), "分页时 -1 非法");
                Assert.False(view.MoveToPage(-2));
                Assert.Equal(2, view.PageIndex);  // 失败后页码不变
            });
        }

        [Fact]
        public void PageSize_Negative_Throws()
        {
            UiThread.Invoke(() =>
            {
                var view = new PagedCollectionView(Numbers());
                Assert.Throws<ArgumentOutOfRangeException>(() => view.PageSize = -1);
            });
        }

        [Fact]
        public void Sorting_AscendingThenDescending()
        {
            UiThread.Invoke(() =>
            {
                var view = new PagedCollectionView(Numbers());
                view.SortDescriptions.Add(new SortDescription("", ListSortDirection.Ascending));
                Assert.Equal("1,2,3,4,5", Join(view));

                view.SortDescriptions.Clear();
                view.SortDescriptions.Add(new SortDescription("", ListSortDirection.Descending));
                Assert.Equal("5,4,3,2,1", Join(view));
            });
        }

        [Fact]
        public void Sorting_ByPropertyName()
        {
            UiThread.Invoke(() =>
            {
                var source = new List<Row>
                {
                    new Row { Name = "b", Age = 30 },
                    new Row { Name = "a", Age = 20 },
                    new Row { Name = "c", Age = 10 }
                };
                var view = new PagedCollectionView(source);
                view.SortDescriptions.Add(new SortDescription("Age", ListSortDirection.Ascending));
                var names = new List<string>();
                foreach (Row row in view) names.Add(row.Name);
                Assert.Equal("c,a,b", string.Join(",", names));  // 按属性排序要真的比较属性值
            });
        }

        [Fact]
        public void Filtering_UpdatesCountAndPassesFilter()
        {
            UiThread.Invoke(() =>
            {
                var view = new PagedCollectionView(Numbers());
                view.Filter = o => (int)o % 2 == 1;
                Assert.Equal(3, view.Count);
                Assert.Equal("5,3,1", Join(view));  // 过滤后保持原顺序
                Assert.True(view.PassesFilter(1));
                Assert.False(view.PassesFilter(2));

                view.Filter = null;
                Assert.Equal(5, view.Count);  // 清空过滤条件后恢复全部
            });
        }

        [Fact]
        public void FilterThenPage_CountsAreConsistent()
        {
            UiThread.Invoke(() =>
            {
                var view = new PagedCollectionView(Numbers());
                view.Filter = o => (int)o > 2;
                Assert.Equal(3, view.Count);
                view.PageSize = 2;
                Assert.Equal(2, view.Count);
                Assert.Equal(3, view.TotalItemCount);  // 总数按过滤后的集合算
                Assert.Equal("5,3", Join(view));
            });
        }

        [Fact]
        public void Grouping_CreatesGroupNodes()
        {
            UiThread.Invoke(() =>
            {
                var source = new List<Row>
                {
                    new Row { Name = "a", Category = "x" },
                    new Row { Name = "b", Category = "y" },
                    new Row { Name = "c", Category = "x" }
                };
                var view = new PagedCollectionView(source);
                view.GroupDescriptions.Add(new PropertyGroupDescription("Category"));
                Assert.NotNull(view.Groups);
                Assert.Equal(2, view.Groups.Count);  // x / y 两组
                Assert.Equal(3, view.Count);  // 分组不改变总条数
            });
        }

        [Fact]
        public void IndexOf_Contains_GetItemAt()
        {
            UiThread.Invoke(() =>
            {
                var view = new PagedCollectionView(Numbers());
                Assert.Equal(2, view.IndexOf(1));
                Assert.True((view.IndexOf(99)) < 0, "找不到返回负数");
                Assert.True(view.Contains(4));
                Assert.False(view.Contains(99));
                Assert.Equal(5, view.GetItemAt(0));
            });
        }

        [Fact]
        public void Refresh_ReReadsSource()
        {
            UiThread.Invoke(() =>
            {
                var source = Numbers();
                var view = new PagedCollectionView(source);
                Assert.Equal(5, view.Count);
                source.Add(6);
                view.Refresh();
                Assert.Equal(6, view.Count);  // Refresh 应重新抓取源集合
                Assert.True(view.Contains(6));
            });
        }
    }
}
