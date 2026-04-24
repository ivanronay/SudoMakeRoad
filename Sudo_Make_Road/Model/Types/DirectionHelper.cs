using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road.Model.Types
{
    public enum AnimState { Idle, Driving, Turning, Loading }
    public enum Direction { North, East, South, West }

    // 8 possible turns on a grid
    public enum TurnType
    {
        None, N_to_E, N_to_W, E_to_N, E_to_S, S_to_E, S_to_W, W_to_N, W_to_S
    }

    public static class DirectionHelper
    {
        // Converts facing vector to 4-way direction
        public static Direction GetDirection(Vector<double> dir)
        {
            if (Math.Abs(dir.x) > Math.Abs(dir.y))
                return dir.x > 0 ? Direction.East : Direction.West;
            return dir.y > 0 ? Direction.South : Direction.North;
        }

        public static TurnType GetTurn(Direction from, Direction to)
        {
            if (from == Direction.North && to == Direction.East) return TurnType.N_to_E;
            if (from == Direction.North && to == Direction.West) return TurnType.N_to_W;
            if (from == Direction.East && to == Direction.North) return TurnType.E_to_N;
            if (from == Direction.East && to == Direction.South) return TurnType.E_to_S;
            if (from == Direction.South && to == Direction.East) return TurnType.S_to_E;
            if (from == Direction.South && to == Direction.West) return TurnType.S_to_W;
            if (from == Direction.West && to == Direction.North) return TurnType.W_to_N;
            if (from == Direction.West && to == Direction.South) return TurnType.W_to_S;
            return TurnType.None;
        }
    }
}
