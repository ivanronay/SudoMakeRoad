using Sudo_Make_Road.Model.Types;

namespace Sudo_Make_Road_UnitTests.Model.Types
{
    public class VectorTests
    {
        // ---------------------------------------------------------------
        // Construction & equality
        // ---------------------------------------------------------------

        [Fact]
        public void Constructor_SetsXAndY()
        {
            var v = new Vector<int>(3, 7);
            Assert.Equal(3, v.x);
            Assert.Equal(7, v.y);
        }

        [Fact]
        public void DefaultConstructor_IsZeroVector()
        {
            var v = new Vector<int>();
            Assert.Equal(0, v.x);
            Assert.Equal(0, v.y);
        }

        [Fact]
        public void Equality_SameValues_AreEqual()
        {
            var a = new Vector<int>(2, 5);
            var b = new Vector<int>(2, 5);
            Assert.Equal(a, b);
            Assert.True(a == b);
        }

        [Fact]
        public void Inequality_DifferentValues_AreNotEqual()
        {
            var a = new Vector<int>(1, 2);
            var b = new Vector<int>(3, 4);
            Assert.NotEqual(a, b);
            Assert.True(a != b);
        }

        // ---------------------------------------------------------------
        // Arithmetic operators
        // ---------------------------------------------------------------

        [Fact]
        public void Addition_TwoVectors_SumsComponents()
        {
            var a = new Vector<int>(1, 2);
            var b = new Vector<int>(3, 4);
            var result = a + b;
            Assert.Equal(new Vector<int>(4, 6), result);
        }

        [Fact]
        public void Subtraction_TwoVectors_SubtractsComponents()
        {
            var a = new Vector<int>(5, 7);
            var b = new Vector<int>(2, 3);
            var result = a - b;
            Assert.Equal(new Vector<int>(3, 4), result);
        }

        [Fact]
        public void Negation_FlipsSign()
        {
            var v = new Vector<int>(3, -4);
            var neg = -v;
            Assert.Equal(new Vector<int>(-3, 4), neg);
        }

        [Fact]
        public void ScalarMultiplication_ScalesComponents()
        {
            var v = new Vector<int>(2, 3);
            var result = v * 4;
            Assert.Equal(new Vector<int>(8, 12), result);
        }

        [Fact]
        public void ScalarMultiplication_Commutative()
        {
            var v = new Vector<int>(2, 3);
            Assert.Equal(v * 4, 4 * v);
        }

        [Fact]
        public void DotProduct_TwoVectors_IsCorrect()
        {
            var a = new Vector<int>(1, 2);
            var b = new Vector<int>(3, 4);
            int dot = a * b;
            Assert.Equal(11, dot); // 1*3 + 2*4 = 11
        }

        [Fact]
        public void Division_ScalesDown()
        {
            var v = new Vector<int>(6, 9);
            var result = v / 3;
            Assert.Equal(new Vector<int>(2, 3), result);
        }

        // ---------------------------------------------------------------
        // Norms
        // ---------------------------------------------------------------

        [Fact]
        public void OneNorm_IsAbsSumOfComponents()
        {
            var v = new Vector<int>(-3, 4);
            Assert.Equal(7, v.OneNorm());
        }

        [Fact]
        public void InfNorm_IsMaxAbsComponent()
        {
            var v = new Vector<int>(-3, 4);
            Assert.Equal(4, v.InfNorm());
        }

        [Fact]
        public void TwoNorm_IsEuclideanLength()
        {
            var v = new Vector<int>(3, 4);
            Assert.Equal(5.0, Vector.TwoNorm(v));
        }

        // ---------------------------------------------------------------
        // Static constants
        // ---------------------------------------------------------------

        [Fact]
        public void StaticZero_IsOrigin()
        {
            Assert.Equal(new Vector<int>(0, 0), Vector.ZERO);
        }

        [Fact]
        public void StaticDirections_ContainsFourEntries()
        {
            Assert.Equal(4, Vector.Directions.Length);
        }

        [Fact]
        public void StaticUp_IsNegativeY()
        {
            Assert.Equal(new Vector<int>(0, -1), Vector.UP);
        }

        // ---------------------------------------------------------------
        // Conversion utilities
        // ---------------------------------------------------------------

        [Fact]
        public void IntToDouble_ConvertsCorrectly()
        {
            var iv = new Vector<int>(2, 5);
            var dv = Vector.IntToDouble(iv);
            Assert.Equal(2.0, dv.x);
            Assert.Equal(5.0, dv.y);
        }

        [Fact]
        public void DoubleToInt_TruncatesCorrectly()
        {
            var dv = new Vector<double>(2.9, 4.1);
            var iv = Vector.DoubleToInt(dv);
            Assert.Equal(2, iv.x);
            Assert.Equal(4, iv.y);
        }

        // ---------------------------------------------------------------
        // Rotate90
        // ---------------------------------------------------------------

        [Fact]
        public void Rotate90_Right_RotatesClockwise()
        {
            var v = new Vector<int>(1, 0); // pointing right
            var rotated = v.Rotate90(toRight: true);
            Assert.Equal(new Vector<int>(0, 1), rotated);
        }

        [Fact]
        public void Rotate90_Left_RotatesCounterClockwise()
        {
            var v = new Vector<int>(1, 0);
            var rotated = v.Rotate90(toRight: false);
            Assert.Equal(new Vector<int>(0, -1), rotated);
        }

        // ---------------------------------------------------------------
        // ToString / Deconstruct
        // ---------------------------------------------------------------

        [Fact]
        public void ToString_FormatsCorrectly()
        {
            var v = new Vector<int>(3, 7);
            Assert.Equal("(3, 7)", v.ToString());
        }

        [Fact]
        public void Deconstruct_ExtractsComponents()
        {
            var v = new Vector<int>(4, 9);
            var (x, y) = v;
            Assert.Equal(4, x);
            Assert.Equal(9, y);
        }
    }
}
