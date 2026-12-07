using Paway.Helper;
using Paway.WPF;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Paway.Test
{
    /// <summary>
    /// TestImage.xaml 的交互逻辑
    /// </summary>
    public partial class TestImage : Page
    {
        private bool secondImage;

        public TestImage()
        {
            InitializeComponent();
            this.Loaded += (s, e) => Info();
        }

        private void Info()
        {
            var source = this.image.Source as BitmapSource;
            var size = source == null ? "未加载" : source.PixelWidth + " × " + source.PixelHeight;
            this.infoText.Text = "图片标题：" + this.image.Title + "　源尺寸：" + size +
                                 "　缩放：" + (this.image.IZoom ? "开" : "关") +
                                 "　拖动：" + (this.image.IPoint ? "开" : "关") +
                                 "　菜单：" + (this.image.IMenu ? "开" : "关");
        }

        private void Feature_Changed(object sender, RoutedEventArgs e)
        {
            this.image.IZoom = this.cbZoom.IsChecked == true;
            this.image.IPoint = this.cbPoint.IsChecked == true;
            this.image.IMenu = this.cbMenu.IsChecked == true;
            this.image.IReset = this.cbReset.IsChecked == true;
            this.image.ISave = this.cbSave.IsChecked == true;
            this.image.IFolder = this.cbFolder.IsChecked == true;
            this.image.IDoubleView = this.cbDouble.IsChecked == true;
            this.image.IClose = this.cbClose.IsChecked == true;
            Info();
        }

        private void SwitchImage_Click(object sender, RoutedEventArgs e)
        {
            this.secondImage = !this.secondImage;
            //两张图都用大图：小图标放大后会发虚，缩放/拖动也看不出效果
            var uri = this.secondImage
                ? "pack://application:,,,/Paway.Test;component/Images/sample.png"
                : "pack://application:,,,/Paway.Test;component/Images/progress.png";
            this.image.Source = new BitmapImage(new Uri(uri));
            this.image.Title = this.secondImage ? "sample.png（900×600）" : "progress.png（370×345）";
            //SourcePath 是“真实文件路径”，赋值会立刻按文件加载，这里资源图片没有物理路径
            this.image.SourcePath = null;
            Info();
        }

        private void SelectImage_Click(object sender, RoutedEventArgs e)
        {
            if (PMethod.OpenFile(out string file, null, "All Image|*.jpg;*.png;*.bmp|Jpeg|*.jpg|Png|*.png|BMP|*.bmp"))
            {
                this.image.Source = file.ToSource();
                this.image.SourcePath = file;
                this.image.Title = Path.GetFileName(file);
                Info();
            }
        }

        private void Reset_Click(object sender, RoutedEventArgs e)
        {
            this.image.Reset();
            Info();
        }

        private void Info_Click(object sender, RoutedEventArgs e)
        {
            Info();
        }
    }
}
