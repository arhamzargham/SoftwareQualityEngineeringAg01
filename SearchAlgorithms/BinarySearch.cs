using System;

namespace SearchAlgorithms
{
    /// <summary>
    /// Binary Search algorithm — requires a sorted array.
    /// Searches by repeatedly halving the search interval.
    /// Original code provided in Lab 01.
    /// </summary>
    public class BinarySearch
    {
        /// <summary>
        /// Searches for the given key in a sorted integer array.
        /// </summary>
        /// <param name="key">The value to search for.</param>
        /// <param name="elemArray">A sorted array of integers.</param>
        /// <returns>The index of the key if found; otherwise -1.</returns>
        public int Search(int key, int[] elemArray)
        {
            int bottom = 0;
            int top = elemArray.Length - 1;
            int mid;
            int index = -1;
            Boolean found = false;

            while (bottom <= top && found == false)          // Decision D1: (bottom <= top) && (!found)
            {
                mid = (top + bottom) / 2;

                if (elemArray[mid] == key)                   // Decision D2: match found
                {
                    index = mid;
                    found = true;
                    return index;
                }
                else
                {
                    if (elemArray[mid] < key)                // Decision D3: search right half
                        bottom = mid + 1;
                    else                                     // search left half
                        top = mid - 1;
                }
            }

            return index;
        }
    }
}
