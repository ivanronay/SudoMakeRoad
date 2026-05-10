using Sudo_Make_Road.Model.GameObjects.Buildings;

namespace Sudo_Make_Road_UnitTests.Model.GameObjects.Buildings
{
    /// <summary>
    /// Tests for GarageAnimator:
    ///   - Initial state (frame 0, closed)
    ///   - Opening sequence: 0 -> 1 -> 2 -> 3 (locks at 3 = Fully Open)
    ///   - Closing sequence: any -> 4 -> 5 -> 0 (locks at 0 = Fully Closed)
    ///   - Time-based frame advance (TIME_PER_FRAME = 0.15s)
    ///   - No advance when already at target frame
    /// </summary>
    public class GarageAnimatorTests
    {
        // ---------------------------------------------------------------
        // Initial state
        // ---------------------------------------------------------------

        [Fact]
        public void InitialFrame_IsZero()
        {
            var anim = new GarageAnimator();
            Assert.Equal(0, anim.CurrentFrame);
        }

        // ---------------------------------------------------------------
        // Opening sequence
        // ---------------------------------------------------------------

        [Fact]
        public void Update_Open_AfterOneInterval_FrameBecomesOne()
        {
            var anim = new GarageAnimator();
            anim.Update(0.15, shouldBeOpen: true);
            Assert.Equal(1, anim.CurrentFrame);
        }

        [Fact]
        public void Update_Open_AfterTwoIntervals_FrameBecomesTwo()
        {
            var anim = new GarageAnimator();
            anim.Update(0.15, shouldBeOpen: true);
            anim.Update(0.15, shouldBeOpen: true);
            Assert.Equal(2, anim.CurrentFrame);
        }

        [Fact]
        public void Update_Open_AfterThreeIntervals_FrameBecomesThree()
        {
            var anim = new GarageAnimator();
            anim.Update(0.15, shouldBeOpen: true);
            anim.Update(0.15, shouldBeOpen: true);
            anim.Update(0.15, shouldBeOpen: true);
            Assert.Equal(3, anim.CurrentFrame);
        }

        [Fact]
        public void Update_Open_AlreadyAtFrameThree_DoesNotAdvance()
        {
            // Open it fully first
            var anim = new GarageAnimator();
            anim.Update(0.15, shouldBeOpen: true);
            anim.Update(0.15, shouldBeOpen: true);
            anim.Update(0.15, shouldBeOpen: true);
            Assert.Equal(3, anim.CurrentFrame);

            // Additional updates should not change the frame
            anim.Update(1.0, shouldBeOpen: true);
            Assert.Equal(3, anim.CurrentFrame);
        }

        // ---------------------------------------------------------------
        // Closing sequence
        // ---------------------------------------------------------------

        [Fact]
        public void Update_Close_FromFrameThree_AdvancesToFrameFour()
        {
            var anim = new GarageAnimator();
            // Open fully
            anim.Update(0.15, shouldBeOpen: true);
            anim.Update(0.15, shouldBeOpen: true);
            anim.Update(0.15, shouldBeOpen: true);
            Assert.Equal(3, anim.CurrentFrame);

            // Start closing
            anim.Update(0.15, shouldBeOpen: false);
            Assert.Equal(4, anim.CurrentFrame);
        }

        [Fact]
        public void Update_Close_FrameFour_AdvancesToFrameFive()
        {
            var anim = new GarageAnimator();
            // Open then start closing to get to frame 4
            anim.Update(0.15, shouldBeOpen: true);
            anim.Update(0.15, shouldBeOpen: true);
            anim.Update(0.15, shouldBeOpen: true);
            anim.Update(0.15, shouldBeOpen: false); // -> 4

            anim.Update(0.15, shouldBeOpen: false);
            Assert.Equal(5, anim.CurrentFrame);
        }

        [Fact]
        public void Update_Close_FrameFive_AdvancesToFrameZero()
        {
            var anim = new GarageAnimator();
            // Open then close fully
            anim.Update(0.15, shouldBeOpen: true);
            anim.Update(0.15, shouldBeOpen: true);
            anim.Update(0.15, shouldBeOpen: true);
            anim.Update(0.15, shouldBeOpen: false); // -> 4
            anim.Update(0.15, shouldBeOpen: false); // -> 5
            anim.Update(0.15, shouldBeOpen: false); // -> 0

            Assert.Equal(0, anim.CurrentFrame);
        }

        [Fact]
        public void Update_Close_AlreadyAtFrameZero_DoesNotAdvance()
        {
            var anim = new GarageAnimator();
            Assert.Equal(0, anim.CurrentFrame);

            // Should stay at 0 even with a large delta
            anim.Update(1.0, shouldBeOpen: false);
            Assert.Equal(0, anim.CurrentFrame);
        }

        // ---------------------------------------------------------------
        // Timer accumulation (frame should NOT advance before 0.15s)
        // ---------------------------------------------------------------

        [Fact]
        public void Update_Open_InsufficientDeltaTime_FrameStaysZero()
        {
            var anim = new GarageAnimator();
            anim.Update(0.10, shouldBeOpen: true); // < 0.15 → should NOT advance
            Assert.Equal(0, anim.CurrentFrame);
        }

        [Fact]
        public void Update_Open_ExactlyAtInterval_FrameAdvances()
        {
            var anim = new GarageAnimator();
            anim.Update(0.15, shouldBeOpen: true);
            Assert.Equal(1, anim.CurrentFrame);
        }

        [Fact]
        public void Update_Open_TimerCarriesOverBetweenCalls()
        {
            // Two calls that together exceed the interval
            var anim = new GarageAnimator();
            anim.Update(0.08, shouldBeOpen: true); // 0.08 – not enough
            Assert.Equal(0, anim.CurrentFrame);
            anim.Update(0.08, shouldBeOpen: true); // 0.16 total → advances
            Assert.Equal(1, anim.CurrentFrame);
        }
    }
}
