using Xunit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using DescriptionAttribute = System.ComponentModel.DescriptionAttribute;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// 过渡类型枚举的完整性
    /// <para>枚举值是 XAML 与主题之间的契约，缺一个就有一类动画静默失效</para>
    /// </summary>
    public class TransitionTypeTests
    {
        [Fact]
        public void AllTypesExceptNone_HaveDescription()
        {
            var values = Enum.GetValues(typeof(TransitionType)).Cast<TransitionType>().ToArray();
            var missing = values
                .Where(v => v != TransitionType.None)
                .Where(v => v.GetType().GetField(v.ToString()).GetCustomAttribute<DescriptionAttribute>() == null)
                .ToArray();

            Assert.Empty(missing);  // 除 None 外的过渡类型都应带 Description，供界面直接显示
        }

        [Theory]
        [InlineData(TransitionType.ToLeft, "滑入左侧")]
        [InlineData(TransitionType.ToRight, "滑入右侧")]
        [InlineData(TransitionType.ToTop, "滑入顶部")]
        [InlineData(TransitionType.ToBottom, "滑入底部")]
        public void ToDirectionTypes_KeepPublicText(TransitionType type, string description)
        {
            var field = typeof(TransitionType).GetField(type.ToString());
            var attr = field.GetCustomAttribute<DescriptionAttribute>();
            Assert.NotNull(attr);
            Assert.Equal(description, attr.Description);  // 枚举文案属于界面契约，改名会破坏已有界面
        }

        [Fact]
        public void SlideInTypes_AreAllPresent()
        {
            var names = Enum.GetNames(typeof(TransitionType));
            //xUnit 的 Assert.Subset 只接受 ISet<T>（参数顺序为"超集在前"），所以两边都转成 HashSet
            Assert.Subset(new HashSet<string>(names),
                new HashSet<string> { "Left", "Right", "Top", "Bottom", "ToLeft", "ToRight", "ToTop", "ToBottom" });
        }
    }
}
