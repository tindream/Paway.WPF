using Paway.Helper;
using Paway.WPF;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Paway.Test
{
    /// <summary>
    /// TestProgressBar.xaml 的交互逻辑
    /// </summary>
    public partial class TestProgressBar : Page
    {
        private DispatcherTimer refreshTimer;
        private DispatcherTimer loopTimer;
        private DispatcherTimer burstTimer;
        private int burstCount;

        public TestProgressBar()
        {
            InitializeComponent();
            this.Loaded += (s, e) =>
            {
                //动画进行中 Value 是逐帧变化的，用定时刷新读取“当前显示值”
                this.refreshTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(120) };
                this.refreshTimer.Tick += (s2, e2) => Report();
                this.refreshTimer.Start();
            };
            this.Unloaded += (s, e) =>
            {
                this.refreshTimer?.Stop();
                StopTimers();
            };
        }
        private TestProgressBarModel Model => this.DataContext as TestProgressBarModel;

        private void Report()
        {
            var model = Model;
            if (model == null) return;
            this.barText.Text = "当前值：" + model.Value + "　控件：" + this.bar.Value.ToString("0.#") + "　进度文本：" + this.bar.ProgressValue;
            this.stateText.Text = "模型值：" + model.Value + "　控件值：" + this.bar.Value.ToString("0.#") +
                                  "　动画：" + (this.bar.HasAnimatedProperties ? "进行中" : "无");
        }
        private void StopTimers()
        {
            this.loopTimer?.Stop();
            this.burstTimer?.Stop();
        }

        private void Decrease_Click(object sender, RoutedEventArgs e)
        {
            StopTimers();
            if (Model != null) Model.Value = Math.Max(0, Model.Value - 10);
            Report();
        }
        private void Increase_Click(object sender, RoutedEventArgs e)
        {
            StopTimers();
            if (Model != null) Model.Value = Math.Min(100, Model.Value + 10);
            Report();
        }
        private void Animate_Click(object sender, RoutedEventArgs e)
        {
            StopTimers();
            if (Model != null) Model.Value = 100;
            Report();
        }
        private void Loop_Click(object sender, RoutedEventArgs e)
        {
            StopTimers();
            if (Model != null) Model.Value = 0;
            this.loopTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(60) };
            this.loopTimer.Tick += (s, e2) =>
            {
                var model = Model;
                if (model == null) { this.loopTimer.Stop(); return; }
                model.Value = Math.Min(100, model.Value + 2);
                if (model.Value >= 100) this.loopTimer.Stop();
            };
            this.loopTimer.Start();
        }
        private void Burst_Click(object sender, RoutedEventArgs e)
        {
            StopTimers();
            if (Model != null) Model.Value = 0;
            this.burstCount = 0;
            this.burstText.Text = "高频推进结果：进行中…";
            this.burstTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(30) };
            this.burstTimer.Tick += (s, e2) =>
            {
                this.burstCount++;
                if (Model != null) Model.Value = Math.Min(100, this.burstCount * 5);
                if (this.burstCount < 20) return;
                this.burstTimer.Stop();
                //20 次/30ms 连续写入后，等动画收尾再验证最终值与动画是否已释放
                var verify = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(900) };
                verify.Tick += (s3, e3) =>
                {
                    ((DispatcherTimer)s3).Stop();
                    this.burstText.Text = "高频推进结果：模型=" + (Model?.Value) + "　控件=" + this.bar.Value.ToString("0.#") +
                                          "　动画=" + (this.bar.HasAnimatedProperties ? "残留" : "已释放");
                };
                verify.Start();
            };
            this.burstTimer.Start();
        }
        private void Stop_Click(object sender, RoutedEventArgs e)
        {
            StopTimers();
            Report();
        }
    }
}
