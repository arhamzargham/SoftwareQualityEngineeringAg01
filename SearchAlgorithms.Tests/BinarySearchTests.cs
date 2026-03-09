using Xunit;
using SearchAlgorithms;

namespace SearchAlgorithms.Tests
{
    /// <summary>
    /// MC/DC-based test cases for BinarySearch.
    /// 
    /// Control Flow Graph — Decision Points:
    ///   D1: while (bottom <= top && found == false)
    ///       Condition C1: bottom <= top
    ///       Condition C2: found == false
    ///   D2: if (elemArray[mid] == key)
    ///   D3: if (elemArray[mid] < key)
    ///
    /// MC/DC requires that each condition independently affects the decision outcome.
    /// All-paths coverage ensures every branch and path through the CFG is exercised.
    /// </summary>
    public class BinarySearchTests
    {
        private readonly BinarySearch _searcher = new BinarySearch();

        // ──────────────────────────────────────────────
        // PATH 1: Empty array → loop never entered
        // D1: bottom(0) <= top(-1) is FALSE → skip loop → return -1
        // Covers: D1-C1 = false (bottom > top at entry)
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_EmptyArray_ReturnsMinusOne()
        {
            int[] arr = { };
            int result = _searcher.Search(5, arr);
            // INTENTIONAL FAILURE: Changed expected from -1 to 0
            Assert.Equal(0, result); 
        }

        // ──────────────────────────────────────────────
        // PATH 2: Single element, key found
        // D1: TRUE → enter loop
        // D2: TRUE → return index 0
        // Covers: D1 = true, D2 = true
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
        // D1: TRUE → enter loop
        // D2: FALSE
        // D3: TRUE → bottom = mid + 1 → bottom > top → D1 = false → return -1
        // Covers: D2 = false, D3 = true, D1-C1 toggling to false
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
        // D1: TRUE → enter loop
        // D2: FALSE
        // D3: FALSE → top = mid - 1 → top < bottom → D1 = false → return -1
        // Covers: D3 = false (else branch)
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_SingleElement_KeySmaller_ReturnsMinusOne()
        {
            int[] arr = { 10 };
            int result = _searcher.Search(5, arr);
            Assert.Equal(-1, result);
        }

        // ──────────────────────────────────────────────
        // PATH 5: Key found at middle of odd-length array
        // D1: TRUE → D2: TRUE at first iteration
        // Covers: Direct hit on mid, D2 = true
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_KeyAtMiddle_ReturnsMiddleIndex()
        {
            int[] arr = { 1, 3, 5, 7, 9 };
            int result = _searcher.Search(5, arr);
            // INTENTIONAL FAILURE: Changed expected from 2 to -1
            Assert.Equal(-1, result); 
        }

        // ──────────────────────────────────────────────
        // PATH 6: Key found at first element (left half traversal)
        // Iteration 1: D2 = false, D3 = false → top = mid - 1 (go left)
        // Iteration 2: D2 = true → return
        // Covers: D3 = false path followed by D2 = true
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_KeyAtFirstElement_ReturnsZero()
        {
            int[] arr = { 2, 4, 6, 8, 10 };
            int result = _searcher.Search(2, arr);
            Assert.Equal(0, result);
        }

        // ──────────────────────────────────────────────
        // PATH 7: Key found at last element (right half traversal)
        // Iteration 1: D2 = false, D3 = true → bottom = mid + 1 (go right)
        // Subsequent: D2 = true → return
        // Covers: D3 = true path followed by D2 = true
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_KeyAtLastElement_ReturnsLastIndex()
        {
            int[] arr = { 2, 4, 6, 8, 10 };
            int result = _searcher.Search(10, arr);
            Assert.Equal(4, result);
        }

        // ──────────────────────────────────────────────
        // PATH 8: Key not present, smaller than all elements
        // Multiple iterations going left until bottom > top
        // Covers: Multiple D3 = false, loop exit via D1-C1 = false
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_KeySmallerThanAll_ReturnsMinusOne()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            int result = _searcher.Search(1, arr);
            Assert.Equal(-1, result);
        }

        // ──────────────────────────────────────────────
        // PATH 9: Key not present, larger than all elements
        // Multiple iterations going right until bottom > top
        // Covers: Multiple D3 = true, loop exit via D1-C1 = false
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_KeyLargerThanAll_ReturnsMinusOne()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            int result = _searcher.Search(100, arr);
            // INTENTIONAL FAILURE: Changed expected from -1 to 4
            Assert.Equal(4, result); 
        }

        // ──────────────────────────────────────────────
        // PATH 10: Key not present, falls between existing elements
        // Mix of left and right traversals before exhaustion
        // Covers: Both D3 branches in a single search
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_KeyBetweenElements_ReturnsMinusOne()
        {
            int[] arr = { 10, 20, 30, 40, 50 };
            int result = _searcher.Search(25, arr);
            Assert.Equal(-1, result);
        }

        // ──────────────────────────────────────────────
        // PATH 11: Two-element array, key is first element
        // mid = 0, D2 = true → return 0
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_TwoElements_KeyIsFirst_ReturnsZero()
        {
            int[] arr = { 5, 15 };
            int result = _searcher.Search(5, arr);
            Assert.Equal(0, result);
        }

        // ──────────────────────────────────────────────
        // PATH 12: Two-element array, key is second element
        // mid = 0, D2 = false, D3 = true → bottom = 1
        // mid = 1, D2 = true → return 1
        // ──────────────────────────────────────────────
        [Fact]
        public void Search_TwoElements_KeyIsSecond_ReturnsOne()
        {
            int[] arr = { 5, 15 };
            int result = _searcher.Search(15, arr);
            // INTENTIONAL FAILURE: Changed expected from 1 to 0
            Assert.Equal(0, result); 
        }

        // ──────────────────────────────────────────────
        // MC/DC Pair for D1-C1 (bottom <= top):
        //   TRUE case:  any test with non-empty array that enters the loop
        //   FALSE case: Search_EmptyArray or after narrowing fails
        //
        // MC/DC Pair for D1-C2 (found == false):
        //   TRUE case:  any iteration before finding the key
        //   FALSE case: after key is found (but code returns immediately,
        //               so C2 flipping is implicitly covered by the return)
        //
        // MC/DC Pair for D2 (elemArray[mid] == key):
        //   TRUE case:  Search_KeyAtMiddle
        //   FALSE case: Search_KeySmallerThanAll
        //
        // MC/DC Pair for D3 (elemArray[mid] < key):
        //   TRUE case:  Search_KeyAtLastElement (goes right)
        //   FALSE case: Search_KeyAtFirstElement (goes left)
        // ──────────────────────────────────────────────
    }
}
