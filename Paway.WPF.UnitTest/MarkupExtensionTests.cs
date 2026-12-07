using NUnit.Framework;
using Paway.WPF.UnitTest.Infrastructure;
using System;
using System.Collections;
using System.Linq;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// 标记扩展断言
    /// <para>XAML 解析阶段就会执行，界面跑起来只剩最终值；数量/起点/间隔的边界只能在代码里验证</para>
    /// </summary>
    [TestFixture]
    public class MarkupExtensionTests
    {
        [Test]
        public void IntList_GeneratesRequestedRange()
        {
            var extension = new IntListExtension { Count = 4, Start = 5, Interval = 2 };
            var list = ((IEnumerable)extension.ProvideValue(null)).Cast<int>().ToArray();
            Assert.That(list, Is.EqualTo(new[] { 5, 7, 9, 11 }));
        }

        [Test]
        public void IntList_DefaultsToNineFromOne()
        {
            var list = ((IEnumerable)new IntListExtension().ProvideValue(null)).Cast<int>().ToArray();
            Assert.That(list, Is.EqualTo(new[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 }));
        }

        [Test]
        public void IntList_ZeroIntervalDoesNotHang()
        {
            //Interval 非正时原实现循环条件恒真，XAML 解析阶段会卡死
            var extension = new IntListExtension { Count = 3, Start = 1, Interval = 0 };
            var list = ((IEnumerable)extension.ProvideValue(null)).Cast<int>().ToArray();
            Assert.That(list, Is.EqualTo(new[] { 1, 2, 3 }));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void IntList_NonPositiveCountIsEmpty(int count)
        {
            var list = ((IEnumerable)new IntListExtension { Count = count }.ProvideValue(null)).Cast<int>().ToArray();
            Assert.That(list, Is.Empty);
        }

        [Test]
        public void EnumList_ReturnsDescriptions()
        {
            var extension = new EnumListExtension(typeof(TransitionType)) { Start = 0, Count = 3 };
            var list = ((IEnumerable)extension.ProvideValue(null)).Cast<string>().ToArray();
            Assert.That(list.Length, Is.EqualTo(3));
            Assert.That(list.All(item => !string.IsNullOrEmpty(item)), Is.True, "枚举列表的每一项都应有显示文本");
        }

        [Test]
        public void EnumList_NullTypeIsEmpty()
        {
            var list = ((IEnumerable)new EnumListExtension().ProvideValue(null)).Cast<object>().ToArray();
            Assert.That(list, Is.Empty, "未指定枚举类型时应返回空列表，不能 NRE");
        }

        [Test]
        public void EnumList_OutOfRangeStartDoesNotThrow()
        {
            var extension = new EnumListExtension(typeof(TransitionType)) { Start = 9999 };
            var list = ((IEnumerable)extension.ProvideValue(null)).Cast<object>().ToArray();
            Assert.That(list, Is.Empty);
        }

        [Test]
        public void EnumList_NegativeStartIsClamped()
        {
            var extension = new EnumListExtension(typeof(TransitionType)) { Start = -5, Count = 2 };
            var list = ((IEnumerable)extension.ProvideValue(null)).Cast<object>().ToArray();
            Assert.That(list.Length, Is.EqualTo(2));
        }
    }
}
