using System;
using System.CodeDom.Compiler;
using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Net.Mime;
using System.Numerics;
using System.Reflection;
using System.Runtime.ExceptionServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Impact_of_Data_Set_Size_on_Performance
{
    class Program
    {
        static void Main()
        {

            const int SIZE = 100000;
            const int BIGSIZE = 500000;

            int[] randomArr = GenerateRandomArray(SIZE, 1, 1000);
            int[] sortedArr = GenerateSortedArray(SIZE);
            int[] reverseArr = GenerateReverseSortedArray(SIZE);
            int[] partialArr = GeneratePartiallySortedArray(SIZE);

            Console.WriteLine("=== RANDOM ARRAY ===");
            TestALLSorts(randomArr);

            Console.WriteLine("\n=== ASCENDING SORTED ARRAY ===");
            TestALLSorts(sortedArr);

            Console.WriteLine("\n=== DESCENDING REVERSE SORTED ARRAY ===");
            TestALLSorts(reverseArr);

            Console.WriteLine("\n=== PARTIALLY SORTED ARRAY ===");
            TestALLSorts(partialArr);

            // === NEW SETS ===
            int[] uniqueArr = GenerateUniqueArray(BIGSIZE);
            int[] half_repeatArr = GenerateHalfRepeatArray(BIGSIZE);
            int[] highly_repeatedArr = GenerateHighlyRepeatedArray(BIGSIZE);

            Console.WriteLine("\n=== UNIQUE ARRAY ===");
            TestALLSorts(uniqueArr);

            Console.WriteLine("\n=== HALF REPEATED ARRAY ===");
            TestALLSorts(half_repeatArr);

            Console.WriteLine("\n=== HIGHLY REPEATED ARRAY ===");
            TestALLSorts(highly_repeatedArr);

        }

        static void TestALLSorts(int[] BaseArr)
        {
            if (BaseArr.Length > 100000)
            {
                Console.WriteLine("Large dataset detected — skipping slow algorithms (Bubble, Insertion).");
                TestSort("Merge Sort", MergeSort, BaseArr);
                TestSort("Quick Sort", QuickSort, BaseArr);
            }
            else
            {
                TestSort("Bubble Sort", BubbleSort, BaseArr);
                TestSort("Insertion Sort", InsertionSort, BaseArr);
                TestSort("Merge Sort", MergeSort, BaseArr);
                TestSort("Quick Sort", QuickSort, BaseArr);
            }
        }

        static void DisplayRuntime(Stopwatch stopwatch)
        {
            TimeSpan ts = stopwatch.Elapsed;
            string elapsedTime = System.String.Format("{0:00}:{1:00}:{2:00}.{3:00}",
                 ts.Hours, ts.Minutes, ts.Seconds, ts.Milliseconds / 10);
            Console.WriteLine("Time Taken (hh:mm:ss.ms): " + elapsedTime);
        }

        // Sort Testing Method
        static void TestSort(string name, Func<int[], int[]> sortMethod, int[] originalArray)
        {
            int[] arrCopy = new int[originalArray.Length];
            Array.Copy(originalArray, arrCopy, originalArray.Length);

            Stopwatch stopwatch = Stopwatch.StartNew();
            arrCopy = sortMethod(arrCopy);
            stopwatch.Stop();

            Console.WriteLine($"Algorithm: {name} | Time Taken: {stopwatch.ElapsedMilliseconds} ms");
            DisplayRuntime(stopwatch);
            Console.WriteLine();
        }

        // ====== SORTING ALGORITHMS ======

        // Bubble Sort
        static int[] BubbleSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
            return arr;
        }

        // Insertion Sort
        static int[] InsertionSort(int[] arr)
        {
            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
            return arr;
        }

        // Merge Sort
        static int[] MergeSort(int[] arr)
        {
            if (arr.Length <= 1)
                return arr;

            int mid = arr.Length / 2;
            int[] left = new int[mid];
            int[] right = new int[arr.Length - mid];

            Array.Copy(arr, 0, left, 0, mid);
            Array.Copy(arr, mid, right, 0, arr.Length - mid);

            left = MergeSort(left);
            right = MergeSort(right);

            return Merge(left, right);
        }

        static int[] Merge(int[] left, int[] right)
        {
            int[] result = new int[left.Length + right.Length];
            int i = 0, j = 0, k = 0;

            while (i < left.Length && j < right.Length)
            {
                if (left[i] <= right[j])
                    result[k++] = left[i++];
                else
                    result[k++] = right[j++];
            }

            while (i < left.Length)
                result[k++] = left[i++];

            while (j < right.Length)
                result[k++] = right[j++];

            return result;
        }

        // Quick Sort
        static int[] QuickSort(int[] arr)
        {
            QuickSortIterative(arr, 0, arr.Length - 1);
            return arr;
        }

        static void QuickSortIterative(int[] arr, int low, int high)
        {
            Stack<(int, int)> stack = new Stack<(int, int)>();
            stack.Push((low, high));

            while (stack.Count > 0)
            {
                (low, high) = stack.Pop();

                if (low < high)
                {
                    int pivotIndex = PartitionStable(arr, low, high);

                    
                    if (pivotIndex - low < high - pivotIndex)
                    {
                        stack.Push((pivotIndex + 1, high));
                        stack.Push((low, pivotIndex - 1));
                    }
                    else
                    {
                        stack.Push((low, pivotIndex - 1));
                        stack.Push((pivotIndex + 1, high));
                    }
                }
            }
        }

        static int PartitionStable(int[] arr, int low, int high)
        {
            int mid = (low + high) / 2;
            int pivotIndex = MedianOfThree(arr, low, mid, high);
            int pivot = arr[pivotIndex];
            Swap(arr, pivotIndex, high);

            int i = low;
            for (int j = low; j < high; j++)
            {
                if (arr[j] <= pivot) 
                {
                    Swap(arr, i, j);
                    i++;
                }
            }

            Swap(arr, i, high);
            return i;
        }

        static int MedianOfThree(int[] arr, int a, int b, int c)
        {
            if (arr[a] > arr[b])
                Swap(arr, a, b);
            if (arr[a] > arr[c])
                Swap(arr, a, c);
            if (arr[b] > arr[c])
                Swap(arr, b, c);
            return b;
        }

        static void Swap(int[] arr, int i, int j)
        {
            int temp = arr[i];
            arr[i] = arr[j];
            arr[j] = temp;
        }

        //Quick Sort: Averaged 20-17 ms, the fastest of the four algorithms tested. It's divide and Conquer approach really pays off with larger data sets.

        //Merge Sort: Averaged 25-22 ms, also very efficient for larger data sets due to its divide and conquer strategy. Slightly slower than Quick Sort in this implementation.

        // Bubble Sort: Averaged 32200-34500 ms, significantly slower due to it being a simpiler sort method, would be better suited for smaller data sets.

        //Insertion Sort: Averaged 8200-8900 ms, faster than Bubble Sort but still not ideal for large data sets compared to the more advanced algorithms.


        // ====== ARRAY GENERATORS  ======
        static int[] GenerateRandomArray(int length, int minValue, int maxValue)
        {
            Random rand = new Random();
            int[] array = new int[length];
            for (int i = 0; i < length; i++)
            {
                array[i] = rand.Next(minValue, maxValue);
            }
            return array;
        }

        static int[] GenerateSortedArray(int length)
        {
            int[] array = new int[length];
            for (int i = 0; i < length; i++)
            {
                array[i] = i;
            }
            return array;
        }

        static int[] GenerateReverseSortedArray(int length)
        {
            int[] array = new int[length];
            for (int i = 0; i < length; i++)
            {
                array[i] = length - i;
            }
            return array;
        }

        static int[] GeneratePartiallySortedArray(int length)
        {
            Random rand = new Random();
            int[] array = new int[length];

            int third = length / 3;

            for (int i = 0; i < third; i++)
            {
                array[i] = i;
            }

            for (int i = third; i < 2 * third; i++)
            {
                array[i] = 2 * third - i;
            }

            for (int i = 2 * third; i < length; i++)
            {
                array[i] = rand.Next(1, 1000);
            }

            return array;
        }

        // === Results (averages) ===

        // Random Array
        // BS: 31.50 - 32.50 seconds
        // IS: 7.89 - 8.60 seconds
        // MS: 0.02 seconds
        // QS: 0.02 - 0.03 seconds

        // Ascending Array
        // BS: 14.50 - 14.90 seconds
        // IS: 0 seconds
        // MS: 0.01 seconds
        // QS: 0 seconds

        // Descending Array
        // BS: 26.25 - 26.90 seconds
        // IS: 15.70 - 16.30 seconds
        // MS: 0.01 seconds
        // QS: 0.01 seconds

        // Partial Array
        // BS: 24.40 - 25.15 seconds
        // IS: 11.30 - 11.65 seconds
        // MS: 0.01 seconds
        // QS: 0.15 - 0.50 seconds

        // === Questions ===

        // Why do you think the performance differs on each case?
        //The amount of work each algorithm does, Bubble and Insertion sort takes to long to sort cause they only swap one at a time, while Merge and Quick Sort cover the whole array more effectively to sort the array quicker.

        // Did different algorithms have different effects on performance?
        //Insertion sort did well when the array was already sorted but struggled when it was reversed, Quick sort had to be changed to actually get it to work, Merge was fast in all cases but Bubble struggled in all cases

        // How do you think "real-world" data is represented by these examples.
        //Random array might be an example of when you get new user input of all sorts of values so you need to sort through all the mess. Sorted array might be an example of customer IDs at a fast food place just going through the list of orders from the day. Reverse array could be an example of the same as Sorted but starting from the bottom of the list of orders. Partial array could be an example of a list of peoples values already in order but more people join so they add their information but not in their correct position.

        // Is any algorithm objectively correct in all situations?
        //Not really their all good in their own way but Merge seemed to be fast in all cases. It just depends on what data you're trying to sort to determine which is the "best" algorithm to use


        // ====== NEW ARRAY GENERATORS  ======

        static int[] GenerateUniqueArray(int length)
        {
            int[] array = new int[length];
            for (int i = 0; i < length; i++)
            {
                array[i] = i;
            }
            ShuffleArray(array);
            return array;
        }
        
        static int[] GenerateHalfRepeatArray(int length)
        {
            Random rand = new Random();
            int[] array = new int[length];
            for (int i = 0; i < length / 2; i++)
            {
                array[i] = i;
            }
            for (int i = length / 2; i < length; i++)
            {
                array[i] = rand.Next(0, length / 2);
            }
            ShuffleArray(array);
            return array;
        }

        static int[] GenerateHighlyRepeatedArray(int length)
        {
            Random rand = new Random();
            int[] array = new int[length];
            for (int i = 0; i < length; ++i)
            {
                array[i] = rand.Next(1, 11);
            }

            return array;
        }

        static void ShuffleArray(int[] arr)
        {
            Random rand = new Random();
            for (int i = arr.Length - 1; i > 0; i--)
            {
                int j = rand.Next(i + 1);
                int temp = arr[i];
                arr[i] = arr[j];
                arr[j] = temp;
            }
        }

        // === Questions ===

        // Why do you think the performance differs on each case?
        //I couldn't even get the the Bubble and Insertion sort to work they were to slow to sort through that big of an array, the Quick and Merge sort did very well since they do fine with large arrays but for the Highly Repeated array Quick sort took an average of 1:20.40 - 1:40.50.

        // Did different algorithms have different effects on performance?
        //yes Merge stood above the rest and averaged 0.5 - 1 for each of the new arrays. Bubble and Insertion would even work, and Quick needed to be changed to be able to sort them it would make me crash before.

        // How do you think "real-world" data is represented by these examples.
        //The Unique data could be like serial numbers on items. Half Repeated could be like reviews giving a variety of scores but some are the same but for different reasons. Highly Repeated could be the same but maybe on a larger data base of reviews with many of the same scores.

        //Is any algorithm objectively correct in all situations?
        // Still no the all have unique skills for sorting but for very larger array's Bubble and Insertion slowly gets out run trying to keep up and take to long and get left behind.
    }
}
