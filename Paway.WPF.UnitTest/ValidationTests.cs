using NUnit.Framework;
using Paway.Helper;
using Paway.WPF.UnitTest.Infrastructure;
using System.Globalization;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// 输入校验断言
    /// <para>校验规则在键入时执行，界面只能知道"红了"，具体分支（空值/长度/正则/自定义消息）必须逐条断言</para>
    /// </summary>
    [TestFixture]
    public class ValidationTests
    {
        private static readonly CultureInfo Culture = CultureInfo.InvariantCulture;

        private static System.Windows.Controls.ValidationResult Validate(RegexValidationRule rule, object value)
        {
            return UiThread.Invoke(() => rule.Validate(value, Culture));
        }

        [Test]
        public void EmptyInput_AllowedWhenNoMinLength()
        {
            var rule = new RegexValidationRule { RegexType = RegexType.None };
            Assert.That(Validate(rule, "").IsValid, Is.True);
            Assert.That(Validate(rule, null).IsValid, Is.True);
        }

        [Test]
        public void EmptyInput_RejectedWhenMinLengthSet()
        {
            var rule = new RegexValidationRule { RegexType = RegexType.None, MinLength = 3 };
            Assert.That(Validate(rule, "").IsValid, Is.False, "必填项为空应失败");
        }

        [Test]
        public void MinLength_RejectsShortInput()
        {
            var rule = new RegexValidationRule { RegexType = RegexType.None, MinLength = 3 };
            Assert.That(Validate(rule, "ab").IsValid, Is.False);
            Assert.That(Validate(rule, "abc").IsValid, Is.True);
        }

        [Test]
        public void MaxLength_RejectsLongInput()
        {
            var rule = new RegexValidationRule { RegexType = RegexType.None, MaxLength = 5 };
            Assert.That(Validate(rule, "123456").IsValid, Is.False);
            Assert.That(Validate(rule, "12345").IsValid, Is.True);
        }

        [Test]
        public void CustomRegex_AppliesPattern()
        {
            var rule = new RegexValidationRule { RegexType = RegexType.Custom, Pattern = @"^\d+$" };
            Assert.That(Validate(rule, "123").IsValid, Is.True);
            Assert.That(Validate(rule, "abc").IsValid, Is.False);
        }

        [Test]
        public void CustomRegex_WithoutPatternIsUnlimited()
        {
            //未配置表达式时不应抛 ArgumentNullException（校验发生在每次键入）
            var rule = new RegexValidationRule { RegexType = RegexType.Custom, Pattern = null };
            Assert.That(Validate(rule, "anything").IsValid, Is.True);
            Assert.That(Validate(rule, "").IsValid, Is.True);
        }

        [Test]
        public void CustomErrorMessage_IsFormatted()
        {
            var rule = new RegexValidationRule
            {
                RegexType = RegexType.Custom,
                Pattern = @"^\d+$",
                ErrorMessage = "“{0}”不是有效数字"
            };
            var result = Validate(rule, "abc");
            Assert.That(result.IsValid, Is.False);
            Assert.That(result.ErrorContent.ToString(), Does.Contain("abc"));
        }

        [Test]
        public void NonStringInput_IsConvertedToText()
        {
            var rule = new RegexValidationRule { RegexType = RegexType.None, MinLength = 2 };
            Assert.That(Validate(rule, 123).IsValid, Is.True, "非字符串值应转成文本后按长度校验");
        }
    }
}
