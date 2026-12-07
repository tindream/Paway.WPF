using NUnit.Framework;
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
    [TestFixture]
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

        [Test]
        public void EmptySource_IsEmpty()
        {
            UiThread.Invoke(() =>
            {
                var view = new PagedCollectionView(new List<int>());
                Assert.That(view.Count, Is.EqualTo(0));
                Assert.That(view.IsEmpty, Is.True);
            });
        }

        [Test]
        public void DefaultPageSize_ShowsAllItems()
        {
            UiThread.Invoke(() =>
            {
                var view = new PagedCollectionView(Numbers());
                Assert.That(view.PageSize, Is.EqualTo(0), "0 表示不分页");
                Assert.That(view.Count, Is.EqualTo(5));
                Assert.That(view.TotalItemCount, Is.EqualTo(5));
                Assert.That(view.PageIndex, Is.EqualTo(-1));
                Assert.That(Join(view), Is.EqualTo("5,3,1,4,2"));
            });
        }

        [Test]
        public void PageSize_SlicesItems()
        {
            UiThread.Invoke(() =>
            {
                var view = new PagedCollectionView(Numbers());
                view.PageSize = 2;
                Assert.That(view.Count, Is.EqualTo(2), "页内条数按 PageSize 截断");
                Assert.That(view.TotalItemCount, Is.EqualTo(5), "总条数不受分页影响");
                Assert.That(view.ItemCount, Is.EqualTo(5));
                Assert.That(view.PageIndex, Is.EqualTo(0));
                Assert.That(view.CanChangePage, Is.True);
                Assert.That(Join(view), Is.EqualTo("5,3"));
            });
        }

        [Test]
        public void Paging_NavigatesAcrossPages()
        {
            UiThread.Invoke(() =>
            {
                var view = new PagedCollectionView(Numbers()) { PageSize = 2 };
                Assert.That(view.MoveToNextPage(), Is.True);
                Assert.That(view.PageIndex, Is.EqualTo(1));
                Assert.That(Join(view), Is.EqualTo("1,4"));

                Assert.That(view.MoveToLastPage(), Is.True);
                Assert.That(view.PageIndex, Is.EqualTo(2), "5 条 2/页 共 3 页");
                Assert.That(view.Count, Is.EqualTo(1), "最后一页只剩 1 条");
                Assert.That(Join(view), Is.EqualTo("2"));

                Assert.That(view.MoveToNextPage(), Is.False, "已在最后一页");
                Assert.That(view.MoveToFirstPage(), Is.True);
                Assert.That(view.PageIndex, Is.EqualTo(0));
                Assert.That(view.MoveToPreviousPage(), Is.False, "已在第一页");
                Assert.That(Join(view), Is.EqualTo("5,3"));
            });
        }

        [Test]
        public void MoveToPage_RejectsOutOfRange()
        {
            UiThread.Invoke(() =>
            {
                var view = new PagedCollectionView(Numbers()) { PageSize = 2 };
                Assert.That(view.MoveToPage(2), Is.True);
                Assert.That(view.PageIndex, Is.EqualTo(2));
                Assert.That(view.MoveToPage(3), Is.False, "越界页返回 false");
                Assert.That(view.MoveToPage(-1), Is.False, "分页时 -1 非法");
                Assert.That(view.MoveToPage(-2), Is.False);
                Assert.That(view.PageIndex, Is.EqualTo(2), "失败后页码不变");
            });
        }

        [Test]
        public void PageSize_Negative_Throws()
        {
            UiThread.Invoke(() =>
            {
                var view = new PagedCollectionView(Numbers());
                Assert.Throws<ArgumentOutOfRangeException>(() => view.PageSize = -1);
            });
        }

        [Test]
        public void Sorting_AscendingThenDescending()
        {
            UiThread.Invoke(() =>
            {
                var view = new PagedCollectionView(Numbers());
                view.SortDescriptions.Add(new SortDescription("", ListSortDirection.Ascending));
                Assert.That(Join(view), Is.EqualTo("1,2,3,4,5"));

                view.SortDescriptions.Clear();
                view.SortDescriptions.Add(new SortDescription("", ListSortDirection.Descending));
                Assert.That(Join(view), Is.EqualTo("5,4,3,2,1"));
            });
        }

        [Test]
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
                Assert.That(string.Join(",", names), Is.EqualTo("c,a,b"), "按属性排序要真的比较属性值");
            });
        }

        [Test]
        public void Filtering_UpdatesCountAndPassesFilter()
        {
            UiThread.Invoke(() =>
            {
                var view = new PagedCollectionView(Numbers());
                view.Filter = o => (int)o % 2 == 1;
                Assert.That(view.Count, Is.EqualTo(3));
                Assert.That(Join(view), Is.EqualTo("5,3,1"), "过滤后保持原顺序");
                Assert.That(view.PassesFilter(1), Is.True);
                Assert.That(view.PassesFilter(2), Is.False);

                view.Filter = null;
                Assert.That(view.Count, Is.EqualTo(5), "清空过滤条件后恢复全部");
            });
        }

        [Test]
        public void FilterThenPage_CountsAreConsistent()
        {
            UiThread.Invoke(() =>
            {
                var view = new PagedCollectionView(Numbers());
                view.Filter = o => (int)o > 2;
                Assert.That(view.Count, Is.EqualTo(3));
                view.PageSize = 2;
                Assert.That(view.Count, Is.EqualTo(2));
                Assert.That(view.TotalItemCount, Is.EqualTo(3), "总数按过滤后的集合算");
                Assert.That(Join(view), Is.EqualTo("5,3"));
            });
        }

        [Test]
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
                Assert.That(view.Groups, Is.Not.Null);
                Assert.That(view.Groups.Count, Is.EqualTo(2), "x / y 两组");
                Assert.That(view.Count, Is.EqualTo(3), "分组不改变总条数");
            });
        }

        [Test]
        public void IndexOf_Contains_GetItemAt()
        {
            UiThread.Invoke(() =>
            {
                var view = new PagedCollectionView(Numbers());
                Assert.That(view.IndexOf(1), Is.EqualTo(2));
                Assert.That(view.IndexOf(99), Is.LessThan(0), "找不到返回负数");
                Assert.That(view.Contains(4), Is.True);
                Assert.That(view.Contains(99), Is.False);
                Assert.That(view.GetItemAt(0), Is.EqualTo(5));
            });
        }

        [Test]
        public void Refresh_ReReadsSource()
        {
            UiThread.Invoke(() =>
            {
                var source = Numbers();
                var view = new PagedCollectionView(source);
                Assert.That(view.Count, Is.EqualTo(5));
                source.Add(6);
                view.Refresh();
                Assert.That(view.Count, Is.EqualTo(6), "Refresh 应重新抓取源集合");
                Assert.That(view.Contains(6), Is.True);
            });
        }
    }
}
