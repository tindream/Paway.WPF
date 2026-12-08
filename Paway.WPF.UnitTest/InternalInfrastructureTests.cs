using Xunit;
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
    public class InternalInfrastructureTests
    {
        [Fact]
        public void RelayCommand_ExecutesWithParameter()
        {
            var calls = new List<string>();
            var command = new RelayCommand(p => calls.Add("exec:" + p));
            command.Execute("ok");
            Assert.Equal(new List<string> { "exec:ok" }, calls);
        }

        [Fact]
        public void RelayCommand_CanExecuteWithoutPredicate_IsAlwaysTrue()
        {
            var command = new RelayCommand(p => { });
            Assert.True(command.CanExecute("anything"));
            Assert.True(command.CanExecute(null));
        }

        [Fact]
        public void RelayCommand_CanExecuteUsesPredicate()
        {
            var command = new RelayCommand(p => { }, p => (string)p != "no");
            Assert.True(command.CanExecute("ok"));
            Assert.False(command.CanExecute("no"));
        }

        [Fact]
        public void RelayCommand_NullExecute_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => new RelayCommand(null));
        }

        [Fact]
        public void RelayCommand_Generic_PassesTypedParameter()
        {
            var received = 0;
            var command = new RelayCommand<int>(p => received = p);
            command.Execute(7);
            Assert.Equal(7, received);
            Assert.True(command.CanExecute(7));
        }

        [Fact]
        public void WeakEventSource_RaisesToSubscriber()
        {
            var hits = new List<int>();
            Action<int> handler = v => hits.Add(v);
            var source = new WeakEventSource<int>();
            source.Subscribe(handler);
            source.Raise(3);
            Assert.Equal(new List<int> { 3 }, hits);
        }

        [Fact]
        public void WeakEventSource_DuplicateSubscribe_InvokesOnce()
        {
            var count = 0;
            Action<int> handler = v => count += v;
            var source = new WeakEventSource<int>();
            source.Subscribe(handler);
            source.Subscribe(handler);
            source.Raise(2);
            Assert.Equal(2, count);  // 同一实例重复订阅只应回调一次
        }

        [Fact]
        public void WeakEventSource_SubscriberException_DoesNotBreakOthers()
        {
            var hits = 0;
            Action<int> boom = v => throw new InvalidOperationException("boom");
            Action<int> normal = v => hits += 100;
            var source = new WeakEventSource<int>();
            source.Subscribe(normal);
            source.Subscribe(boom);
            //xUnit 没有 DoesNotThrow，用 Record.Exception 收住再断言为空
            Assert.True(Record.Exception(() => source.Raise(1)) == null, "单个订阅者异常不能中断其余订阅者");
            Assert.Equal(100, hits);
        }

        [Fact]
        public void WeakEventSource_NullHandler_IsIgnored()
        {
            var source = new WeakEventSource<int>();
            source.Subscribe(null);
            Assert.Null(Record.Exception(() => source.Raise(1)));
        }
    }
}
