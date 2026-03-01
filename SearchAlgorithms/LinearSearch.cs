using System;

namespace SearchAlgorithms
{
    /// <summary>
    /// Linear Search algorithm — works on any array (sorted or unsorted).
    /// Iterates through the array element-by-element until the key is found.
    /// </summary>
    public class LinearSearch
    {
        /// <summary>
        /// Searches for the given key in an integer array by sequential scan.
        /// </summary>
        /// <param name="key">The value to search for.</param>
        /// <param name="elemArray">An array of integers (any order).</param>
        /// <returns>The index of the key if found; otherwise -1.</returns>
        public int Search(int key, int[] elemArray)
        {
            int index = -1;

            for (int i = 0; i < elemArray.Length; i++)       // Decision D1: i < elemArray.Length
            {
                if (elemArray[i] == key)                     // Decision D2: match found
                {
                    index = i;
                    return index;
                }
            }

            return index;
        }
    }
}
