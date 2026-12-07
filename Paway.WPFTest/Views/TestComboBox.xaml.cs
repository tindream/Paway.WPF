using Paway.Helper;
using Paway.Model;
using Paway.WPF;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Paway.Test
{
    /// <summary>
    /// TestComboBox.xaml 的交互逻辑
    /// </summary>
    public partial class TestComboBox : Page
    {
        private readonly Random random = new Random();

        public TestComboBox()
        {
            InitializeComponent();
            this.Loaded += (s, e) => Read();
        }
        private TestComboBoxModel Model => this.DataContext as TestComboBoxModel;

        private void Read()
        {
            var model = Model;
            if (model == null) return;
            var multi = string.Join("/", this.comboMulti.CheckedItems.Select(i => i.Text));
            var t1 = this.comboTime.Hour.ToString("00") + ":" + this.comboTime.Minute.ToString("00");
            var t2 = this.comboTime2.Hour.ToString("00") + ":" + this.comboTime2.Minute.ToString("00") + ":" + this.comboTime2.Second.ToString("00");
            var t3 = this.comboTime3.Hour.ToString("00");
            this.stateText.Text = "整数：" + model.Value + "　枚举：" + model.MenuAuthType + "　对象 Id：" + model.Id + "　文本：" + model.Text + "\r\n" +
                                  "日期：" + model.DatePickerTime.ToString("yyyy-MM-dd") + "　树 Id：" + model.TreeId + "　多选：" + multi + "\r\n" +
                                  "时间：" + t1 + "　时分秒：" + t2 + "　仅时：" + t3;
        }

        private void Random_Click(object sender, RoutedEventArgs e)
        {
            var model = Model;
            if (model == null) return;
            model.Value = random.Next(0, 20);
            var auth = Enum.GetValues(typeof(MenuAuthType));
            model.MenuAuthType = (MenuAuthType)auth.GetValue(random.Next(auth.Length));
            if (model.GridList.Count > 0)
            {
                var item = model.GridList[random.Next(model.GridList.Count)];
                model.Id = item.Id;
                model.Text = item.Text;
            }
            model.DatePickerTime = DateTime.Now.AddDays(random.Next(-30, 30));
            if (model.TreeList.Count > 0 && model.TreeList[0].Children.Count > 0)
            {
                var group = model.TreeList[0].Children[random.Next(model.TreeList[0].Children.Count)];
                if (group.Children.Count > 0) model.TreeId = group.Children[random.Next(group.Children.Count)].Id;
            }
            this.comboTime.Hour = random.Next(0, 24);
            this.comboTime.Minute = random.Next(0, 60);
            this.comboTime2.Hour = random.Next(0, 24);
            this.comboTime2.Minute = random.Next(0, 60);
            this.comboTime2.Second = random.Next(0, 60);
            this.comboTime3.Hour = random.Next(0, 24);
            Read();
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            if (Model != null) Model.Text = string.Empty;
            Read();
        }

        private void Read_Click(object sender, RoutedEventArgs e)
        {
            Read();
        }
    }
}
