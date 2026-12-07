using Paway.Helper;
using Paway.WPF;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Paway.Test
{
    /// <summary>
    /// TestTextBox.xaml 的交互逻辑
    /// </summary>
    public partial class TestTextBox : Page
    {
        public TestTextBox()
        {
            InitializeComponent();
            this.Loaded += (s, e) =>
            {
                Report();
                this.rich.Document = new System.Windows.Documents.FlowDocument(
                    new System.Windows.Documents.Paragraph(new System.Windows.Documents.Run("RichTextBoxEXT 支持富文本编辑")));
            };
        }
        private TestTextBoxModel Model => this.DataContext as TestTextBoxModel;

        private void Report()
        {
            var error = Validation.GetHasError(this.tb)
                ? string.Join("；", Validation.GetErrors(this.tb).Select(e => e.ErrorContent))
                : "通过";
            this.stateText.Text = $"账号：{Model?.Pad}　校验：{error}　数字框：{this.numeric.Text}";
            this.richText.Text = this.rich.Document == null ? "富文本：空" : $"富文本：{new System.Windows.Documents.TextRange(this.rich.Document.ContentStart, this.rich.Document.ContentEnd).Text.Trim()}";
        }

        private void SetPad_Click(object sender, RoutedEventArgs e)
        {
            if (Model != null) Model.Pad = "AB";
            Report();
        }
        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            if (Model != null) Model.Pad = string.Empty;
            this.numeric.Text = string.Empty;
            this.rich.Document.Blocks.Clear();
            Report();
        }
        private void Check_Click(object sender, RoutedEventArgs e)
        {
            Report();
        }
        private void SetNumber_Click(object sender, RoutedEventArgs e)
        {
            this.numeric.Text = "88.5";
            Report();
        }
        private void AddNumber_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(this.numeric.Text, out var value)) this.numeric.Text = (value + 0.5).ToString("0.##");
            Report();
        }
    }
}
