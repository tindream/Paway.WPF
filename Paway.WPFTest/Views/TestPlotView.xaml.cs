using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Series;
using Paway.Helper;
using Paway.WPF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Paway.Test
{
    /// <summary>
    /// TestPlotView.xaml 的交互逻辑
    /// </summary>
    public partial class TestPlotView : Page
    {
        private int refreshCount;

        public TestPlotView()
        {
            InitializeComponent();
            this.Loaded += (s, e) => Read();
        }

        private void Read()
        {
            var model = this.plotView.Model;
            if (model == null) { this.stateText.Text = "状态：模型为空"; return; }
            this.stateText.Text = "系列：" + model.Series.Count + "　坐标轴：" + model.Axes.Count +
                                  "　注释：" + model.Annotations.Count +
                                  "　图例：" + (model.IsLegendVisible ? "开" : "关");
        }

        /// <summary>
        /// 换一组数据：曲线绑定的是 ItemsSource，直接换集合再重设时间轴范围即可
        /// （只 InvalidatePlot 而不重设 Min/Max 时，新数据落在旧时间窗口外，看上去像没刷新）
        /// </summary>
        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            var model = this.plotView.Model;
            if (model == null) { this.stateText.Text = "状态：模型为空"; return; }
            var line = model.Series.OfType<LineSeries>().FirstOrDefault();
            if (line == null) { this.stateText.Text = "状态：未找到折线系列"; return; }

            this.refreshCount++;
            var random = new Random(this.refreshCount * 7919);
            var time = DateTime.Now;
            var value = 8;
            var list = new List<TempInfo>();
            for (var i = 0; i < 7; i++)
            {
                value += random.Next(-6, 8);
                if (value < 1) value = 1;
                if (value > 19) value = 19;
                list.Add(new TempInfo(time.AddSeconds((i - 3) * 5), value));
            }
            line.ItemsSource = list;

            var bottom = model.Axes.FirstOrDefault(c => c.Position == AxisPosition.Bottom);
            if (bottom != null)
            {
                bottom.Minimum = DateTimeAxis.ToDouble(list.First().DateTime);
                bottom.Maximum = DateTimeAxis.ToDouble(list.Last().DateTime);
            }
            model.InvalidatePlot(true);
            this.stateText.Text = "已刷新第 " + this.refreshCount + " 组数据（" + list.Count + " 点）" +
                                  "　系列：" + model.Series.Count + "　坐标轴：" + model.Axes.Count +
                                  "　图例：" + (model.IsLegendVisible ? "开" : "关");
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            var model = this.plotView.Model;
            if (model == null) return;
            model.ResetAllAxes();
            this.plotView.InvalidatePlot(true);
            this.stateText.Text = "已重置视图（ResetAllAxes）";
        }

        private void Legend_Click(object sender, RoutedEventArgs e)
        {
            var model = this.plotView.Model;
            if (model == null) return;
            model.IsLegendVisible = !model.IsLegendVisible;
            this.plotView.InvalidatePlot(true);
            this.legendBtn.Content = "图例：" + (model.IsLegendVisible ? "开" : "关");
            Read();
        }

        private void Read_Click(object sender, RoutedEventArgs e)
        {
            Read();
        }
    }
}
