using Paway.Helper;
using Paway.WPF;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Animation;

namespace Paway.Test
{
    /// <summary>
    /// TestAnimation.xaml 的交互逻辑
    /// </summary>
    public partial class TestAnimation : Page
    {
        public TestAnimation()
        {
            InitializeComponent();
        }

        private void Transition_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is ButtonEXT button) || !(button.Tag is string tag)) return;
            var type = (TransitionType)Enum.Parse(typeof(TransitionType), tag);
            AnimationHelper.Start(this.target, type);
            this.stateText.Text = "当前动画：" + type + "（AnimationHelper.Start）";
        }

        private void StartRotate_Click(object sender, RoutedEventArgs e)
        {
            if (this.FindResource("RotateStory") is Storyboard storyboard) storyboard.Begin(this.rotateCard, true);
        }
        private void StopRotate_Click(object sender, RoutedEventArgs e)
        {
            if (this.FindResource("RotateStory") is Storyboard storyboard) storyboard.Stop(this.rotateCard);
        }
        private void ReplayBounce_Click(object sender, RoutedEventArgs e)
        {
            if (this.FindResource("BounceStory") is Storyboard storyboard) storyboard.Begin(this.bounce, true);
        }
    }
}
