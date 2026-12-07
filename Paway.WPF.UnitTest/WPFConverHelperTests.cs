using NUnit.Framework;
using Paway.WPF.UnitTest.Infrastructure;
using System;
using System.IO;
using System.Windows;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// WPFConverHelper 里与“资源流/窗口句柄”相关的部分：
    /// 读资源失败的行为（抛异常还是返回 null）界面测试完全看不出来。
    /// </summary>
    [TestFixture]
    public class WPFConverHelperTests
    {
        private static readonly Uri PackXaml = new Uri("pack://application:,,,/Paway.WPF;component/Themes/Paway.xaml");

        [Test]
        public void ToBuffer_ReadsResourceStream()
        {
            var buffer = UiThread.Invoke(() => PackXaml.ToBuffer());
            Assert.That(buffer, Is.Not.Null);
            Assert.That(buffer.Length, Is.GreaterThan(0), "编译后的 BAML 资源应有内容");
        }

        [Test]
        public void ToText_MissingResource_Throws()
        {
            Assert.Throws<IOException>(() => UiThread.Invoke(
                () => new Uri("pack://application:,,,/Paway.WPF;component/none.xaml").ToText()));
        }

        [Test]
        public void ToIcon_NonIconResource_Throws()
        {
            //资源不是图标时构造 Icon 会抛 ArgumentException，而不是静默返回 null
            Assert.Throws<ArgumentException>(() => UiThread.Invoke(() => PackXaml.ToIcon()));
        }

        [Test]
        public void Handle_ReturnsWindowHandle()
        {
            var handles = UiThread.Invoke(() =>
            {
                var window = new Window { Width = 120, Height = 80 };
                window.Show();
                UiThread.Pump(60);
                try
                {
                    return new[] { window.Handle().ToInt64(), ((DependencyObject)window).Handle().ToInt64() };
                }
                finally
                {
                    window.Close();
                }
            });
            Assert.That(handles[0], Is.Not.EqualTo(0L), "Window 重载应直接取 HWND");
            Assert.That(handles[1], Is.Not.EqualTo(0L), "DependencyObject 重载应沿可视树找到宿主窗口");
        }
    }
}
