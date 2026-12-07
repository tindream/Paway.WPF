using System.Windows;

namespace Paway.WPF.UnitTest.Infrastructure
{
    /// <summary>
    /// 测试宿主补充的主题参数
    /// <para>与 Paway.WPFTest 保持一致，覆盖库里的默认值，顺带验证这些键可被上层覆盖</para>
    /// </summary>
    internal static class TestResources
    {
        public static void Apply(Application app)
        {
            app.Resources["FocusBorderThickness"] = new Thickness(0);
            app.Resources["ScrollOpacity"] = 0.6d;
            app.Resources["MenuIconWidth"] = 24d;
        }
    }
}
