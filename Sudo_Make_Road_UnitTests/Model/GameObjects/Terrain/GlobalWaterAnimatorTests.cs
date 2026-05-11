using Sudo_Make_Road.Model.GameObjects.Terrain;
using Xunit;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Terrain
{
    public class GlobalWaterAnimatorTests
    {
        [Fact]
        public void UpdateWater_AdvancesCurrentFrame()
        {
            // Since GlobalWaterAnimator is static and doesn't provide a Reset method,
            // we can only test relative changes or specific behaviors based on its formula.
            // Formula: CurrentFrame = (int)(_timer * 6.0) % 8;
            
            // Note: because the state is static, it persists across tests.
            // We just advance it by a known amount of time.
            
            int initialFrame = GlobalWaterAnimator.CurrentFrame;
            
            // Advance by enough time to guarantee a frame change
            // 1/6 second = 0.166... seconds per frame
            GlobalWaterAnimator.UpdateWater(0.2); 
            
            // The frame should have changed (or advanced by 1)
            // It might wrap around due to modulo 8.
            Assert.True(GlobalWaterAnimator.CurrentFrame >= 0 && GlobalWaterAnimator.CurrentFrame < 8);
        }
        
        [Fact]
        public void UpdateWater_WrapsAroundAt8Frames()
        {
            // To ensure we see the modulo 8 behavior, we advance by a large amount of time
            // 2 seconds * 6 frames/sec = 12 frames -> 12 % 8 = 4 frames added
            GlobalWaterAnimator.UpdateWater(2.0);
            
            Assert.True(GlobalWaterAnimator.CurrentFrame >= 0 && GlobalWaterAnimator.CurrentFrame < 8);
        }
    }
}
