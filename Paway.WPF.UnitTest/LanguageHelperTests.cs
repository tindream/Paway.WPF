using NUnit.Framework;
using Paway.WPF.UnitTest.Infrastructure;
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
    [TestFixture]
    public class LanguageHelperTests
    {
        private string dir;

        [SetUp]
        public void CreateDir()
        {
            dir = Path.Combine(Path.GetTempPath(), "paway-lang-tests", Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(dir);
        }

        [TearDown]
        public void RemoveDir()
        {
            //Reset 会改 PConfig 的全局语言对象，这里把被改动的项还原，避免影响其它用例
            PConfig.LanguageBase.Login = "登录";
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
        }

        [Test]
        public void Reset_CreatesLanguageFile()
        {
            var file = Path.Combine(dir, "zh.xml");
            UiThread.Invoke(() => LanguageHelper.Reset(file, new LanguageBaseInfo { Login = "登录中" }, "zh"));

            Assert.That(File.Exists(file), Is.True, "第一次选择语言应把语言包写到磁盘");
            var content = File.ReadAllText(file, Encoding.UTF8);
            Assert.That(content, Does.Contain("<LanguageBaseInfo>"));
            Assert.That(content, Does.Contain("登录中"), "写入的应是当前语言对象的值");
        }

        [Test]
        public void Reset_ExistingFileWinsOverPassedInfo()
        {
            //实测语义：语言包文件一旦存在，就以文件里的值为准，并反向克隆回传入对象，
            //因此“换一份新的语言对象再 Reset”不会覆盖已有文件，而是把文件内容当作当前语言。
            var file = Path.Combine(dir, "en.xml");
            UiThread.Invoke(() => LanguageHelper.Reset(file, new LanguageBaseInfo { Login = "第一次" }, "en"));
            Assert.That(File.ReadAllText(file, Encoding.UTF8), Does.Contain("第一次"));

            UiThread.Invoke(() => LanguageHelper.Reset(file, new LanguageBaseInfo { Login = "second" }, "en"));
            var content = File.ReadAllText(file, Encoding.UTF8);
            Assert.That(content, Does.Contain("第一次"), "已有语言包不被新对象覆盖");
            Assert.That(content, Does.Not.Contain("second"));
            Assert.That(PConfig.LanguageBase.Login, Is.EqualTo("第一次"), "切换语言后当前语言取自语言包文件");
        }

    }
}
