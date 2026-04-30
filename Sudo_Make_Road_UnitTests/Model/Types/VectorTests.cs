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

        // ---------------------------------------------------------------
        // dot instance method
        // ---------------------------------------------------------------

        [Fact]
        public void Dot_TwoVectors_IsCorrect()
        {
            var a = new Vector<int>(2, 3);
            var b = new Vector<int>(4, 5);
            Assert.Equal(23, a.dot(b)); // 2*4 + 3*5
        }

        // ---------------------------------------------------------------
        // TwoNormSquared
        // ---------------------------------------------------------------

        [Fact]
        public void TwoNormSquared_Double_IsCorrect()
        {
            var v = new Vector<double>(3.0, 4.0);
            Assert.Equal(25.0, Vector.TwoNormSquared(v));
        }

        [Fact]
        public void TwoNormSquared_Int_IsCorrect()
        {
            var v = new Vector<int>(3, 4);
            Assert.Equal(25.0, Vector.TwoNormSquared(v));
        }

        // ---------------------------------------------------------------
        // PNorm
        // ---------------------------------------------------------------

        [Fact]
        public void PNorm_P1_EqualsManhattanNorm()
        {
            var v = new Vector<double>(3.0, 4.0);
            Assert.Equal(7.0, Vector.PNorm(1, v), precision: 10);
        }

        [Fact]
        public void PNorm_P2_EqualsEuclideanNorm()
        {
            var v = new Vector<double>(3.0, 4.0);
            Assert.Equal(5.0, Vector.PNorm(2, v), precision: 10);
        }

        // ---------------------------------------------------------------
        // FromPolar
        // ---------------------------------------------------------------

        [Fact]
        public void FromPolar_Angle0_PointsRight()
        {
            var v = Vector.FromPolar(0.0, 1.0);
            Assert.Equal(1.0, v.x, precision: 10);
            Assert.Equal(0.0, v.y, precision: 10);
        }

        // ---------------------------------------------------------------
        // Rotate (static double vector)
        // ---------------------------------------------------------------

        [Fact]
        public void Rotate_By90Degrees_RotatesVector()
        {
            var v = new Vector<double>(1.0, 0.0);
            var rotated = Vector.Rotate(v, Math.PI / 2);
            Assert.Equal(0.0, rotated.x, precision: 10);
            Assert.Equal(1.0, rotated.y, precision: 10);
        }

        // ---------------------------------------------------------------
        // IntToFloat / FloatToInt
        // ---------------------------------------------------------------

        [Fact]
        public void IntToFloat_ConvertsCorrectly()
        {
            var iv = new Vector<int>(3, 7);
            var fv = Vector.IntToFloat(iv);
            Assert.Equal(3.0f, fv.x);
            Assert.Equal(7.0f, fv.y);
        }

        [Fact]
        public void FloatToInt_TruncatesCorrectly()
        {
            var fv = new Vector<float>(3.9f, 5.1f);
            var iv = Vector.FloatToInt(fv);
            Assert.Equal(3, iv.x);
            Assert.Equal(5, iv.y);
        }

        // ---------------------------------------------------------------
        // FloatToDouble / DoubleToFloat
        // ---------------------------------------------------------------

        [Fact]
        public void FloatToDouble_ConvertsCorrectly()
        {
            var fv = new Vector<float>(2.5f, 4.5f);
            var dv = Vector.FloatToDouble(fv);
            Assert.Equal(2.5, dv.x, precision: 5);
            Assert.Equal(4.5, dv.y, precision: 5);
        }

        [Fact]
        public void DoubleToFloat_ConvertsCorrectly()
        {
            var dv = new Vector<double>(1.5, 2.5);
            var fv = Vector.DoubleToFloat(dv);
            Assert.Equal(1.5f, fv.x);
            Assert.Equal(2.5f, fv.y);
        }

        // ---------------------------------------------------------------
        // FromConnection
        // ---------------------------------------------------------------

        [Fact]
        public void FromConnection_Up_ReturnsUpVector()
        {
            var v = Vector.FromConnection(Sudo_Make_Road.Model.Types.Enums.Connection.UP);
            Assert.Equal(Vector.UP, v);
        }

        [Fact]
        public void FromConnection_Right_ReturnsRightVector()
        {
            var v = Vector.FromConnection(Sudo_Make_Road.Model.Types.Enums.Connection.RIGHT);
            Assert.Equal(Vector.RIGHT, v);
        }

        [Fact]
        public void FromConnection_UpAndDown_ReturnZeroYComponent()
        {
            // UP cancels DOWN: y-1 + y+1 = 0
            var v = Vector.FromConnection(
                Sudo_Make_Road.Model.Types.Enums.Connection.UP |
                Sudo_Make_Road.Model.Types.Enums.Connection.DOWN);
            Assert.Equal(0, v.y);
        }

        // ---------------------------------------------------------------
        // Equals / GetHashCode
        // ---------------------------------------------------------------

        [Fact]
        public void Equals_Null_ReturnsFalse()
        {
            var v = new Vector<int>(1, 2);
            Assert.False(v.Equals(null));
        }

        [Fact]
        public void Equals_DifferentType_ReturnsFalse()
        {
            var v = new Vector<int>(1, 2);
            Assert.False(v.Equals("not a vector"));
        }

        [Fact]
        public void GetHashCode_EqualVectors_SameHash()
        {
            var a = new Vector<int>(3, 4);
            var b = new Vector<int>(3, 4);
            Assert.Equal(a.GetHashCode(), b.GetHashCode());
        }

        // ---------------------------------------------------------------
        // TwoNorm overloads (float)
        // ---------------------------------------------------------------

        [Fact]
        public void TwoNorm_FloatVector_IsCorrect()
        {
            var v = new Vector<float>(3.0f, 4.0f);
            Assert.Equal(5.0, Vector.TwoNorm(v), precision: 10);
        }
    }
}
