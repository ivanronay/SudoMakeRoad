using Sudo_Make_Road.Model.GameObjects.Terrain;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Terrain
{
    /// <summary>
    /// Tests for GlobalForestAnimator (static class):
    ///   - Initial frame is 0
    ///   - Frame is computed as (int)(totalGameTimeSeconds * 5.0) % 6
    ///   - Frame wraps correctly at the 6-frame boundary
    ///   - Frame updates correctly with various time values
    /// </summary>
    public class GlobalForestAnimatorTests
    {
        // ---------------------------------------------------------------
        // Initial state
        // ---------------------------------------------------------------

        [Fact]
        public void InitialFrame_IsZero()
        {
            GlobalForestAnimator.UpdateForest(0.0);
            Assert.Equal(0, GlobalForestAnimator.CurrentFrame);
        }

        // ---------------------------------------------------------------
        // Frame calculation
        // ---------------------------------------------------------------

        [Fact]
        public void UpdateForest_AtZeroSeconds_FrameIsZero()
        {
            GlobalForestAnimator.UpdateForest(0.0);
            Assert.Equal(0, GlobalForestAnimator.CurrentFrame);
        }

        [Fact]
        public void UpdateForest_AtPointTwoSeconds_FrameIsOne()
        {
            // (int)(0.2 * 5.0) % 6 = (int)1.0 % 6 = 1
            GlobalForestAnimator.UpdateForest(0.2);
            Assert.Equal(1, GlobalForestAnimator.CurrentFrame);
        }

        [Fact]
        public void UpdateForest_AtPointFourSeconds_FrameIsTwo()
        {
            // (int)(0.4 * 5.0) % 6 = (int)2.0 % 6 = 2
            GlobalForestAnimator.UpdateForest(0.4);
            Assert.Equal(2, GlobalForestAnimator.CurrentFrame);
        }

        [Fact]
        public void UpdateForest_AtOneSecond_FrameWrapsCorrectly()
        {
            // (int)(1.0 * 5.0) % 6 = 5 % 6 = 5
            GlobalForestAnimator.UpdateForest(1.0);
            Assert.Equal(5, GlobalForestAnimator.CurrentFrame);
        }

        [Fact]
        public void UpdateForest_AtOnePointTwoSeconds_FrameWrapsToZero()
        {
            // (int)(1.2 * 5.0) % 6 = (int)6.0 % 6 = 0
            GlobalForestAnimator.UpdateForest(1.2);
            Assert.Equal(0, GlobalForestAnimator.CurrentFrame);
        }

        [Fact]
        public void UpdateForest_FrameIsAlwaysInRange()
        {
            // Verify the frame is always 0-5 for various time inputs
            double[] times = { 0.0, 0.5, 1.0, 1.5, 2.0, 10.0, 99.99 };
            foreach (double t in times)
            {
                GlobalForestAnimator.UpdateForest(t);
                Assert.InRange(GlobalForestAnimator.CurrentFrame, 0, 5);
            }
        }

        [Fact]
        public void UpdateForest_LargeTime_StillInRange()
        {
            GlobalForestAnimator.UpdateForest(1000.0);
            Assert.InRange(GlobalForestAnimator.CurrentFrame, 0, 5);
        }
    }
}
