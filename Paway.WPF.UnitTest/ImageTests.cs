using Xunit;
using Paway.WPF.UnitTest.Infrastructure;
using System;
using System.Globalization;
using System.IO;
using System.Windows.Media;
using Imaging = System.Windows.Media.Imaging;
using Drawing = System.Drawing;
using DrawingImaging = System.Drawing.Imaging;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// 图片处理断言
    /// <para>加载/保存/取像素/多状态图片解析都在后台代码里完成，界面只能看出"有没有图"</para>
    /// </summary>
    public class ImageTests : IDisposable
    {
        private readonly string dir;

        //xUnit 没有 SetUp/TearDown：构造函数等价于"每个测试前"，Dispose 等价于"每个测试后"
        public ImageTests()
        {
            dir = Path.Combine(Path.GetTempPath(), "paway-wpf-tests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
        }

        public void Dispose()
        {
            try
            {
                if (Directory.Exists(dir)) Directory.Delete(dir, true);
            }
            catch (IOException) { }
        }

        private string CreatePng(string name, Drawing.Color color, int width = 16, int height = 8)
        {
            var file = Path.Combine(dir, name);
            using (var bitmap = new Drawing.Bitmap(width, height))
            {
                using (var graphics = Drawing.Graphics.FromImage(bitmap)) graphics.Clear(color);
                bitmap.Save(file, DrawingImaging.ImageFormat.Png);
            }
            return file;
        }

        private static bool Near(Color actual, Color expected, int tolerance = 2)
        {
            return Math.Abs(actual.R - expected.R) <= tolerance
                && Math.Abs(actual.G - expected.G) <= tolerance
                && Math.Abs(actual.B - expected.B) <= tolerance;
        }

        [Fact]
        public void BitmapToSource_AndBack_KeepSizeAndPixels()
        {
            var color = Drawing.Color.FromArgb(200, 30, 40);
            var file = CreatePng("roundtrip.png", color, 16, 8);

            var result = UiThread.Invoke(() =>
            {
                using (var bitmap = new Drawing.Bitmap(file))
                {
                    var source = bitmap.ToSource();
                    var pixel = source.PixelColor(0, 0);
                    var back = source.ToBitmap();
                    try
                    {
                        var backPixel = back.GetPixel(0, 0);
                        return new
                        {
                            Width = source.PixelWidth,
                            Height = source.PixelHeight,
                            Pixel = pixel,
                            BackWidth = back.Width,
                            BackHeight = back.Height,
                            BackColor = Color.FromArgb(backPixel.A, backPixel.R, backPixel.G, backPixel.B)
                        };
                    }
                    finally
                    {
                        back.Dispose();
                    }
                }
            });

            Assert.Equal(16, result.Width);
            Assert.Equal(8, result.Height);
            Assert.True(Near(result.Pixel, Color.FromRgb(200, 30, 40)), "PixelColor 应正确解析 BGRA/BGR32 通道");

            Assert.Equal(16, result.BackWidth);
            Assert.Equal(8, result.BackHeight);
            Assert.True(Near(result.BackColor, Color.FromRgb(200, 30, 40)));
        }

        [Fact]
        public void SaveAndReload_RoundTripsThroughPng()
        {
            var sourceFile = CreatePng("source.png", Drawing.Color.FromArgb(255, 10, 220, 30), 24, 12);
            var savedFile = Path.Combine(dir, "saved.png");

            var result = UiThread.Invoke(() =>
            {
                var source = sourceFile.ToSource();
                source.Save(savedFile);
                var reloaded = savedFile.ToSource();
                return new
                {
                    Exists = File.Exists(savedFile),
                    Width = reloaded.PixelWidth,
                    Height = reloaded.PixelHeight,
                    Pixel = reloaded.PixelColor(1, 1)
                };
            });

            Assert.True(result.Exists);
            Assert.Equal(24, result.Width);
            Assert.Equal(12, result.Height);
            Assert.True(Near(result.Pixel, Color.FromRgb(10, 220, 30)), "PNG 无损，颜色应一致");
        }

        [Fact]
        public void BufferToSource_DecodesPngBytes()
        {
            var file = CreatePng("buffer.png", Drawing.Color.FromArgb(255, 1, 2, 3), 9, 7);
            var buffer = File.ReadAllBytes(file);

            var source = UiThread.Invoke(() => buffer.ToSource());
            Assert.Equal(9, source.PixelWidth);
            Assert.Equal(7, source.PixelHeight);
        }

        [Fact]
        public void ToSource_PassesBitmapSourceThrough()
        {
            var size = UiThread.Invoke(() =>
            {
                var source = new Imaging.RenderTargetBitmap(4, 4, 96, 96, PixelFormats.Pbgra32);
                var result = (Imaging.BitmapSource)source.ToSource();
                //BitmapSource 是 Freezable，属性只能在所属线程读取
                return new[] { result.PixelWidth, result.PixelHeight };
            });
            Assert.Equal(4, size[0]);
            Assert.Equal(4, size[1]);
        }

        [Fact]
        public void PixelColor_OutOfRangeIsTransparent()
        {
            var color = UiThread.Invoke(() =>
            {
                var source = CreatePng("range.png", Drawing.Color.Red, 4, 4).ToSource();
                return new[] { source.PixelColor(-1, 0), source.PixelColor(4, 0), source.PixelColor(0, -1), source.PixelColor(0, 4) };
            });

            foreach (var item in color) Assert.Equal(Colors.Transparent, item);
        }

        [Fact]
        public void NullInputs_ReturnNull()
        {
            Assert.Null(UiThread.Invoke(() => ((Drawing.Bitmap)null).ToSource()));
            Assert.Null(UiThread.Invoke(() => ((Imaging.BitmapSource)null).ToBitmap()));
        }

        [Fact]
        public void ImageSourceEXTConverter_SplitsStatesByPipe()
        {
            var normalFile = CreatePng("normal.png", Drawing.Color.Red, 10, 5);
            var mouseFile = CreatePng("mouse.png", Drawing.Color.Blue, 10, 5);

            var value = UiThread.Invoke(() =>
            {
                var converter = new ImageSourceEXTConverter();
                return (ImageSourceEXT)converter.ConvertFrom(null, CultureInfo.InvariantCulture, normalFile + "|" + mouseFile);
            });

            Assert.NotNull(value);
            Assert.NotNull(value.Normal);
            Assert.NotNull(value.Mouse);
            Assert.NotSame(value.Normal, value.Mouse);  // 竖线分隔的两张图应分别落在常态与悬停
            Assert.Same(value.Mouse, value.Pressed);  // 未给第三张时按下复用悬停
            var sizes = UiThread.Invoke(() => new[]
            {
                ((Imaging.BitmapSource)value.Normal).PixelWidth,
                ((Imaging.BitmapSource)value.Mouse).PixelWidth
            });
            Assert.Equal(10, sizes[0]);
            Assert.Equal(10, sizes[1]);
        }

        [Fact]
        public void ImageSourceEXTConverter_SinglePathFillsAllStates()
        {
            var file = CreatePng("single.png", Drawing.Color.Green, 6, 6);

            var value = UiThread.Invoke(() =>
            {
                var converter = new ImageSourceEXTConverter();
                return (ImageSourceEXT)converter.ConvertFrom(null, CultureInfo.InvariantCulture, file);
            });

            Assert.NotNull(value);
            Assert.Same(value.Normal, value.Mouse);
            Assert.Same(value.Normal, value.Pressed);
        }

        [Fact]
        public void ImageSourceEXTConverter_InvalidPathReturnsNull()
        {
            var value = UiThread.Invoke(() =>
            {
                var converter = new ImageSourceEXTConverter();
                return converter.ConvertFrom(null, CultureInfo.InvariantCulture, Path.Combine(dir, "missing.png"));
            });
            Assert.Null(value);  // 图片加载失败应返回 null，不能把异常抛进 XAML 解析
        }

        [Fact]
        public void ImageSourceEXT_StringConstructorLoadsStates()
        {
            var file = CreatePng("ctor.png", Drawing.Color.Orange, 12, 3);
            var width = UiThread.Invoke(() =>
            {
                var value = new ImageSourceEXT(file);
                return value.Normal == null ? -1 : ((Imaging.BitmapSource)value.Normal).PixelWidth;
            });
            Assert.Equal(12, width);
        }
    }
}
