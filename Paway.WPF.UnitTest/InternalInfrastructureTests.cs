using NUnit.Framework;
using Paway.WPF.UnitTest.Infrastructure;
using System;
using System.Collections.Generic;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// 两个内部基础设施：RelayCommand（命令参数/可执行判断）
    /// 与 WeakEventSource（弱引用事件源：去重、异常隔离）。
    /// 它们被所有扩展控件和主题对象共用，出问题会表现为“按钮失效”“主题不刷新”，很难从界面定位。
    /// </summary>
    [TestFixture]
    public class InternalInfrastructureTests
    {
        [Test]
        public void RelayCommand_ExecutesWithParameter()
        {
            var calls = new List<string>();
            var command = new RelayCommand(p => calls.Add("exec:" + p));
            command.Execute("ok");
            Assert.That(calls, Is.EqualTo(new List<string> { "exec:ok" }));
        }

        [Test]
        public void RelayCommand_CanExecuteWithoutPredicate_IsAlwaysTrue()
        {
            var command = new RelayCommand(p => { });
            Assert.That(command.CanExecute("anything"), Is.True);
            Assert.That(command.CanExecute(null), Is.True);
        }

        [Test]
        public void RelayCommand_CanExecuteUsesPredicate()
        {
            var command = new RelayCommand(p => { }, p => (string)p != "no");
            Assert.That(command.CanExecute("ok"), Is.True);
            Assert.That(command.CanExecute("no"), Is.False);
        }

        [Test]
        public void RelayCommand_NullExecute_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new RelayCommand(null));
        }

        [Test]
        public void RelayCommand_Generic_PassesTypedParameter()
        {
            var received = 0;
            var command = new RelayCommand<int>(p => received = p);
            command.Execute(7);
            Assert.That(received, Is.EqualTo(7));
            Assert.That(command.CanExecute(7), Is.True);
        }

        [Test]
        public void WeakEventSource_RaisesToSubscriber()
        {
            var hits = new List<int>();
            Action<int> handler = v => hits.Add(v);
            var source = new WeakEventSource<int>();
            source.Subscribe(handler);
            source.Raise(3);
            Assert.That(hits, Is.EqualTo(new List<int> { 3 }));
        }

        [Test]
        public void WeakEventSource_DuplicateSubscribe_InvokesOnce()
        {
            var count = 0;
            Action<int> handler = v => count += v;
            var source = new WeakEventSource<int>();
            source.Subscribe(handler);
            source.Subscribe(handler);
            source.Raise(2);
            Assert.That(count, Is.EqualTo(2), "同一实例重复订阅只应回调一次");
        }

        [Test]
        public void WeakEventSource_SubscriberException_DoesNotBreakOthers()
        {
            var hits = 0;
            Action<int> boom = v => throw new InvalidOperationException("boom");
            Action<int> normal = v => hits += 100;
            var source = new WeakEventSource<int>();
            source.Subscribe(normal);
            source.Subscribe(boom);
            Assert.DoesNotThrow(() => source.Raise(1), "单个订阅者异常不能中断其余订阅者");
            Assert.That(hits, Is.EqualTo(100));
        }

        [Test]
        public void WeakEventSource_NullHandler_IsIgnored()
        {
            var source = new WeakEventSource<int>();
            source.Subscribe(null);
            Assert.DoesNotThrow(() => source.Raise(1));
        }
    }
}
