using Paway.Helper;
using Paway.WPF;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Paway.Test
{
    /// <summary>
    /// TestButton.xaml 的交互逻辑
    /// </summary>
    public partial class TestButton : Page
    {
        private int clickCount;
        private int shortcutCount;
        private int transitionCount;
        private bool secondContent;

        public TestButton()
        {
            InitializeComponent();
            this.Loaded += (s, e) =>
            {
                if (this.transition.Content == null)
                {
                    this.transition.Content = CreateContent("内容 A", false);
                    this.transitionText.Text = $"当前过渡：{this.transition.TransitionType}，完成次数：0";
                }
            };
        }

        /// <summary>
        /// 每次都新建内容元素：重复使用同一实例时，上一次过渡的旧内容还未清理，
        /// 再次作为 Content 会因“已有父级”抛出异常
        /// </summary>
        private Border CreateContent(string text, bool second)
        {
            var brush = this.TryFindResource(second ? "Success" : "ThemeColor") as Brush ?? Brushes.SteelBlue;
            return new Border
            {
                Background = brush,
                Child = new TextBlock
                {
                    Text = text,
                    Foreground = Brushes.White,
                    FontSize = 20,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center,
                }
            };
        }

        private void Count_Click(object sender, RoutedEventArgs e)
        {
            this.clickCount++;
            this.clickText.Text = $"按钮点击总数：{this.clickCount}";
        }

        private void Badge_Click(object sender, RoutedEventArgs e)
        {
            this.badge.Text = DateTime.Now.Second.ToString();
            this.badgeCenter.Text = DateTime.Now.Millisecond.ToString();
            this.badgeText.Text = $"角标值：{this.badge.Text}/{this.badgeCenter.Text}，波纹：{(this.badge.IsWaving ? "开" : "关")}";
        }

        private void BadgeWave_Click(object sender, RoutedEventArgs e)
        {
            this.badge.IsWaving = !this.badge.IsWaving;
            this.badgeText.Text = $"角标值：{this.badge.Text}/{this.badgeCenter.Text}，波纹：{(this.badge.IsWaving ? "开" : "关")}";
        }

        private void Shortcut_Click(object sender, RoutedEventArgs e)
        {
            this.shortcutCount++;
            this.shortcutText.Text = $"快捷键触发：{this.shortcutCount} 次（最近一次：{(sender as ButtonEXT)?.Content}）";
        }

        private void NextTransition_Click(object sender, RoutedEventArgs e)
        {
            var next = (int)this.transition.TransitionTypeNoTrigger + 1;
            if (next > (int)TransitionType.Rotate) next = (int)TransitionType.None;
            //NoTrigger 只改类型不触发动画，避免“换类型”本身播一次
            this.transition.TransitionTypeNoTrigger = (TransitionType)next;
            this.transitionText.Text = $"当前过渡：{this.transition.TransitionType}，完成次数：{this.transitionCount}";
        }

        private void ApplyType_Click(object sender, RoutedEventArgs e)
        {
            //TransitionType 的 setter 会调用 Refresh，立即以新类型重播一次过渡
            this.transition.TransitionType = this.transition.TransitionType;
            this.transitionText.Text = $"应用并播放：{this.transition.TransitionType}";
        }

        private void SwitchContent_Click(object sender, RoutedEventArgs e)
        {
            //Content 变更会按当前 TransitionType 播放过渡
            this.secondContent = !this.secondContent;
            this.transition.Content = CreateContent(this.secondContent ? "内容 B" : "内容 A", this.secondContent);
        }

        private void Transition_Completed(object sender, RoutedEventArgs e)
        {
            this.transitionCount++;
            this.transitionText.Text = $"当前过渡：{this.transition.TransitionType}，完成次数：{this.transitionCount}";
        }
    }
}
