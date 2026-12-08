using Xunit;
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
    public class WPFConverHelperTests
    {
        //pack URI 的解析依赖 Application.ResourceAssembly：静态字段在"第一个碰到该类型的线程"上初始化，
        //xUnit 并行执行时那可能是个还没有 WPF 上下文的线程池线程（抛 UriFormatException: 指定的端口无效），
        //所以改成属性，让它在 UiThread.Invoke 里、Application 建好之后再构造
        private static Uri PackXaml => new Uri("pack://application:,,,/Paway.WPF;component/Themes/Paway.xaml");

        [Fact]
        public void ToBuffer_ReadsResourceStream()
        {
            var buffer = UiThread.Invoke(() => PackXaml.ToBuffer());
            Assert.NotNull(buffer);
            Assert.True(buffer.Length > 0, "编译后的 BAML 资源应有内容");
        }

        [Fact]
        public void ToText_MissingResource_Throws()
        {
            Assert.Throws<IOException>(() => UiThread.Invoke(
                () => new Uri("pack://application:,,,/Paway.WPF;component/none.xaml").ToText()));
        }

        [Fact]
        public void ToIcon_NonIconResource_Throws()
        {
            //资源不是图标时构造 Icon 会抛 ArgumentException，而不是静默返回 null
            Assert.Throws<ArgumentException>(() => UiThread.Invoke(() => PackXaml.ToIcon()));
        }

        [Fact]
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
            Assert.NotEqual(0L, handles[0]);  // Window 重载应直接取 HWND
            Assert.NotEqual(0L, handles[1]);  // DependencyObject 重载应沿可视树找到宿主窗口
        }
    }
}
