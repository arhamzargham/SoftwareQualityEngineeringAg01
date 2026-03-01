using Xunit;
using SearchAlgorithms;

namespace SearchAlgorithms.Tests
{
    /// <summary>
    /// MC/DC-based test cases for LinearSearch.
    /// 
    /// Control Flow Graph — Decision Points:
    ///   D1: for-loop guard → i &lt; elemArray.Length
    ///   D2: if (elemArray[i] == key)
    ///
    /// MC/DC requires each condition to independently affect the decision.
    /// All-paths coverage ensures every branch is exercised.
    /// </summary>
    public class LinearSearchTests
    {
        private readonly LinearSearch _searcher = new LinearSearch();

        // ──────────────────────────────────────────────
        // PATH 1: Empty array → loop never entered
        // D1: i(0) < Length(0) is FALSE → return -1
        // Covers: D1 = false at entry
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_EmptyArray_ReturnsMinusOne()
        {
            int[] arr = { };
            int result = _searcher.Search(5, arr);
            Assert.Equal(-1, result);
        }

        // ──────────────────────────────────────────────
        // PATH 2: Single element, key found
        // D1: TRUE → D2: TRUE → return 0
        // Covers: D1 = true, D2 = true
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_SingleElement_Found_ReturnsZero()
        {
            int[] arr = { 42 };
            int result = _searcher.Search(42, arr);
            Assert.Equal(0, result);
        }

        // ──────────────────────────────────────────────
        // PATH 3: Single element, key not found
        // D1: TRUE → D2: FALSE → D1: FALSE → return -1
        // Covers: D2 = false, D1 toggling to false
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_SingleElement_NotFound_ReturnsMinusOne()
        {
            int[] arr = { 42 };
            int result = _searcher.Search(99, arr);
            Assert.Equal(-1, result);
        }

        // ──────────────────────────────────────────────
        // PATH 4: Key found at first position (index 0)
        // D1: TRUE → D2: TRUE at i=0 → return 0
        // Covers: Earliest possible match, minimal loop iterations
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_KeyAtFirstPosition_ReturnsZero()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            int result = _searcher.Search(10, arr);
            Assert.Equal(0, result);
        }

        // ──────────────────────────────────────────────
        // PATH 5: Key found at last position
        // D1: TRUE (multiple), D2: FALSE (multiple) → D2: TRUE at last index
        // Covers: Full traversal with late match
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_KeyAtLastPosition_ReturnsLastIndex()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            int result = _searcher.Search(50, arr);
            Assert.Equal(4, result);
        }

        // ──────────────────────────────────────────────
        // PATH 6: Key found at middle position
        // D1: TRUE (several), D2: FALSE (several) → D2: TRUE at mid
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_KeyAtMiddlePosition_ReturnsMiddleIndex()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            int result = _searcher.Search(30, arr);
            Assert.Equal(2, result);
        }

        // ──────────────────────────────────────────────
        // PATH 7: Key not found in multi-element array
        // D1: TRUE (all iterations), D2: FALSE (all iterations) → D1 = false → return -1
        // Covers: Complete traversal with no match
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_KeyNotInArray_ReturnsMinusOne()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            int result = _searcher.Search(25, arr);
            Assert.Equal(-1, result);
        }

        // ──────────────────────────────────────────────
        // PATH 8: Unsorted array — key found (order-independence test)
        // Linear search works regardless of element order
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_UnsortedArray_KeyFound_ReturnsCorrectIndex()
        {
            int[] arr = { 50, 10, 40, 20, 30 };
            int result = _searcher.Search(40, arr);
            Assert.Equal(2, result);
        }

        // ──────────────────────────────────────────────
        // PATH 9: Unsorted array — key not found (order-independence test)
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_UnsortedArray_KeyNotFound_ReturnsMinusOne()
        {
            int[] arr = { 50, 10, 40, 20, 30 };
            int result = _searcher.Search(99, arr);
            Assert.Equal(-1, result);
        }

        // ──────────────────────────────────────────────
        // PATH 10: Duplicate elements — returns first occurrence
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_DuplicateElements_ReturnsFirstOccurrence()
        {
            int[] arr = { 10, 20, 20, 30, 20 };
            int result = _searcher.Search(20, arr);
            Assert.Equal(1, result);
        }

        // ──────────────────────────────────────────────
        // MC/DC Summary:
        //   D1 (i < Length):
        //     TRUE  → any test entering the loop (PATH 2–10)
        //     FALSE → PATH 1 (empty), or loop exhaustion in PATH 3, 7, 9
        //
        //   D2 (elemArray[i] == key):
        //     TRUE  → PATH 2, 4, 5, 6, 8, 10
        //     FALSE → PATH 3, 7, 9
        // ──────────────────────────────────────────────
    }
}
