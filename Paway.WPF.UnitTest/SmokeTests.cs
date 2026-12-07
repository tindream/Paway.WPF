using NUnit.Framework;
using Paway.WPF.UnitTest.Infrastructure;
using System.Windows;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// 环境自检：确认 UI 线程、主题资源、窗口布局都能正常工作
    /// </summary>
    [TestFixture]
    public class SmokeTests
    {
        [Test]
        public void UiThread_RunsOnSta()
        {
            var isSta = UiThread.Invoke(() => System.Threading.Thread.CurrentThread.GetApartmentState() == System.Threading.ApartmentState.STA);
            Assert.That(isSta, Is.True, "所有 WPF 操作必须运行在 STA 线程");
        }

        [Test]
        public void Theme_IsLoaded()
        {
            var brush = UiThread.Invoke(() => Application.Current.TryFindResource("ThemeColor"));
            Assert.That(brush, Is.Not.Null, "Themes/Paway.xaml 应已合并，ThemeColor 资源应存在");
        }

        [Test]
        public void Window_CanLayoutAndRender()
        {
            var size = UiThread.Invoke(() =>
            {
                var win = new Window { Width = 300, Height = 200, Content = new System.Windows.Controls.Border() };
                win.Show();
                UiThread.Pump(100);
                var actual = new Size(win.ActualWidth, win.ActualHeight);
                win.Close();
                return actual;
            });
            Assert.That(size.Width, Is.GreaterThan(0));
            Assert.That(size.Height, Is.GreaterThan(0));
        }
    }
}
