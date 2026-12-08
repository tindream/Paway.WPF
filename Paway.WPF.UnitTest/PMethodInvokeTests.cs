using Xunit;
using Paway.WPF.UnitTest.Infrastructure;
using System;
using System.Threading;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// PMethod 的线程调度：Invoke 系列与 BeginInvoke 系列
    /// <para>这些是控件的公共底座（属性变更、动画启动都走它），异常必须被吞住并交给调用方，</para>
    /// <para>否则一处绑定出错就会把 UI 线程带崩。</para>
    /// </summary>
    public class PMethodInvokeTests
    {
        //原来是 [OneTimeSetUp]，xUnit 没有一次性初始化钩子（构造每个测试都会跑），
        //这一步只是把静态构造的首次触发挪到 UI 线程，重复执行是幂等的，放构造函数即可
        public PMethodInvokeTests()
        {
            //实测：PMethod/PConfig 的静态构造会解析 FontFamily 的 pack URI，若首次触发发生在非 UI 线程会抛
            //"UriFormatException: 指定的端口无效"（TypeInitializationException）。生产里 PMethod 首次触碰总在
            //UI 线程（控件属性变更/模板加载），这里同样先在 UI 线程完成一次，让本组用例测的是 Invoke 本身。
            UiThread.Invoke(() => PMethod.AnimTime(1));
        }

        [Fact]
        public void Invoke_Action_RunsOnUiThread()
        {
            var uiThreadId = UiThread.Invoke(() => Thread.CurrentThread.ManagedThreadId);
            var ranOn = 0;

            var result = PMethod.Invoke(() => { ranOn = Thread.CurrentThread.ManagedThreadId; });

            Assert.True(result);
            Assert.Equal(uiThreadId, ranOn);  // 应切到 Application 所在线程执行
            Assert.NotEqual(Thread.CurrentThread.ManagedThreadId, ranOn);  // 不能就地执行
        }

        [Fact]
        public void Invoke_Action_ExceptionGoesToHandlerAndReturnsFalse()
        {
            Exception captured = null;

            var result = PMethod.Invoke(() => throw new InvalidOperationException("boom"), ex => captured = ex);

            Assert.False(result, "有异常时应返回 false");
            Assert.IsAssignableFrom<InvalidOperationException>(captured);
            Assert.Equal("boom", captured.Message);
        }

        [Fact]
        public void Invoke_Action_ExceptionWithoutHandlerDoesNotThrow()
        {
            //没有 error 回调时异常只写日志，调用方拿到 false，不能把 UI 线程的异常再抛回业务线程
            Assert.Null(Record.Exception(() =>
            {
                var result = PMethod.Invoke(() => throw new InvalidOperationException("silent"));
                Assert.False(result);
            }));
        }

        [Fact]
        public void Invoke_ActionWithArg_PassesArgument()
        {
            var received = 0;

            var result = PMethod.Invoke(v => { received = v; }, 7);

            Assert.True(result);
            Assert.Equal(7, received);
        }

        [Fact]
        public void Invoke_ActionWithArg_ExceptionGoesToHandler()
        {
            Exception captured = null;

            var result = PMethod.Invoke<int>(v => throw new ArgumentNullException("v"), 1, ex => captured = ex);

            Assert.False(result);
            Assert.IsAssignableFrom<ArgumentNullException>(captured);
        }

        [Fact]
        public void Invoke_Func_ReturnsValue()
        {
            var value = PMethod.Invoke(() => 42);

            Assert.Equal(42, value);
        }

        [Fact]
        public void Invoke_Func_ExceptionReturnsDefault()
        {
            Exception captured = null;

            var value = PMethod.Invoke<int>(() => throw new InvalidOperationException("x"), ex => captured = ex);

            Assert.Equal(0, value);  // 异常时应返回类型默认值
            Assert.NotNull(captured);
        }

        [Fact]
        public void Invoke_FuncWithArg_ReturnsComputedValue()
        {
            var value = PMethod.Invoke(x => x * 2, 21);

            Assert.Equal(42, value);
        }

        [Fact]
        public void Invoke_FuncWithArg_ExceptionReturnsDefault()
        {
            Func<int, string> action = x => throw new InvalidOperationException("x");
            Exception captured = null;

            var value = PMethod.Invoke(action, 3, ex => captured = ex);

            Assert.Null(value);  // 引用类型返回 default(null)
            Assert.NotNull(captured);
        }

        [Fact]
        public void BeginInvoke_Action_RunsAndReturnsOperation()
        {
            using (var done = new ManualResetEventSlim(false))
            {
                var ranOn = 0;

                var op = PMethod.BeginInvoke(() =>
                {
                    ranOn = Thread.CurrentThread.ManagedThreadId;
                    done.Set();
                });

                Assert.NotNull(op);  // 应返回 DispatcherOperation 供调用方等状态
                Assert.True(done.Wait(TimeSpan.FromSeconds(5)), "投递的动作没有被执行");
                Assert.Equal(UiThread.Invoke(() => Thread.CurrentThread.ManagedThreadId), ranOn);
            }
        }

        [Fact]
        public void BeginInvoke_ActionWithArg_PassesArgument()
        {
            using (var done = new ManualResetEventSlim(false))
            {
                var received = 0;

                PMethod.BeginInvoke(v =>
                {
                    received = v;
                    done.Set();
                }, 13);

                Assert.True(done.Wait(TimeSpan.FromSeconds(5)));
                Assert.Equal(13, received);
            }
        }

        [Fact]
        public void BeginInvoke_ExceptionGoesToHandlerWithoutCrash()
        {
            using (var done = new ManualResetEventSlim(false))
            {
                Exception captured = null;

                PMethod.BeginInvoke(() => throw new InvalidOperationException("async"),
                    ex =>
                    {
                        captured = ex;
                        done.Set();
                    });

                Assert.True(done.Wait(TimeSpan.FromSeconds(5)), "异步动作的异常必须先交给 error 回调");
                Assert.IsAssignableFrom<InvalidOperationException>(captured);
                Assert.Equal("async", captured.Message);
            }
        }
    }
}
