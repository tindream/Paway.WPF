using NUnit.Framework;
using System;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// 值比较转换器的判定逻辑
    /// <para>界面上大量 Visibility/IsEnabled 绑定都落到这几个 Test 上，边界（null、DBNull、</para>
    /// <para>枚举位运算、多值分隔）必须逐个锁住。</para>
    /// </summary>
    [TestFixture]
    public class ValueComparerTests
    {
        [Flags]
        public enum Flag
        {
            None = 0,
            A = 1,
            B = 2,
            C = 4
        }

        #region ValueToTrue
        [Test]
        public void EqualTo_NullAndDbNullAreFalse()
        {
            Assert.That(ValueToTrue.Test(null, 1), Is.False);
            Assert.That(ValueToTrue.Test(DBNull.Value, 1), Is.False);
        }

        [TestCase(1, 1, true)]
        [TestCase(2, 1, false)]
        public void EqualTo_ComparesEnumByValue(int value, int parameter, bool expected)
        {
            Assert.That(ValueToTrue.Test((DayOfWeek)value, parameter), Is.EqualTo(expected));
        }

        [TestCase("5", 5, true)]
        [TestCase(5, 5, true)]
        [TestCase("5", 6, false)]
        public void EqualTo_ComparesPlainValueByText(object value, object parameter, bool expected)
        {
            Assert.That(ValueToTrue.Test(value, parameter), Is.EqualTo(expected));
        }
        #endregion

        #region ValueThanToTrue / ValueLessToTrue
        [TestCase(5d, 3, true)]
        [TestCase(3d, 5, false)]
        [TestCase(5d, 5, false)]
        public void GreaterThan_ComparesNumbers(double value, object parameter, bool expected)
        {
            Assert.That(ValueThanToTrue.Test(value, parameter), Is.EqualTo(expected));
        }

        [Test]
        public void GreaterThan_NullIsFalse()
        {
            Assert.That(ValueThanToTrue.Test(null, 0), Is.False);
            Assert.That(ValueThanToTrue.Test(DBNull.Value, 0), Is.False);
        }

        [TestCase(DayOfWeek.Monday, 0, true)]
        [TestCase(DayOfWeek.Monday, 1, false)]
        public void GreaterThan_ComparesEnumByValue(DayOfWeek value, int parameter, bool expected)
        {
            Assert.That(ValueThanToTrue.Test(value, parameter), Is.EqualTo(expected));
        }

        [TestCase(3d, 5, true)]
        [TestCase(5d, 3, false)]
        [TestCase(5d, 5, false)]
        public void LessThan_ComparesNumbers(double value, object parameter, bool expected)
        {
            Assert.That(ValueLessToTrue.Test(value, parameter), Is.EqualTo(expected));
        }

        [Test]
        public void LessThan_NullIsFalse()
        {
            Assert.That(ValueLessToTrue.Test(null, 0), Is.False);
        }
        #endregion

        #region ValueUnionToTrue
        [TestCase(Flag.A | Flag.C, 2, false)]
        [TestCase(Flag.A, 3, true)]
        [TestCase(Flag.B, 3, true)]
        public void Union_TrueWhenAnyBitMatches(Flag value, int parameter, bool expected)
        {
            Assert.That(ValueUnionToTrue.Test(value, parameter), Is.EqualTo(expected));
        }

        [Test]
        public void Union_NullAndNonEnumAreFalse()
        {
            Assert.That(ValueUnionToTrue.Test(null, 1), Is.False);
            Assert.That(ValueUnionToTrue.Test(5, 1), Is.False, "非枚举值不参与并集判定");
        }
        #endregion

        #region ValueMoreToTrue
        [TestCase(Flag.A | Flag.B | Flag.C, 3, true)]
        [TestCase(Flag.A, 3, false)]
        public void More_TrueOnlyWhenAllBitsPresent(Flag value, int parameter, bool expected)
        {
            Assert.That(ValueMoreToTrue.Test(value, parameter), Is.EqualTo(expected));
        }

        [Test]
        public void More_NonEnumSplitsMultiValueParameter()
        {
            Assert.That(ValueMoreToTrue.Test("a|b", "b"), Is.True);
            Assert.That(ValueMoreToTrue.Test("abc", "bc"), Is.True, "单值参数走包含判断");
            Assert.That(ValueMoreToTrue.Test("abc", "zz"), Is.False);
            Assert.That(ValueMoreToTrue.Test(null, "b"), Is.False);
        }
        #endregion

        #region ValueToMoreTrue
        [TestCase(Flag.A | Flag.B, 3, true)]
        [TestCase(Flag.A | Flag.B, 1, false)]
        public void ToMore_TrueWhenParameterIsSubsetOfValue(Flag value, int parameter, bool expected)
        {
            Assert.That(ValueToMoreTrue.Test(value, parameter), Is.EqualTo(expected));
        }

        [Test]
        public void ToMore_NonEnumComparesText()
        {
            Assert.That(ValueToMoreTrue.Test("5", "5"), Is.True);
            Assert.That(ValueToMoreTrue.Test("5", "6"), Is.False);
            Assert.That(ValueToMoreTrue.Test(null, "5"), Is.False);
        }
        #endregion
    }
}
