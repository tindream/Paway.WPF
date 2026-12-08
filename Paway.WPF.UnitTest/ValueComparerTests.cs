using Xunit;
using System;

namespace Paway.WPF.UnitTest
{
    /// <summary>
    /// 值比较转换器的判定逻辑
    /// <para>界面上大量 Visibility/IsEnabled 绑定都落到这几个 Test 上，边界（null、DBNull、</para>
    /// <para>枚举位运算、多值分隔）必须逐个锁住。</para>
    /// </summary>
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
        [Fact]
        public void EqualTo_NullAndDbNullAreFalse()
        {
            Assert.False(ValueToTrue.Test(null, 1));
            Assert.False(ValueToTrue.Test(DBNull.Value, 1));
        }

        [Theory]
        [InlineData(1, 1, true)]
        [InlineData(2, 1, false)]
        public void EqualTo_ComparesEnumByValue(int value, int parameter, bool expected)
        {
            Assert.Equal(expected, ValueToTrue.Test((DayOfWeek)value, parameter));
        }

        [Theory]
        [InlineData("5", 5, true)]
        [InlineData(5, 5, true)]
        [InlineData("5", 6, false)]
        public void EqualTo_ComparesPlainValueByText(object value, object parameter, bool expected)
        {
            Assert.Equal(expected, ValueToTrue.Test(value, parameter));
        }
        #endregion

        #region ValueThanToTrue / ValueLessToTrue
        [Theory]
        [InlineData(5d, 3, true)]
        [InlineData(3d, 5, false)]
        [InlineData(5d, 5, false)]
        public void GreaterThan_ComparesNumbers(double value, object parameter, bool expected)
        {
            Assert.Equal(expected, ValueThanToTrue.Test(value, parameter));
        }

        [Fact]
        public void GreaterThan_NullIsFalse()
        {
            Assert.False(ValueThanToTrue.Test(null, 0));
            Assert.False(ValueThanToTrue.Test(DBNull.Value, 0));
        }

        [Theory]
        [InlineData(DayOfWeek.Monday, 0, true)]
        [InlineData(DayOfWeek.Monday, 1, false)]
        public void GreaterThan_ComparesEnumByValue(DayOfWeek value, int parameter, bool expected)
        {
            Assert.Equal(expected, ValueThanToTrue.Test(value, parameter));
        }

        [Theory]
        [InlineData(3d, 5, true)]
        [InlineData(5d, 3, false)]
        [InlineData(5d, 5, false)]
        public void LessThan_ComparesNumbers(double value, object parameter, bool expected)
        {
            Assert.Equal(expected, ValueLessToTrue.Test(value, parameter));
        }

        [Fact]
        public void LessThan_NullIsFalse()
        {
            Assert.False(ValueLessToTrue.Test(null, 0));
        }
        #endregion

        #region ValueUnionToTrue
        [Theory]
        [InlineData(Flag.A | Flag.C, 2, false)]
        [InlineData(Flag.A, 3, true)]
        [InlineData(Flag.B, 3, true)]
        public void Union_TrueWhenAnyBitMatches(Flag value, int parameter, bool expected)
        {
            Assert.Equal(expected, ValueUnionToTrue.Test(value, parameter));
        }

        [Fact]
        public void Union_NullAndNonEnumAreFalse()
        {
            Assert.False(ValueUnionToTrue.Test(null, 1));
            Assert.False(ValueUnionToTrue.Test(5, 1), "非枚举值不参与并集判定");
        }
        #endregion

        #region ValueMoreToTrue
        [Theory]
        [InlineData(Flag.A | Flag.B | Flag.C, 3, true)]
        [InlineData(Flag.A, 3, false)]
        public void More_TrueOnlyWhenAllBitsPresent(Flag value, int parameter, bool expected)
        {
            Assert.Equal(expected, ValueMoreToTrue.Test(value, parameter));
        }

        [Fact]
        public void More_NonEnumSplitsMultiValueParameter()
        {
            Assert.True(ValueMoreToTrue.Test("a|b", "b"));
            Assert.True(ValueMoreToTrue.Test("abc", "bc"), "单值参数走包含判断");
            Assert.False(ValueMoreToTrue.Test("abc", "zz"));
            Assert.False(ValueMoreToTrue.Test(null, "b"));
        }
        #endregion

        #region ValueToMoreTrue
        [Theory]
        [InlineData(Flag.A | Flag.B, 3, true)]
        [InlineData(Flag.A | Flag.B, 1, false)]
        public void ToMore_TrueWhenParameterIsSubsetOfValue(Flag value, int parameter, bool expected)
        {
            Assert.Equal(expected, ValueToMoreTrue.Test(value, parameter));
        }

        [Fact]
        public void ToMore_NonEnumComparesText()
        {
            Assert.True(ValueToMoreTrue.Test("5", "5"));
            Assert.False(ValueToMoreTrue.Test("5", "6"));
            Assert.False(ValueToMoreTrue.Test(null, "5"));
        }
        #endregion
    }
}
