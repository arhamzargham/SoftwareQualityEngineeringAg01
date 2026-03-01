using System;

namespace SearchAlgorithms
{
    /// <summary>
    /// Jump Search algorithm — requires a sorted array.
    /// Jumps ahead by fixed steps of √n, then performs a linear scan
    /// within the identified block.
    /// </summary>
    public class JumpSearch
    {
        /// <summary>
        /// Searches for the given key in a sorted integer array using jump search.
        /// </summary>
        /// <param name="key">The value to search for.</param>
        /// <param name="elemArray">A sorted array of integers.</param>
        /// <returns>The index of the key if found; otherwise -1.</returns>
        public int Search(int key, int[] elemArray)
        {
            int n = elemArray.Length;

            if (n == 0)                                      // Decision D1: empty array guard
                return -1;

            int step = (int)Math.Floor(Math.Sqrt(n));        // block size = √n
            int prev = 0;

            // Phase 1 — Jump forward in blocks
            while (elemArray[Math.Min(step, n) - 1] < key)   // Decision D2: block-end value < key
            {
                prev = step;
                step += (int)Math.Floor(Math.Sqrt(n));

                if (prev >= n)                               // Decision D3: jumped past array end
                    return -1;
            }

            // Phase 2 — Linear scan within the identified block
            while (elemArray[prev] < key)                    // Decision D4: current element < key
            {
                prev++;

                if (prev == Math.Min(step, n))               // Decision D5: exceeded block boundary
                    return -1;
            }

            // Phase 3 — Final equality check
            if (elemArray[prev] == key)                      // Decision D6: match found
                return prev;

            return -1;
        }
    }
}
