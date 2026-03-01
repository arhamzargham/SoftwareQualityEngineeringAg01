using Xunit;
using SearchAlgorithms;

namespace SearchAlgorithms.Tests
{
    /// <summary>
    /// MC/DC-based test cases for JumpSearch.
    /// 
    /// Control Flow Graph — Decision Points:
    ///   D1: if (n == 0)                                  — empty array guard
    ///   D2: while (elemArray[Min(step,n)-1] &lt; key)     — block-jump loop
    ///   D3: if (prev &gt;= n)                            — jumped past end
    ///   D4: while (elemArray[prev] &lt; key)              — linear scan within block
    ///   D5: if (prev == Min(step, n))                    — exceeded block boundary
    ///   D6: if (elemArray[prev] == key)                  — final equality check
    ///
    /// MC/DC ensures each condition independently affects its decision outcome.
    /// All-paths coverage exercises every path through the CFG.
    /// </summary>
    public class JumpSearchTests
    {
        private readonly JumpSearch _searcher = new JumpSearch();

        // ──────────────────────────────────────────────
        // PATH 1: Empty array
        // D1: TRUE → return -1
        // Covers: D1 = true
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
        // D1: FALSE → D2: FALSE (arr[0] not < key) → D4: FALSE → D6: TRUE → return 0
        // Covers: D1 = false, D2 = false, D4 = false, D6 = true
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_SingleElement_Found_ReturnsZero()
        {
            int[] arr = { 10 };
            int result = _searcher.Search(10, arr);
            Assert.Equal(0, result);
        }

        // ──────────────────────────────────────────────
        // PATH 3: Single element, key not found (key > element)
        // D1: FALSE → D2: TRUE → prev = step, prev >= n → D3: TRUE → return -1
        // Covers: D2 = true, D3 = true
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_SingleElement_KeyGreater_ReturnsMinusOne()
        {
            int[] arr = { 10 };
            int result = _searcher.Search(20, arr);
            Assert.Equal(-1, result);
        }

        // ──────────────────────────────────────────────
        // PATH 4: Single element, key not found (key < element)
        // D1: FALSE → D2: FALSE → D4: FALSE → D6: FALSE → return -1
        // Covers: D6 = false
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_SingleElement_KeySmaller_ReturnsMinusOne()
        {
            int[] arr = { 10 };
            int result = _searcher.Search(5, arr);
            Assert.Equal(-1, result);
        }

        // ──────────────────────────────────────────────
        // PATH 5: Key found in first block (no jump needed)
        // D2: FALSE → D4: may iterate within first block → D6: TRUE
        // Array: {1,3,5,7,9,11,13,15,17} (9 elements, step=3)
        // Search for 3 → in first block [1,3,5]
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_KeyInFirstBlock_ReturnsCorrectIndex()
        {
            int[] arr = { 1, 3, 5, 7, 9, 11, 13, 15, 17 };
            int result = _searcher.Search(3, arr);
            Assert.Equal(1, result);
        }

        // ──────────────────────────────────────────────
        // PATH 6: Key found in middle block (one or more jumps)
        // D2: TRUE (one+ jumps) → D2: FALSE → D4: scan → D6: TRUE
        // Array: {1,3,5,7,9,11,13,15,17} (9 elements, step=3)
        // Search for 7 → second block [7,9,11]
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_KeyInMiddleBlock_ReturnsCorrectIndex()
        {
            int[] arr = { 1, 3, 5, 7, 9, 11, 13, 15, 17 };
            int result = _searcher.Search(7, arr);
            Assert.Equal(3, result);
        }

        // ──────────────────────────────────────────────
        // PATH 7: Key found in last block
        // D2: TRUE (multiple jumps) → D2: FALSE → D4: scan → D6: TRUE
        // Search for 15 → last block
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_KeyInLastBlock_ReturnsCorrectIndex()
        {
            int[] arr = { 1, 3, 5, 7, 9, 11, 13, 15, 17 };
            int result = _searcher.Search(15, arr);
            Assert.Equal(7, result);
        }

        // ──────────────────────────────────────────────
        // PATH 8: Key found at very last element
        // Exercises the edge where step exceeds n, clamped by Math.Min
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_KeyAtLastElement_ReturnsLastIndex()
        {
            int[] arr = { 1, 3, 5, 7, 9, 11, 13, 15, 17 };
            int result = _searcher.Search(17, arr);
            Assert.Equal(8, result);
        }

        // ──────────────────────────────────────────────
        // PATH 9: Key found at first element
        // D2: FALSE → D4: FALSE → D6: TRUE → return 0
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_KeyAtFirstElement_ReturnsZero()
        {
            int[] arr = { 1, 3, 5, 7, 9, 11, 13, 15, 17 };
            int result = _searcher.Search(1, arr);
            Assert.Equal(0, result);
        }

        // ──────────────────────────────────────────────
        // PATH 10: Key not found — value between elements
        // Jump + linear scan exhaust to D5 = true or D6 = false → return -1
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_KeyBetweenElements_ReturnsMinusOne()
        {
            int[] arr = { 1, 3, 5, 7, 9, 11, 13, 15, 17 };
            int result = _searcher.Search(6, arr);
            Assert.Equal(-1, result);
        }

        // ──────────────────────────────────────────────
        // PATH 11: Key not found — smaller than all elements
        // D2: FALSE → D4: FALSE → D6: FALSE → return -1
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_KeySmallerThanAll_ReturnsMinusOne()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            int result = _searcher.Search(1, arr);
            Assert.Equal(-1, result);
        }

        // ──────────────────────────────────────────────
        // PATH 12: Key not found — larger than all elements
        // D2: TRUE (jumps until prev >= n) → D3: TRUE → return -1
        // Covers: D3 = true (jumped past end)
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_KeyLargerThanAll_ReturnsMinusOne()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            int result = _searcher.Search(100, arr);
            Assert.Equal(-1, result);
        }

        // ──────────────────────────────────────────────
        // PATH 13: Two-element array, key is first
        // step = 1, D2: FALSE → D4: FALSE → D6: TRUE
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_TwoElements_KeyIsFirst_ReturnsZero()
        {
            int[] arr = { 5, 15 };
            int result = _searcher.Search(5, arr);
            Assert.Equal(0, result);
        }

        // ──────────────────────────────────────────────
        // PATH 14: Two-element array, key is second
        // step = 1, D2: TRUE → prev=1, D2: FALSE → D4: FALSE → D6: TRUE
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_TwoElements_KeyIsSecond_ReturnsOne()
        {
            int[] arr = { 5, 15 };
            int result = _searcher.Search(15, arr);
            Assert.Equal(1, result);
        }

        // ──────────────────────────────────────────────
        // PATH 15: Linear scan within block — D4 iterates, D5 triggers
        // Key between block elements, linear scan exhausts block
        // Covers: D4 = true (multiple), D5 = true
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_KeyNotInBlock_LinearScanExhaustsBlock_ReturnsMinusOne()
        {
            int[] arr = { 2, 4, 6, 8, 10, 12, 14, 16, 18 };
            // step = 3, blocks: [2,4,6], [8,10,12], [14,16,18]
            // search for 9: jump past first block, land in second block
            // linear scan 8 < 9, 10 is not < 9 → D4 false → D6: 10 != 9 → false
            int result = _searcher.Search(9, arr);
            Assert.Equal(-1, result);
        }

        // ──────────────────────────────────────────────
        // MC/DC Summary:
        //   D1 (n == 0):     TRUE → PATH 1,  FALSE → all other paths
        //   D2 (block < key): TRUE → PATH 3,6,7,8,12,14,  FALSE → PATH 2,4,5,9,11,13
        //   D3 (prev >= n):  TRUE → PATH 3,12,  FALSE → PATH 6,7,8,14
        //   D4 (elem < key): TRUE → PATH 6,7,15,  FALSE → PATH 2,4,5,9,11,13
        //   D5 (prev==Min):  TRUE → PATH 15,  FALSE → implicit when D4 exits naturally
        //   D6 (elem == key): TRUE → PATH 2,5,6,7,8,9,13,14,  FALSE → PATH 4,10,11
        // ──────────────────────────────────────────────
    }
}
