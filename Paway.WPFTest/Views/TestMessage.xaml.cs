using Paway.Helper;
using Paway.WPF;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Paway.Test
{
    /// <summary>
    /// TestMessage.xaml 的交互逻辑
    /// </summary>
    public partial class TestMessage : Page
    {
        public TestMessage()
        {
            InitializeComponent();
        }
        private void Notice_Click(object sender, RoutedEventArgs e)
        {
            Method.Notice(this, "普通通知");
        }
        private void NoticeWarn_Click(object sender, RoutedEventArgs e)
        {
            Method.Notice(this, "警告通知", ColorType.Warn);
        }
        private void NoticeError_Click(object sender, RoutedEventArgs e)
        {
            Method.Notice(this, "错误通知，点击可移除", ColorType.Error, hitAction: obj => { });
        }
        private void NoticeTag_Click(object sender, RoutedEventArgs e)
        {
            //tag 相同的提示互斥，点击后触发 hitAction 并移除
            Method.Notice(this, "点击这条提示将其移除", tag: nameof(TestMessage), hitAction: obj => { });
        }
        private void Toast_Click(object sender, RoutedEventArgs e)
        {
            Method.Toast(this, "Toast 提示信息");
        }
        private void Hit_Click(object sender, RoutedEventArgs e)
        {
            Method.Hit(this, "Hit 提示信息");
        }
        private void SlowIn_Click(object sender, RoutedEventArgs e)
        {
            Method.SlowIn(this, "渐入提示");
        }
        private void Progress_Click(object sender, RoutedEventArgs e)
        {
            Method.ProgressAsync(this, "处理中...", adorner =>
            {
                Thread.Sleep(1500);
            }, () =>
            {
                Method.Notice(this, "处理完成", ColorType.Success);
            });
        }
        private void ProgressBar_Click(object sender, RoutedEventArgs e)
        {
            Method.ProgressAsync(this, () =>
            {
                Thread.Sleep(1200);
            }, () =>
            {
                Method.Notice(this, "进度条样式完成", ColorType.Success);
            }, null, null, true);
        }
        private void Show_Click(object sender, RoutedEventArgs e)
        {
            Method.Show(this, "系统消息框示例");
        }
        private void Ask_Click(object sender, RoutedEventArgs e)
        {
            var result = Method.Ask(this, "确认继续操作？");
            Method.Notice(this, result ? "选择了确定" : "选择了取消", result ? ColorType.Success : ColorType.Warn);
        }
        private void AskYN_Click(object sender, RoutedEventArgs e)
        {
            var result = Method.AskYN(this, "是否保存修改？");
            Method.Notice(this, result ? "选择了是" : "选择了否", result ? ColorType.Success : ColorType.Warn);
        }
        private void AskYNC_Click(object sender, RoutedEventArgs e)
        {
            var result = Method.AskYNC(this, "是否保存修改？");
            if (result == null) Method.Notice(this, "选择了取消", ColorType.Warn);
            else Method.Notice(this, result.Value ? "选择了是" : "选择了否", result.Value ? ColorType.Success : ColorType.Warn);
        }
        private void ImageWindow_Click(object sender, RoutedEventArgs e)
        {
            var source = new BitmapImage(new Uri("pack://application:,,,/Paway.Test;component/Images/progress.png"));
            Method.ShowWindow(this, new ImageEXTWindow("示例图片", source));
        }
    }
}
