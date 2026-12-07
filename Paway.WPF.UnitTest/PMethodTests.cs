using NUnit.Framework;
using Paway.WPF.UnitTest.Infrastructure;
using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// PMethod 里脱离界面也有明确语义的部分：键盘解码、WPF/WinForms 键转换、
    /// 可视树查找、校验错误收集、空转一次消息循环。
    /// <para>这些在测试页上只能“看着像对”，边界条件完全看不见。</para>
    /// </summary>
    [TestFixture]
    public class PMethodTests
    {
        private class Model
        {
            public string Name { get; set; }
        }

        private static bool CapsLockOn()
        {
            return Keyboard.GetKeyStates(Key.CapsLock) == KeyStates.Toggled;
        }

        [Test]
        public void KeyToChar_LettersFollowCapsLock()
        {
            var result = UiThread.Invoke(() =>
            {
                var expected = CapsLockOn() ? 'A' : 'a';
                var info = PMethod.KeyToChar(Key.A);
                return new object[] { info.Character, expected, info.Printable };
            });
            Assert.That(result[0], Is.EqualTo(result[1]), "字母大小写应跟随 CapsLock，不能写死");
            Assert.That(result[2], Is.True);
        }

        [Test]
        public void KeyToChar_DigitsAndControlCharacters()
        {
            var chars = UiThread.Invoke(() => new[]
            {
                PMethod.KeyToChar(Key.D1).Character,
                PMethod.KeyToChar(Key.NumPad7).Character,
                PMethod.KeyToChar(Key.Tab).Character,
                PMethod.KeyToChar(Key.Space).Character,
                PMethod.KeyToChar(Key.Enter).Character
            });
            Assert.That(chars, Is.EqualTo(new[] { '1', '7', '\t', ' ', '\n' }));
        }

        [Test]
        public void KeyToChar_NonPrintableKeys()
        {
            var info = UiThread.Invoke(() => PMethod.KeyToChar(Key.F5));
            Assert.That(info.Printable, Is.False);
            Assert.That(info.Character, Is.EqualTo('\0'));
            Assert.That(info.Type, Is.EqualTo(1), "非打印键按类型 1 处理（虚拟键盘不录入）");
        }

        [Test]
        public void KeyToChar_OutOverload_AgreesWithStructResult()
        {
            var result = UiThread.Invoke(() =>
            {
                var ok = PMethod.KeyToChar(Key.D2, out var ch);
                var bad = PMethod.KeyToChar(Key.F6, out var none);
                return new object[] { ok, ch, bad, none };
            });
            Assert.That(result[0], Is.True);
            Assert.That(result[1], Is.EqualTo('2'));
            Assert.That(result[2], Is.False);
            Assert.That(result[3], Is.EqualTo('\0'), "不可打印时 out 参数应是 \\0 且返回 false");
        }

        [Test]
        public void ConvertToWinForms_KeepsKeyAndHandled()
        {
            UiThread.Invoke(() =>
            {
                var window = new Window { Width = 120, Height = 80 };
                window.Show();
                UiThread.Pump(60);
                try
                {
                    var source = PresentationSource.FromVisual(window);
                    var args = new KeyEventArgs(Keyboard.PrimaryDevice, source, 0, Key.A)
                    {
                        RoutedEvent = Keyboard.KeyDownEvent,
                        Handled = true
                    };
                    var winForms = PMethod.ConvertToWinFormsKeyEventArgs(args);
                    Assert.That(winForms.KeyCode, Is.EqualTo(System.Windows.Forms.Keys.A));
                    Assert.That(winForms.Handled, Is.True, "Handled 状态必须同步给 WinForms 事件");
                }
                finally
                {
                    window.Close();
                }
            });
        }

        [Test]
        public void Find_SearchesChildrenThenParents()
        {
            UiThread.Invoke(() =>
            {
                var window = new Window { Width = 200, Height = 100 };
                var grid = new Grid { Name = "rootGrid" };
                var border = new Border { Name = "targetBorder" };
                var textBox = new TextBox { Name = "tb" };
                border.Child = textBox;
                grid.Children.Add(border);
                window.Content = grid;
                window.Show();
                UiThread.Pump(80);
                try
                {
                    Assert.That(PMethod.Find<Border>(textBox, out var byName, "targetBorder"), Is.True);
                    Assert.That(byName, Is.SameAs(border), "先向下找具名子元素");
                    Assert.That(PMethod.Parent<Grid>(textBox, out var parent), Is.True);
                    Assert.That(parent, Is.SameAs(grid), "向上找最近的父级");
                    Assert.That(PMethod.Child<TextBox>(grid, out var child, "tb"), Is.True);
                    Assert.That(child, Is.SameAs(textBox));
                }
                finally
                {
                    window.Close();
                }
            });
        }

        [Test]
        public void Find_MissingOrNull_ReturnsFalse()
        {
            UiThread.Invoke(() =>
            {
                var grid = new Grid();
                grid.Children.Add(new Border());
                Assert.That(PMethod.Find<Border>(null, out var none), Is.False, "null 按未找到处理，不能抛");
                Assert.That(none, Is.Null);
                Assert.That(PMethod.Child<Button>(grid, out var button, "nope"), Is.False);
                Assert.That(button, Is.Null);
            });
        }

        [Test]
        public void ValidationError_CollectsErrorsFromVisualChildren()
        {
            UiThread.Invoke(() =>
            {
                var window = new Window { Width = 200, Height = 100 };
                var grid = new Grid();
                var textBox = new TextBox();
                grid.Children.Add(textBox);
                window.Content = grid;
                window.Show();
                UiThread.Pump(80);
                try
                {
                    var expression = (System.Windows.Data.BindingExpression)textBox.SetBinding(TextBox.TextProperty,
                        new System.Windows.Data.Binding("Text") { Source = new TextBox() });
                    System.Windows.Controls.Validation.MarkInvalid(expression,
                        new System.Windows.Controls.ValidationError(
                            new RegexValidationRule { Pattern = "^\\d+$", ErrorMessage = "只能是数字" },
                            TextBox.TextProperty, "只能是数字", null));

                    var errors = PMethod.ValidationError(grid);
                    Assert.That(errors, Is.EqualTo(new List<string> { "只能是数字" }));
                    Assert.That(PMethod.ValidationError(textBox), Is.Empty, "实现只扫子级，元素自身的错误不会出现在这里");
                }
                finally
                {
                    window.Close();
                }
            });
        }

        [Test]
        public void ValidationError_Generic_ReturnsTrueWhenValueOrElementPresent()
        {
            UiThread.Invoke(() =>
            {
                var window = new Window { Width = 200, Height = 100 };
                var grid = new Grid();
                var textBox = new TextBoxEXT { Name = "tbName", Visibility = Visibility.Visible };
                grid.Children.Add(textBox);
                window.Content = grid;
                window.Show();
                UiThread.Pump(80);
                try
                {
                    Assert.That(PMethod.ValidationError(grid, new Model { Name = "abc" }, "Name", "姓名"), Is.True);
                    Assert.That(PMethod.ValidationError(grid, new Model(), "Other", "其它"), Is.True,
                        "找不到 tb+name 控件时没有可拦下的错误，返回 true");
                }
                finally
                {
                    window.Close();
                }
            });
        }

        [Test]
        public void ValidationError_Null_Throws()
        {
            Assert.Throws<ArgumentNullException>(() => UiThread.Invoke(() => PMethod.ValidationError(null)));
        }

        [Test]
        public void DoEvents_RunsQueuedDispatcherWork()
        {
            var ran = UiThread.Invoke(() =>
            {
                var flag = false;
                Dispatcher.CurrentDispatcher.BeginInvoke(new Action(() => flag = true));
                PMethod.DoEvents();
                return flag;
            });
            Assert.That(ran, Is.True, "DoEvents 应把已排队的消息跑完");
        }
    }
}
