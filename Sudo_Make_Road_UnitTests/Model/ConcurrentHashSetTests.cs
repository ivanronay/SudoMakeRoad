using BlahBlah.Utilities;

namespace Sudo_Make_Road_UnitTests.Model
{
    /// <summary>
    /// Tests for ConcurrentHashSet&lt;T&gt;:
    ///   - TryAdd: adds new element, rejects duplicate
    ///   - Contains: finds existing / misses absent element
    ///   - TryRemove: removes existing, returns false for absent
    ///   - Clear: empties the set
    ///   - Count: accurate after mutations
    ///   - Dispose: safe to call multiple times
    /// </summary>
    public class ConcurrentHashSetTests
    {
        // ---------------------------------------------------------------
        // TryAdd
        // ---------------------------------------------------------------

        [Fact]
        public void TryAdd_NewElement_ReturnsTrue()
        {
            using var set = new ConcurrentHashSet<int>();
            Assert.True(set.TryAdd(1));
        }

        [Fact]
        public void TryAdd_DuplicateElement_ReturnsFalse()
        {
            using var set = new ConcurrentHashSet<int>();
            set.TryAdd(42);
            Assert.False(set.TryAdd(42));
        }

        [Fact]
        public void TryAdd_MultipleDistinct_AllSucceed()
        {
            using var set = new ConcurrentHashSet<string>();
            Assert.True(set.TryAdd("a"));
            Assert.True(set.TryAdd("b"));
            Assert.True(set.TryAdd("c"));
        }

        // ---------------------------------------------------------------
        // Contains
        // ---------------------------------------------------------------

        [Fact]
        public void Contains_AddedElement_ReturnsTrue()
        {
            using var set = new ConcurrentHashSet<int>();
            set.TryAdd(7);
            Assert.True(set.Contains(7));
        }

        [Fact]
        public void Contains_AbsentElement_ReturnsFalse()
        {
            using var set = new ConcurrentHashSet<int>();
            Assert.False(set.Contains(99));
        }

        [Fact]
        public void Contains_AfterRemoval_ReturnsFalse()
        {
            using var set = new ConcurrentHashSet<int>();
            set.TryAdd(5);
            set.TryRemove(5);
            Assert.False(set.Contains(5));
        }

        // ---------------------------------------------------------------
        // TryRemove
        // ---------------------------------------------------------------

        [Fact]
        public void TryRemove_ExistingElement_ReturnsTrue()
        {
            using var set = new ConcurrentHashSet<int>();
            set.TryAdd(10);
            Assert.True(set.TryRemove(10));
        }

        [Fact]
        public void TryRemove_AbsentElement_ReturnsFalse()
        {
            using var set = new ConcurrentHashSet<int>();
            Assert.False(set.TryRemove(10));
        }

        [Fact]
        public void TryRemove_ElementIsGoneAfterRemoval()
        {
            using var set = new ConcurrentHashSet<string>();
            set.TryAdd("hello");
            set.TryRemove("hello");
            Assert.Equal(0, set.Count);
        }

        // ---------------------------------------------------------------
        // Clear
        // ---------------------------------------------------------------

        [Fact]
        public void Clear_EmptiesSet()
        {
            using var set = new ConcurrentHashSet<int>();
            set.TryAdd(1);
            set.TryAdd(2);
            set.TryAdd(3);
            set.Clear();
            Assert.Equal(0, set.Count);
        }

        [Fact]
        public void Clear_OnEmptySet_DoesNotThrow()
        {
            using var set = new ConcurrentHashSet<int>();
            var ex = Record.Exception(() => set.Clear());
            Assert.Null(ex);
        }

        // ---------------------------------------------------------------
        // Count
        // ---------------------------------------------------------------

        [Fact]
        public void Count_InitiallyZero()
        {
            using var set = new ConcurrentHashSet<int>();
            Assert.Equal(0, set.Count);
        }

        [Fact]
        public void Count_IncreasesOnAdd()
        {
            using var set = new ConcurrentHashSet<int>();
            set.TryAdd(1);
            set.TryAdd(2);
            Assert.Equal(2, set.Count);
        }

        [Fact]
        public void Count_DecreasesOnRemove()
        {
            using var set = new ConcurrentHashSet<int>();
            set.TryAdd(1);
            set.TryAdd(2);
            set.TryRemove(1);
            Assert.Equal(1, set.Count);
        }

        [Fact]
        public void Count_DuplicateAdd_DoesNotIncrease()
        {
            using var set = new ConcurrentHashSet<int>();
            set.TryAdd(1);
            set.TryAdd(1);
            Assert.Equal(1, set.Count);
        }

        // ---------------------------------------------------------------
        // Dispose
        // ---------------------------------------------------------------

        [Fact]
        public void Dispose_CalledOnce_DoesNotThrow()
        {
            var set = new ConcurrentHashSet<int>();
            var ex = Record.Exception(() => set.Dispose());
            Assert.Null(ex);
        }

        [Fact]
        public void Dispose_CalledTwice_DoesNotThrow()
        {
            var set = new ConcurrentHashSet<int>();
            set.Dispose();
            // Second dispose should not throw
            var ex = Record.Exception(() => set.Dispose());
            Assert.Null(ex);
        }
    }
}
