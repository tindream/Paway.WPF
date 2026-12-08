using System;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

namespace Paway.WPF.UnitTest.Infrastructure
{
    /// <summary>
    /// 专用 WPF UI 线程
    /// <para>xUnit 的测试线程不是 STA，且每个测试都可能换线程；</para>
    /// <para>Application 也只能创建一次，所以所有 WPF 操作统一投递到这一个 STA 线程执行。</para>
    /// </summary>
    internal static class UiThread
    {
        private static readonly object Sync = new object();
        private static Dispatcher dispatcher;

        /// <summary>
        /// UI 线程的 Dispatcher（首次访问时启动线程）
        /// </summary>
        public static Dispatcher Dispatcher
        {
            get
            {
                EnsureStarted();
                return dispatcher;
            }
        }

        private static void EnsureStarted()
        {
            lock (Sync)
            {
                if (dispatcher != null) return;
                using (var ready = new ManualResetEventSlim(false))
                {
                    var thread = new Thread(() =>
                    {
                        dispatcher = Dispatcher.CurrentDispatcher;
                        //.NET Core 下 ResourceAssembly 必须在 Application 创建前设置，且测试宿主不允许改动；
                        //pack URI 已显式带程序集名，.NET Core 不需要它
#if NETFRAMEWORK
                        //xUnit v3 下测试进程本身就是入口程序集（Paway.WPF.UnitTest.exe），
                        //WPF 已自动把 ResourceAssembly 指向它；此时再赋值会抛"设置之后无法对其进行更改"，所以只在为空时补
                        if (Application.ResourceAssembly == null)
                            Application.ResourceAssembly = typeof(UiThread).Assembly;
#endif
                        //Application 只能在进程内创建一次，且必须活到所有测试结束
                        var app = new Application { ShutdownMode = ShutdownMode.OnExplicitShutdown };
                        app.Resources.MergedDictionaries.Add(new ResourceDictionary
                        {
                            Source = new Uri("pack://application:,,,/Paway.WPF;component/Themes/Paway.xaml", UriKind.Absolute)
                        });
                        TestResources.Apply(app);
                        ready.Set();
                        Dispatcher.Run();
                    });
                    thread.IsBackground = true;
                    thread.SetApartmentState(ApartmentState.STA);
                    thread.Name = "Paway.WPF.UnitTest UI";
                    thread.Start();
                    ready.Wait();
                }
            }
        }

        /// <summary>
        /// 在 UI 线程执行并取回结果
        /// </summary>
        public static T Invoke<T>(Func<T> func)
        {
            return (T)Dispatcher.Invoke(func);
        }

        /// <summary>
        /// 在 UI 线程执行
        /// </summary>
        public static void Invoke(Action action)
        {
            Dispatcher.Invoke(action);
        }

        /// <summary>
        /// 在 UI 线程内推进一段消息循环，使布局/动画/Dispatcher 回调得以执行
        /// </summary>
        public static void Pump(int milliseconds)
        {
            if (dispatcher.CheckAccess())
            {
                PumpCore(milliseconds);
                return;
            }
            Invoke(() => PumpCore(milliseconds));
        }

        private static void PumpCore(int milliseconds)
        {
            var frame = new DispatcherFrame();
            var timer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(milliseconds) };
            timer.Tick += (s, e) =>
            {
                timer.Stop();
                frame.Continue = false;
            };
            timer.Start();
            Dispatcher.PushFrame(frame);
        }
    }
}
