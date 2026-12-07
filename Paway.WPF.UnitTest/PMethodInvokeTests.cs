using NUnit.Framework;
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
    [TestFixture]
    public class PMethodInvokeTests
    {
        [OneTimeSetUp]
        public void WarmUpStaticCtor()
        {
            //实测：PMethod/PConfig 的静态构造会解析 FontFamily 的 pack URI，若首次触发发生在非 UI 线程会抛
            //"UriFormatException: 指定的端口无效"（TypeInitializationException）。生产里 PMethod 首次触碰总在
            //UI 线程（控件属性变更/模板加载），这里同样先在 UI 线程完成一次，让本组用例测的是 Invoke 本身。
            UiThread.Invoke(() => PMethod.AnimTime(1));
        }

        [Test]
        public void Invoke_Action_RunsOnUiThread()
        {
            var uiThreadId = UiThread.Invoke(() => Thread.CurrentThread.ManagedThreadId);
            var ranOn = 0;

            var result = PMethod.Invoke(() => { ranOn = Thread.CurrentThread.ManagedThreadId; });

            Assert.That(result, Is.True);
            Assert.That(ranOn, Is.EqualTo(uiThreadId), "应切到 Application 所在线程执行");
            Assert.That(ranOn, Is.Not.EqualTo(Thread.CurrentThread.ManagedThreadId), "不能就地执行");
        }

        [Test]
        public void Invoke_Action_ExceptionGoesToHandlerAndReturnsFalse()
        {
            Exception captured = null;

            var result = PMethod.Invoke(() => throw new InvalidOperationException("boom"), ex => captured = ex);

            Assert.That(result, Is.False, "有异常时应返回 false");
            Assert.That(captured, Is.InstanceOf<InvalidOperationException>());
            Assert.That(captured.Message, Is.EqualTo("boom"));
        }

        [Test]
        public void Invoke_Action_ExceptionWithoutHandlerDoesNotThrow()
        {
            //没有 error 回调时异常只写日志，调用方拿到 false，不能把 UI 线程的异常再抛回业务线程
            Assert.DoesNotThrow(() =>
            {
                var result = PMethod.Invoke(() => throw new InvalidOperationException("silent"));
                Assert.That(result, Is.False);
            });
        }

        [Test]
        public void Invoke_ActionWithArg_PassesArgument()
        {
            var received = 0;

            var result = PMethod.Invoke(v => { received = v; }, 7);

            Assert.That(result, Is.True);
            Assert.That(received, Is.EqualTo(7));
        }

        [Test]
        public void Invoke_ActionWithArg_ExceptionGoesToHandler()
        {
            Exception captured = null;

            var result = PMethod.Invoke<int>(v => throw new ArgumentNullException("v"), 1, ex => captured = ex);

            Assert.That(result, Is.False);
            Assert.That(captured, Is.InstanceOf<ArgumentNullException>());
        }

        [Test]
        public void Invoke_Func_ReturnsValue()
        {
            var value = PMethod.Invoke(() => 42);

            Assert.That(value, Is.EqualTo(42));
        }

        [Test]
        public void Invoke_Func_ExceptionReturnsDefault()
        {
            Exception captured = null;

            var value = PMethod.Invoke<int>(() => throw new InvalidOperationException("x"), ex => captured = ex);

            Assert.That(value, Is.EqualTo(0), "异常时应返回类型默认值");
            Assert.That(captured, Is.Not.Null);
        }

        [Test]
        public void Invoke_FuncWithArg_ReturnsComputedValue()
        {
            var value = PMethod.Invoke(x => x * 2, 21);

            Assert.That(value, Is.EqualTo(42));
        }

        [Test]
        public void Invoke_FuncWithArg_ExceptionReturnsDefault()
        {
            Func<int, string> action = x => throw new InvalidOperationException("x");
            Exception captured = null;

            var value = PMethod.Invoke(action, 3, ex => captured = ex);

            Assert.That(value, Is.Null, "引用类型返回 default(null)");
            Assert.That(captured, Is.Not.Null);
        }

        [Test]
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

                Assert.That(op, Is.Not.Null, "应返回 DispatcherOperation 供调用方等状态");
                Assert.That(done.Wait(TimeSpan.FromSeconds(5)), Is.True, "投递的动作没有被执行");
                Assert.That(ranOn, Is.EqualTo(UiThread.Invoke(() => Thread.CurrentThread.ManagedThreadId)));
            }
        }

        [Test]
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

                Assert.That(done.Wait(TimeSpan.FromSeconds(5)), Is.True);
                Assert.That(received, Is.EqualTo(13));
            }
        }

        [Test]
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

                Assert.That(done.Wait(TimeSpan.FromSeconds(5)), Is.True, "异步动作的异常必须先交给 error 回调");
                Assert.That(captured, Is.InstanceOf<InvalidOperationException>());
                Assert.That(captured.Message, Is.EqualTo("async"));
            }
        }
    }
}
