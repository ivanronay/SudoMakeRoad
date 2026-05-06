using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sudo_Make_Road.Model.GameObjects.Terrain
{
    public static class GlobalForestAnimator
    {
        public static int CurrentFrame { get; private set; } = 0;

        public static void UpdateForest(double totalGameTimeSeconds)
        {
            // (total time * speed) % frameCount
            CurrentFrame = (int)(totalGameTimeSeconds * 5.0) % 6;
        }
    }
}
