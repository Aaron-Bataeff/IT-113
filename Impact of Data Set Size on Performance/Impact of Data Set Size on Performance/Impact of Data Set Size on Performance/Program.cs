using System;
using System.Diagnostics;

class Program
{
    const int N = 50000;             // largest data set
    const int MIN_VAL = 0;
    const int MAX_VAL = 1000;
    static readonly Random RNG = new Random(42); // fixed seed

    static void Main()
    {
        // Base random dataset
        int[] originalRandom = GenerateRandomArray(N, MIN_VAL, MAX_VAL);

        // Build the required variants from the largest data set.
        int[] ascending = MakeAscending(originalRandom);
        int[] descending = MakeDescending(ascending);
        int[] partial = MakePartiallySorted(ascending);

        // Run all algorithms on all datasets
        RunSuite("Original Random", originalRandom);
        RunSuite("Ascending (already sorted)", ascending);
        RunSuite("Descending (reverse sorted)", descending);
        RunSuite("Partially Sorted (1/3 asc, 1/3 desc, 1/3 random)", partial);
    }

    // Data generation

    static int[] GenerateRandomArray(int size, int minValue, int maxValue)
    {
        int[] a = new int[size];
        for (int i = 0; i < size; i++) a[i] = RNG.Next(minValue, maxValue);
        return a;
    }

    static int[] MakeAscending(int[] fromRandom)
    {
        int[] a = (int[])fromRandom.Clone();
        Array.Sort(a);
        return a;
    }

    static int[] MakeDescending(int[] ascending)
    {
        int[] a = (int[])ascending.Clone();
        Array.Reverse(a);
        return a;
    }

    // First third ascending, second third descending, last third randomized
    static int[] MakePartiallySorted(int[] ascending)
    {
        int[] a = (int[])ascending.Clone();
        int n = a.Length;
        int t = n / 3;

        // first third already ascending -> leave it
        // second third should be descending
        Array.Reverse(a, t, t);

        // last third randomized (Fisher–Yates on that segment)
        ShuffleSegment(a, 2 * t, n - (2 * t));
        return a;
    }

    static void ShuffleSegment(int[] a, int start, int len)
    {
        for (int i = start + len - 1; i > start; i--)
        {
            int j = RNG.Next(start, i + 1);
            Swap(a, i, j);
        }
    }

    // Test harness

    static void RunSuite(string datasetName, int[] source)
    {
        Console.WriteLine($"\n=== Dataset: {datasetName}  (n={source.Length}) ===");

        TimeAlgorithm("Bubble Sort   ", BubbleSort, source);
        TimeAlgorithm("Insertion Sort", InsertionSort, source);

        TimeAlgorithm("Merge Sort    ", arr =>
        {
            int[] temp = new int[arr.Length];
            MergeSort(arr, 0, arr.Length - 1, temp);
        }, source);

        TimeAlgorithm("Quick Sort    ", arr => QuickSort(arr, 0, arr.Length - 1), source);
    }

    static void TimeAlgorithm(string name, Action<int[]> sort, int[] source)
    {
        int[] a = (int[])source.Clone();

        var sw = Stopwatch.StartNew();
        sort(a);
        sw.Stop();

        // quick correctness check
        bool ok = IsSortedNonDecreasing(a);
        Console.WriteLine($"{name} | {sw.Elapsed.TotalSeconds,8:0.000} s | Sorted: {ok}");
    }

    static bool IsSortedNonDecreasing(int[] a)
    {
        for (int i = 1; i < a.Length; i++) if (a[i - 1] > a[i]) return false;
        return true;
    }

    // Sorting algorithms 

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
            if (!swapped) break; // best case: already sorted -> O(n)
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
                a[j + 1] = a[j];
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

    // QuickSort with tail-recursion elimination to avoid stack overflow on worst-case inputs
    static void QuickSort(int[] a, int low, int high)
    {
        while (low < high)
        {
            int p = Partition(a, low, high);   // last-element pivot -> worst on sorted/reverse

            // Recurse on the smaller side; iterate on the larger to cap stack depth at O(log n)
            if (p - low < high - p)
            {
                QuickSort(a, low, p - 1);
                low = p + 1;      // tail "recursion" via loop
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

    // Helpers
    static void Swap(int[] a, int i, int j)
    {
        int t = a[i]; a[i] = a[j]; a[j] = t;
    }
}

/*
1) Why do you think the performance differs on each case?
   - Bubble/Insertion need to shift/swap many elements when the array is in reverse order (Θ(n^2)),
     but they short-circuit or shift very little when already sorted (best case ~Θ(n)).
   - Merge Sort does the same pattern of divide/merge regardless of input order, so it’s stable in time (~Θ(n log n)).
   - Quick Sort depends on pivot quality: random order usually gives good splits (~Θ(n log n));
     sorted/reverse with a naive last-element pivot produces very unbalanced partitions (Θ(n^2)).

2) Did different algorithms have different effects on performance?
   - Yes. Insertion/Bubble are extremely sensitive to presortedness; Merge is insensitive;
     Quick Sort ranges from excellent to terrible depending on pivot/input.

3) How do you think “real-world” data is represented by these examples?
   - Real data is often partially ordered (runs, blocks, or nearly sorted) or a mix of patterns.
     The “partially sorted” case approximates logs/time-series where recent chunks are ordered
     and other regions are messy. Pure ascending/descending show adversarial/worst-case shapes.

4) Is any algorithm objectively correct in all situations?
   - No. Choice depends on input size, memory limits, and data shape.
     For tiny or nearly sorted arrays, Insertion Sort can be great.
     For general large data, Merge/Quick (with good pivoting) are preferred.
     Hybrid strategies (e.g., introsort; insertion for small subarrays) are common in practice.
*/