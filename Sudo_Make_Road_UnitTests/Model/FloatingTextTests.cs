using Sudo_Make_Road.Model.Types;
using Sudo_Make_Road.Model.Visuals;
using System.Windows.Media;

namespace Sudo_Make_Road_UnitTests.Model
{
    /// <summary>
    /// Tests for FloatingText:
    ///   - Constructor sets Position, Text, Color correctly
    ///   - Default values for Opacity, LifeTime, Age, VelocityY
    ///   - Properties are mutable after construction
    /// </summary>
    public class FloatingTextTests
    {
        private static readonly Brush TestBrush = Brushes.Red;

        // ---------------------------------------------------------------
        // Constructor
        // ---------------------------------------------------------------

        [Fact]
        public void Constructor_SetsPosition()
        {
            var pos = new Vector<double>(3.5, 7.2);
            var ft = new FloatingText(pos, "hello", TestBrush);
            Assert.Equal(3.5, ft.Position.x);
            Assert.Equal(7.2, ft.Position.y);
        }

        [Fact]
        public void Constructor_SetsText()
        {
            var ft = new FloatingText(new Vector<double>(0, 0), "test text", TestBrush);
            Assert.Equal("test text", ft.Text);
        }

        [Fact]
        public void Constructor_SetsColor()
        {
            var ft = new FloatingText(new Vector<double>(0, 0), "x", TestBrush);
            Assert.Same(TestBrush, ft.Color);
        }

        // ---------------------------------------------------------------
        // Default values
        // ---------------------------------------------------------------

        [Fact]
        public void DefaultOpacity_IsOne()
        {
            var ft = new FloatingText(new Vector<double>(0, 0), "x", TestBrush);
            Assert.Equal(1.0, ft.Opacity);
        }

        [Fact]
        public void DefaultLifeTime_IsOnePointFive()
        {
            var ft = new FloatingText(new Vector<double>(0, 0), "x", TestBrush);
            Assert.Equal(1.5, ft.LifeTime);
        }

        [Fact]
        public void DefaultAge_IsZero()
        {
            var ft = new FloatingText(new Vector<double>(0, 0), "x", TestBrush);
            Assert.Equal(0.0, ft.Age);
        }

        [Fact]
        public void DefaultVelocityY_IsNegativeOne()
        {
            var ft = new FloatingText(new Vector<double>(0, 0), "x", TestBrush);
            Assert.Equal(-1.0, ft.VelocityY);
        }

        // ---------------------------------------------------------------
        // Mutability
        // ---------------------------------------------------------------

        [Fact]
        public void Opacity_CanBeChanged()
        {
            var ft = new FloatingText(new Vector<double>(0, 0), "x", TestBrush);
            ft.Opacity = 0.5;
            Assert.Equal(0.5, ft.Opacity);
        }

        [Fact]
        public void Age_CanBeIncremented()
        {
            var ft = new FloatingText(new Vector<double>(0, 0), "x", TestBrush);
            ft.Age += 0.1;
            Assert.Equal(0.1, ft.Age, precision: 10);
        }
    }
}
