using NUnit.Framework;
using System;
using System.Linq;
using System.Reflection;
using DescriptionAttribute = System.ComponentModel.DescriptionAttribute;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// 过渡类型枚举的完整性
    /// <para>枚举值是 XAML 与主题之间的契约，缺一个就有一类动画静默失效</para>
    /// </summary>
    [TestFixture]
    public class TransitionTypeTests
    {
        [Test]
        public void AllTypesExceptNone_HaveDescription()
        {
            var values = Enum.GetValues(typeof(TransitionType)).Cast<TransitionType>().ToArray();
            var missing = values
                .Where(v => v != TransitionType.None)
                .Where(v => v.GetType().GetField(v.ToString()).GetCustomAttribute<DescriptionAttribute>() == null)
                .ToArray();

            Assert.That(missing, Is.Empty, "除 None 外的过渡类型都应带 Description，供界面直接显示");
        }

        [TestCase(TransitionType.ToLeft, "滑入左侧")]
        [TestCase(TransitionType.ToRight, "滑入右侧")]
        [TestCase(TransitionType.ToTop, "滑入顶部")]
        [TestCase(TransitionType.ToBottom, "滑入底部")]
        public void ToDirectionTypes_KeepPublicText(TransitionType type, string description)
        {
            var field = typeof(TransitionType).GetField(type.ToString());
            var attr = field.GetCustomAttribute<DescriptionAttribute>();
            Assert.That(attr, Is.Not.Null);
            Assert.That(attr.Description, Is.EqualTo(description), "枚举文案属于界面契约，改名会破坏已有界面");
        }

        [Test]
        public void SlideInTypes_AreAllPresent()
        {
            var names = Enum.GetNames(typeof(TransitionType));
            CollectionAssert.IsSubsetOf(
                new[] { "Left", "Right", "Top", "Bottom", "ToLeft", "ToRight", "ToTop", "ToBottom" },
                names);
        }
    }
}
