using Xunit;
using Paway.WPF.UnitTest.Infrastructure;
using Paway.Helper;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// 多语言：Reset 负责“写语言包 + 载入已有语言包”。
    /// 界面测试只能看出文字变了，看不出文件是否真的生成、二次启动是否能读回。
    /// </summary>
    public class LanguageHelperTests : IDisposable
    {
        private readonly string dir;

        //xUnit 没有 SetUp/TearDown：构造函数等价于"每个测试前"，Dispose 等价于"每个测试后"
        public LanguageHelperTests()
        {
            dir = Path.Combine(Path.GetTempPath(), "paway-lang-tests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
        }

        public void Dispose()
        {
            //Reset 会改 PConfig 的全局语言对象，这里把被改动的项还原，避免影响其它用例
            PConfig.LanguageBase.Login = "登录";
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        [Fact]
        public void Reset_CreatesLanguageFile()
        {
            var file = Path.Combine(dir, "zh.xml");
            UiThread.Invoke(() => LanguageHelper.Reset(file, new LanguageBaseInfo { Login = "登录中" }, "zh"));

            Assert.True(File.Exists(file), "第一次选择语言应把语言包写到磁盘");
            var content = File.ReadAllText(file, Encoding.UTF8);
            Assert.Contains("<LanguageBaseInfo>", content);
            Assert.Contains("登录中", content);  // 写入的应是当前语言对象的值
        }

        [Fact]
        public void Reset_ExistingFileWinsOverPassedInfo()
        {
            //实测语义：语言包文件一旦存在，就以文件里的值为准，并反向克隆回传入对象，
            //因此“换一份新的语言对象再 Reset”不会覆盖已有文件，而是把文件内容当作当前语言。
            var file = Path.Combine(dir, "en.xml");
            UiThread.Invoke(() => LanguageHelper.Reset(file, new LanguageBaseInfo { Login = "第一次" }, "en"));
            Assert.Contains("第一次", File.ReadAllText(file, Encoding.UTF8));

            UiThread.Invoke(() => LanguageHelper.Reset(file, new LanguageBaseInfo { Login = "second" }, "en"));
            var content = File.ReadAllText(file, Encoding.UTF8);
            Assert.Contains("第一次", content);  // 已有语言包不被新对象覆盖
            Assert.DoesNotContain("second", content);
            Assert.Equal("第一次", PConfig.LanguageBase.Login);  // 切换语言后当前语言取自语言包文件
        }

        [Fact]
        public void Reset_MissingKeyFallsBackToAttributeOrName()
        {
            var file = Path.Combine(dir, "fallback.xml");
            UiThread.Invoke(() => LanguageHelper.Reset(file, new LanguageBaseInfo { Login = "登录中" }, "fallback"));
            //语言包里没有的键要回退：枚举描述取 Description 特性，文本取成员名，不能返回 null
            //（返回 null 会让 EnumList 列表项为空，PropertyHelper 的 Text() 兜底比较直接 NRE）
            Assert.Equal("渐入", UiThread.Invoke(() => TransitionType.FadeIn.Description()));
            Assert.Equal("Name", UiThread.Invoke(() => typeof(System.Windows.FrameworkElement).GetProperty("Name").Text()));
            //语言包里有的键仍取译文
            Assert.Equal("登录中", UiThread.Invoke(() => typeof(LanguageBaseInfo).GetProperty(nameof(LanguageBaseInfo.Login)).Text()));
        }

    }
}
