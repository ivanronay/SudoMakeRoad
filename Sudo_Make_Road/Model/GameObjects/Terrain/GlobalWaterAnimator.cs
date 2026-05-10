using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road.Model.GameObjects.Terrain
{
    public static class GlobalWaterAnimator
    {
        public static int CurrentFrame { get; private set; } = 0;
        private static double _timer = 0;

        public static void UpdateWater(double deltaTime)
        {
            _timer += deltaTime;

            // (total time * speed) % frameCount
            //CurrentFrame = (int)(_timer * 8.0) % 16;
            CurrentFrame = (int)(_timer * 6.0) % 8;
        }
    }
}
