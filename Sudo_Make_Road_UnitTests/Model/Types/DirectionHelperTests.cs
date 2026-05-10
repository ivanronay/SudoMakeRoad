using Sudo_Make_Road.Model.Types;
using Xunit;

namespace Sudo_Make_Road_UnitTests.Model.Types
{
    public class DirectionHelperTests
    {
        [Theory]
        [InlineData(1.0, 0.0, Direction.East)]
        [InlineData(-1.0, 0.0, Direction.West)]
        [InlineData(0.0, 1.0, Direction.South)]
        [InlineData(0.0, -1.0, Direction.North)]
        [InlineData(2.0, 1.0, Direction.East)]  // |x| > |y|, x > 0
        [InlineData(-2.0, 1.0, Direction.West)] // |x| > |y|, x < 0
        [InlineData(1.0, 2.0, Direction.South)] // |y| > |x|, y > 0
        [InlineData(1.0, -2.0, Direction.North)]// |y| > |x|, y < 0
        public void GetDirection_ReturnsCorrectDirection(double x, double y, Direction expected)
        {
            var vector = new Vector<double>(x, y);
            Direction actual = DirectionHelper.GetDirection(vector);
            Assert.Equal(expected, actual);
        }

        [Theory]
        [InlineData(Direction.North, Direction.East, TurnType.N_to_E)]
        [InlineData(Direction.North, Direction.West, TurnType.N_to_W)]
        [InlineData(Direction.East, Direction.North, TurnType.E_to_N)]
        [InlineData(Direction.East, Direction.South, TurnType.E_to_S)]
        [InlineData(Direction.South, Direction.East, TurnType.S_to_E)]
        [InlineData(Direction.South, Direction.West, TurnType.S_to_W)]
        [InlineData(Direction.West, Direction.North, TurnType.W_to_N)]
        [InlineData(Direction.West, Direction.South, TurnType.W_to_S)]
        [InlineData(Direction.North, Direction.North, TurnType.None)] // Straight or invalid
        [InlineData(Direction.North, Direction.South, TurnType.None)] // U-turn
        public void GetTurn_ReturnsCorrectTurnType(Direction from, Direction to, TurnType expected)
        {
            TurnType actual = DirectionHelper.GetTurn(from, to);
            Assert.Equal(expected, actual);
        }
    }
}
