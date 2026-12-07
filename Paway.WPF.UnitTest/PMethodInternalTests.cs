using NUnit.Framework;
using Paway.WPF.UnitTest.Infrastructure;
using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using System.Windows.Media;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// 类型转换的底层与纯计算类工具方法
    /// <para>ElementStatu 的分段规则是 XAML 字符串（Thickness/Radius/Double/Brush）的公共入口，</para>
    /// <para>ClipWindowShades / DpiHelper 是纯几何换算，都不依赖真实窗口。</para>
    /// </summary>
    [TestFixture]
    public class PMethodInternalTests
    {
        #region ThemeColor
        [Test]
        public void ThemeColor_OnlyReplacesAlphaChannel()
        {
            var theme = PConfig.Color;

            var result = UiThread.Invoke(() => PMethod.ThemeColor(128));

            Assert.That(result.A, Is.EqualTo(128));
            Assert.That(result.R, Is.EqualTo(theme.R));
            Assert.That(result.G, Is.EqualTo(theme.G));
            Assert.That(result.B, Is.EqualTo(theme.B));
        }

        [Test]
        public void ThemeColor_DefaultUsesConfiguredAlpha()
        {
            var expected = UiThread.Invoke(() => PConfig.Color.ToAlpha(PConfig.Alpha));

            Assert.That(UiThread.Invoke(() => PMethod.ThemeColor()), Is.EqualTo(expected));
        }
        #endregion

        #region DpiHelper
        [TestCase(96d, 96d, 100d, 200d, 100d, 200d)]
        [TestCase(192d, 192d, 100d, 200d, 50d, 100d)]
        [TestCase(144d, 144d, 100d, 200d, 66.6667d, 133.3333d)]
        [TestCase(120d, 96d, 100d, 200d, 80d, 200d)]
        public void DeviceSizeToLogical_DividesByDpiScale(double scaleX, double scaleY,
            double width, double height, double expectedWidth, double expectedHeight)
        {
            var size = DpiHelper.DeviceSizeToLogical(new Size(width, height), scaleX / 96d, scaleY / 96d);

            Assert.That(size.Width, Is.EqualTo(expectedWidth).Within(0.001));
            Assert.That(size.Height, Is.EqualTo(expectedHeight).Within(0.001));
        }
        #endregion

        #region ClipWindowShades
        [Test]
        public void ClipWindowShades_BuildsOneStripPerHeight()
        {
            var result = UiThread.Invoke(() =>
            {
                var border = new Border();
                border.Measure(new Size(100, 60));
                border.Arrange(new Rect(0, 0, 100, 60));

                PMethod.ClipWindowShades(border, 2, 4, 8);

                var group = border.Clip as GeometryGroup;
                if (group == null) return null;
                var strips = new Rect[group.Children.Count];
                for (var i = 0; i < group.Children.Count; i++)
                {
                    strips[i] = ((RectangleGeometry)group.Children[i]).Rect;
                }
                return strips;
            });

            Assert.That(result, Is.Not.Null, "应设置 GeometryGroup 作为裁剪");
            Assert.That(result.Length, Is.EqualTo(7), "60 / 8 向下取整");
            Assert.That(result[0].X, Is.EqualTo(0));
            Assert.That(result[0].Y, Is.EqualTo(2));
            Assert.That(result[0].Width, Is.EqualTo(100), "条宽取控件实际宽度");
            Assert.That(result[0].Height, Is.EqualTo(4));
            Assert.That(result[6].Y, Is.EqualTo(2 + 6 * 8), "相邻条按 height 递进");
        }

        [Test]
        public void ClipWindowShades_NonPositiveHeightLeavesClipUntouched()
        {
            //height 为 0 时原实现会因 ActualHeight/0 为 +∞ 死循环，必须直接返回
            var same = UiThread.Invoke(() =>
            {
                var border = new Border();
                border.Measure(new Size(100, 60));
                border.Arrange(new Rect(0, 0, 100, 60));
                var marker = new RectangleGeometry(new Rect(0, 0, 10, 10));
                border.Clip = marker;

                PMethod.ClipWindowShades(border, 2, 4, 0);

                return ReferenceEquals(border.Clip, marker);
            });

            Assert.That(same, Is.True);
        }

        [Test]
        public void ClipWindowShades_TooShortElementClearsClip()
        {
            var cleared = UiThread.Invoke(() =>
            {
                var border = new Border();
                border.Measure(new Size(100, 5));
                border.Arrange(new Rect(0, 0, 100, 5));
                border.Clip = new RectangleGeometry(new Rect(0, 0, 10, 10));

                PMethod.ClipWindowShades(border, 2, 4, 8);

                return border.Clip == null;
            });

            Assert.That(cleared, Is.True, "高度不足一条时应清空裁剪，避免残留旧裁剪");
        }

        [Test]
        public void ClipWindowShades_NullIsIgnored()
        {
            Assert.DoesNotThrow(() => PMethod.ClipWindowShades(null));
        }
        #endregion

        #region GetTemplateXaml
        [Test]
        public void GetTemplateXaml_WithoutTemplateReturnsMarker()
        {
            var xaml = UiThread.Invoke(() => PMethod.GetTemplateXaml(new Control()));

            Assert.That(xaml, Is.EqualTo("no template"));
        }

        [Test]
        public void GetTemplateXaml_WithTemplateReturnsXamlText()
        {
            var xaml = UiThread.Invoke(() => PMethod.GetTemplateXaml(new Control { Template = new ControlTemplate() }));

            //序列化失败时实现会返回异常消息，这里只要求拿到模板文本而不是空串/标记
            Assert.That(xaml, Is.Not.EqualTo("no template"));
            Assert.That(xaml, Is.Not.Empty);
            Assert.That(xaml, Does.Contain("ControlTemplate"));
        }
        #endregion

        #region GetValue / ElementStatu
        [Test]
        public void GetValue_ReadsPropertyDefaultNotInstanceValue()
        {
            //实测语义：GetValue 内部是 Activator.CreateInstance(TargetObject 的类型) 后读该属性的默认值，
            //完全不看 TargetObject 的当前状态。XAML 解析阶段控件还没构造完，所以“旧值”只会是类型默认值。
            var withDefault = UiThread.Invoke(() => PMethod.GetValue<ThicknessEXT>(new FakeValueTarget
            {
                TargetObject = new FakeOwner(),
                TargetProperty = FakeOwner.PaddingWithDefaultProperty
            }));
            Assert.That(withDefault, Is.Not.Null, "默认值非空时取到的是元数据里的默认实例");
            Assert.That(withDefault.Normal, Is.EqualTo(new Thickness(9)));

            var plain = UiThread.Invoke(() => PMethod.GetValue<ThicknessEXT>(new FakeValueTarget
            {
                TargetObject = new FakeOwner { Padding = new ThicknessEXT(3) },
                TargetProperty = FakeOwner.PaddingProperty
            }));
            Assert.That(plain, Is.Null, "实例上赋过值也不参与，仍读类型默认值(null)");
        }

        [Test]
        public void GetValue_WithoutContextReturnsDefault()
        {
            Assert.That(UiThread.Invoke(() => PMethod.GetValue<ThicknessEXT>(null)), Is.Null);
        }

        [Test]
        public void ElementStatu_SingleSegmentFillsNormalOnly()
        {
            var info = UiThread.Invoke(() => Statu("4"));

            Assert.That(info.Normal, Is.EqualTo(new Thickness(4)));
            Assert.That(info.Mouse, Is.Null);
            Assert.That(info.Pressed, Is.Null);
            Assert.That(info.Alpha, Is.Null);
        }

        [Test]
        public void ElementStatu_TwoSegmentsWithByteMeansAlpha()
        {
            //关键规则：两段且第二段能解析成 byte 时按透明度处理，不是悬停值
            var info = UiThread.Invoke(() => Statu("4;2"));

            Assert.That(info.Normal, Is.EqualTo(new Thickness(4)));
            Assert.That(info.Mouse, Is.Null, "第二段 %2 被当成 Alpha，不该落到悬停值上");
            Assert.That(info.Alpha, Is.EqualTo(2));
        }

        [Test]
        public void ElementStatu_TwoSegmentsWithFractionMeansMouse()
        {
            var info = UiThread.Invoke(() => Statu("4;8.5"));

            Assert.That(info.Mouse, Is.EqualTo(new Thickness(8.5)));
            Assert.That(info.Alpha, Is.Null);
        }

        [Test]
        public void ElementStatu_ThreeSegmentsFillEveryState()
        {
            var info = UiThread.Invoke(() => Statu("1;2;3"));

            Assert.That(info.Normal, Is.EqualTo(new Thickness(1)));
            Assert.That(info.Mouse, Is.EqualTo(new Thickness(2)));
            Assert.That(info.Pressed, Is.EqualTo(new Thickness(3)));
            Assert.That(info.Alpha, Is.Null, "三段时第二段是悬停值，不再当 Alpha");
        }

        [Test]
        public void ElementStatu_EmptySegmentsFallBackToOldValue()
        {
            var info = UiThread.Invoke(() => Statu(";;3", FakeOwner.PaddingWithDefaultProperty));

            Assert.That(info.Normal, Is.EqualTo(new Thickness(9)), "空段回落到属性默认值");
            Assert.That(info.Mouse, Is.EqualTo(new Thickness(9)));
            Assert.That(info.Pressed, Is.EqualTo(new Thickness(3)));
        }

        [Test]
        public void ElementStatu_EmptySegmentsStayNullWhenDefaultIsNull()
        {
            //真实 XAML 场景属性默认值是 null，此时空段回落也只会拿到 null
            var info = UiThread.Invoke(() => Statu(";;3"));

            Assert.That(info.Normal, Is.Null);
            Assert.That(info.Mouse, Is.Null);
            Assert.That(info.Pressed, Is.EqualTo(new Thickness(3)));
        }

        private static ElementInfo<ThicknessEXT, Thickness> Statu(string str, DependencyProperty property = null)
        {
            return PMethod.ElementStatu<ThicknessEXT, Thickness>(new FakeValueTarget
            {
                TargetObject = new FakeOwner(),
                TargetProperty = property ?? FakeOwner.PaddingProperty
            }, str,
            s => s.IndexOf(',') >= 0 ? new Thickness(double.Parse(s.Split(',')[0]), double.Parse(s.Split(',')[1]), 0, 0) : new Thickness(double.Parse(s)),
            (old, name) =>
            {
                if (old == null) return null;
                if (name == "Normal") return old.Normal;
                if (name == "Mouse") return old.Mouse;
                return old.Pressed;
            });
        }
        #endregion
    }

    /// <summary>
    /// 承载 ThicknessEXT 类型依赖属性的宿主，供 GetValue/ElementStatu 读取“旧值”
    /// </summary>
    public class FakeOwner : DependencyObject
    {
        public ThicknessEXT Padding
        {
            get { return (ThicknessEXT)GetValue(PaddingProperty); }
            set { SetValue(PaddingProperty, value); }
        }

        public static readonly DependencyProperty PaddingProperty = DependencyProperty.Register(
            nameof(Padding), typeof(ThicknessEXT), typeof(FakeOwner), new PropertyMetadata(null));

        /// <summary>
        /// 带非空默认值的同名属性，用来验证 ElementStatu 的“回落旧值”分支
        /// </summary>
        public static readonly DependencyProperty PaddingWithDefaultProperty = DependencyProperty.Register(
            "PaddingWithDefault", typeof(ThicknessEXT), typeof(FakeOwner),
            new PropertyMetadata(new ThicknessEXT(9)));
    }

    /// <summary>
    /// 模拟 XAML 序列化器提供的 ITypeDescriptorContext + IProvideValueTarget
    /// </summary>
    public class FakeValueTarget : ITypeDescriptorContext, IProvideValueTarget
    {
        public object TargetObject { get; set; }
        public object TargetProperty { get; set; }

        public IContainer Container { get { return null; } }
        public object Instance { get { return TargetObject; } }
        public PropertyDescriptor PropertyDescriptor { get { return null; } }

        public object GetService(Type serviceType)
        {
            return serviceType == typeof(IProvideValueTarget) ? this : null;
        }

        public bool OnComponentChanging()
        {
            return true;
        }

        public void OnComponentChanged() { }
    }
}
