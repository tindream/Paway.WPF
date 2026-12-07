using NUnit.Framework;
using Paway.WPF.UnitTest.Infrastructure;
using System;
using System.Linq;
using System.Windows;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// 主题资源断言
    /// <para>只覆盖资源契约（键是否存在），不针对具体控件做界面断言</para>
    /// </summary>
    [TestFixture]
    public class ThemeTests
    {
        [TestCase("ThemeColor")]
        [TestCase("ThemeForeground")]
        [TestCase("ColorSelector")]
        [TestCase("TitleBlock")]
        [TestCase("FocusVisualStyle")]
        [TestCase("FontAwesome")]
        [TestCase("LB")]
        [TestCase("FocusBorderThickness")]
        [TestCase("MenuIconWidth")]
        [TestCase("ScrollOpacity")]
        public void KeyResources_Exist(string key)
        {
            var resource = UiThread.Invoke(() => Application.Current.TryFindResource(key));
            Assert.That(resource, Is.Not.Null, "缺少主题资源：" + key);
        }

        [Test]
        public void TransitionButtons_AllHaveText()
        {
            //界面的过渡类型按钮直接读 Description，空描述会渲染成空白按钮
            var empty = Enum.GetValues(typeof(TransitionType))
                .Cast<TransitionType>()
                .Where(t => t != TransitionType.None)
                .Where(t => string.IsNullOrEmpty(t.GetType().GetField(t.ToString())
                    .GetCustomAttributes(typeof(System.ComponentModel.DescriptionAttribute), false)
                    .Cast<System.ComponentModel.DescriptionAttribute>()
                    .Select(a => a.Description)
                    .FirstOrDefault()))
                .Select(t => t.ToString())
                .ToArray();

            Assert.That(empty, Is.Empty, "过渡类型的界面文案不能为空：" + string.Join(", ", empty));
        }
    }
}
