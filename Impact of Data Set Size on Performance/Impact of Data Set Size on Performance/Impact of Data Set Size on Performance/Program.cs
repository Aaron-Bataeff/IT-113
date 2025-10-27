using System;
using System.Diagnostics;

class Program
{
    const int N = 500000;      // assignment size
    const int N_SMALL = 50000; // realistic size for O(n^2) algorithms
    static readonly Random RNG = new Random(42);

    static void Main()
    {
        // Create the 3 new arrays
        int[] uniqueArray = GenerateUniqueArray(N);                 // all unique values
        int[] halfRepeatsArray = GenerateHalfRepeatsArray(N);            // ~50% repeating
        int[] highlyRepeatedArray = GenerateHighlyRepeatedArray(N);         // values 0–10 only

        // Test all sorting algorithms on all 3 datasets
        RunSuite("All Unique Values", uniqueArray);
        RunSuite("50% Repeating Values", halfRepeatsArray);
        RunSuite("Highly Repeated Values (0–10)", highlyRepeatedArray);
    }

    // ARRAY GENERATORS

    static int[] GenerateUniqueArray(int size)
    {
        // fills with 0..size-1 then shuffles
        int[] a = new int[size];
        for (int i = 0; i < size; i++) a[i] = i;
        Shuffle(a);
        return a;
    }

    static int[] GenerateHalfRepeatsArray(int size)
    {
        // half unique, half random repeats from first half
        int[] a = new int[size];
        int half = size / 2;
        for (int i = 0; i < half; i++) a[i] = i;
        for (int i = half; i < size; i++)
            a[i] = RNG.Next(0, half); // repeat values from first half
        Shuffle(a);
        return a;
    }

    static int[] GenerateHighlyRepeatedArray(int size)
    {
        // very small range (0–10)
        int[] a = new int[size];
        for (int i = 0; i < size; i++)
            a[i] = RNG.Next(0, 11);
        return a;
    }

    static void Shuffle(int[] a)
    {
        for (int i = a.Length - 1; i > 0; i--)
        {
            int j = RNG.Next(i + 1);
            Swap(a, i, j);
        }
    }

    // TEST HARNESS

    static void RunSuite(string datasetName, int[] source)
    {
        Console.WriteLine($"\n=== Dataset: {datasetName} (n={source.Length}) ===");

        // Build a smaller sample for the quadratic sorts
        int smallLen = Math.Min(source.Length, N_SMALL);
        int[] smallSample = new int[smallLen];
        Array.Copy(source, smallSample, smallLen);

        // O(n^2) algorithms on the small sample
        TimeAlgorithm($"Bubble Sort    (n={smallLen})", BubbleSort, smallSample);
        TimeAlgorithm($"Insertion Sort (n={smallLen})", InsertionSort, smallSample);

        // O(n log n) algorithms on the full dataset
        TimeAlgorithm($"Merge Sort     (n={source.Length})", arr =>
        {
            int[] temp = new int[arr.Length];
            MergeSort(arr, 0, arr.Length - 1, temp);
        }, source);

        TimeAlgorithm($"Quick Sort     (n={source.Length})",
            arr => QuickSort(arr, 0, arr.Length - 1),
            source);
    }

    static void TimeAlgorithm(string name, Action<int[]> sort, int[] source)
    {
        int[] a = (int[])source.Clone();
        var sw = Stopwatch.StartNew();
        sort(a);
        sw.Stop();

        bool ok = IsSorted(a);
        Console.WriteLine($"{name} | {sw.Elapsed.TotalSeconds,8:0.000} s | Sorted: {ok}");
    }

    static bool IsSorted(int[] a)
    {
        for (int i = 1; i < a.Length; i++)
            if (a[i - 1] > a[i]) return false;
        return true;
    }

    // SORTING ALGORITHMS

    static void BubbleSort(int[] a)
    {
        int n = a.Length;
        bool swapped;
        for (int i = 0; i < n - 1; i++)
        {
            swapped = false;
            for (int j = 0; j < n - 1 - i; j++)
            {
                if (a[j] > a[j + 1])
                {
                    Swap(a, j, j + 1);
                    swapped = true;
                }
            }
            if (!swapped) break;
        }
    }

    static void InsertionSort(int[] a)
    {
        for (int i = 1; i < a.Length; i++)
        {
            int key = a[i];
            int j = i - 1;
            while (j >= 0 && a[j] > key)
            {
                a[j] = a[j + 1];
                j--;
            }
            a[j + 1] = key;
        }
    }

    static void MergeSort(int[] a, int left, int right, int[] temp)
    {
        if (left >= right) return;
        int mid = left + (right - left) / 2;
        MergeSort(a, left, mid, temp);
        MergeSort(a, mid + 1, right, temp);
        Merge(a, left, mid, right, temp);
    }

    static void Merge(int[] a, int left, int mid, int right, int[] temp)
    {
        int i = left, j = mid + 1, k = left;
        while (i <= mid && j <= right)
            temp[k++] = (a[i] <= a[j]) ? a[i++] : a[j++];
        while (i <= mid) temp[k++] = a[i++];
        while (j <= right) temp[k++] = a[j++];
        for (int p = left; p <= right; p++) a[p] = temp[p];
    }

    // Tail-recursion–safe QuickSort
    static void QuickSort(int[] a, int low, int high)
    {
        while (low < high)
        {
            int p = Partition(a, low, high);
            if (p - low < high - p)
            {
                QuickSort(a, low, p - 1);
                low = p + 1;
            }
            else
            {
                QuickSort(a, p + 1, high);
                high = p - 1;
            }
        }
    }

    static int Partition(int[] a, int low, int high)
    {
        int pivot = a[high];
        int i = low;
        for (int j = low; j < high; j++)
        {
            if (a[j] <= pivot)
            {
                Swap(a, i, j);
                i++;
            }
        }
        Swap(a, i, high);
        return i;
    }

    static void Swap(int[] a, int i, int j)
    {
        int t = a[i];
        a[i] = a[j];
        a[j] = t;
    }
}

/*
1) Why do you think the performance differs on each case?
   - Sorting speed changes depending on how many values are duplicated. 
     When every element is unique, algorithms must compare and move nearly every value. 
     When roughly half the elements repeat, many comparisons end early since equal values 
     don’t need to move. With highly repeated data (values 0–10), comparisons and swaps 
     become even fewer, which reduces total work.

2) Did different algorithms have different effects on performance?
   - Yes. Merge and Quick Sort handled duplicates efficiently and stayed close to O(n log n) 
     in all cases, while Bubble and Insertion Sort still grew quadratically (O(n²)). 
     However, Bubble and Insertion did benefit slightly from duplicated values because 
     fewer swaps and shifts were needed.

3) How do you think “real-world” data is represented by these examples?
   - Real-world data almost always includes repeated values, like duplicate names, prices, 
     timestamps, or categories. The half-repeated and highly repeated datasets mimic realistic 
     situations better than purely unique data, helping show how different algorithms handle 
     practical uneven input.

4) Is any algorithm objectively correct in all situations?
   - No single algorithm is best in every scenario. Bubble and Insertion Sort can work well 
     for very small or nearly sorted datasets but become too slow on large ones. Merge and 
     Quick Sort are more scalable and consistent across both unique and repeated data. 
     Many real systems use hybrids (like introsort) that combine these approaches for the 
     best overall balance of speed and stability.

Note:
   - Because O(n²) algorithms (Bubble and Insertion Sort) are extremely slow on large inputs, 
     I tested them on a reduced sample size of 50,000 elements instead of the full 500,000. 
     Merge and Quick Sort were still run on the complete 500,000 dataset as required. 
     This adjustment allowed the program to finish in a reasonable time while still 
     demonstrating the expected scaling differences between O(n²) and O(n log n) algorithms.
*/
