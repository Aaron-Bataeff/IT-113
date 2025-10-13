using System;
using System.Diagnostics;

class Program
{
    static void Main()
    {
        // Generate a random array of 100,000 integers
        int[] originalArray = GenerateRandomArray(100000, 0, 1000);

        TestSortingAlgorithms(originalArray);
    }

    static int[] GenerateRandomArray(int size, int minValue, int maxValue)
    {
        int[] array = new int[size];
        Random rand = new Random();
        for (int i = 0; i < size; i++)
            array[i] = rand.Next(minValue, maxValue);
        return array;
    }

    static void TestSortingAlgorithms(int[] original)
    {
        TestAlgorithm("Bubble Sort", BubbleSort, original);
        TestAlgorithm("Insertion Sort", InsertionSort, original);
        TestAlgorithm("Merge Sort", arr => {
            int[] temp = new int[arr.Length];
            MergeSort(arr, 0, arr.Length - 1, temp);
        }, original);
        TestAlgorithm("Quick Sort", arr => QuickSort(arr, 0, arr.Length - 1), original);
    }

    static void TestAlgorithm(string name, Action<int[]> sortMethod, int[] original)
    {
        int[] array = (int[])original.Clone();

        Stopwatch sw = new Stopwatch();
        sw.Start();
        sortMethod(array);
        sw.Stop();

        Console.WriteLine($"{name} Time: {sw.Elapsed.TotalSeconds:0.000} seconds");
    }

    // Sorting Algorithms

    // Bubble Sort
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

    // Insertion Sort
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

    // Merge Sort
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
        {
            if (a[i] <= a[j]) temp[k++] = a[i++];
            else temp[k++] = a[j++];
        }
        while (i <= mid) temp[k++] = a[i++];
        while (j <= right) temp[k++] = a[j++];

        for (int p = left; p <= right; p++) a[p] = temp[p];
    }

    // Quick Sort
    static void QuickSort(int[] a, int low, int high)
    {
        if (low >= high) return;

        int p = Partition(a, low, high);
        QuickSort(a, low, p - 1);
        QuickSort(a, p + 1, high);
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
        int t = a[i];
        a[i] = a[j];
        a[j] = t;
    }
}

/*
Explanation:

Bubble Sort and Insertion Sort are O(n^2). On large arrays (100k) they take much longer
because the number of comparisons/swaps grows quadratically.
Merge Sort and Quick Sort are O(n log n) so they scale far better as data size grows.
Merge Sort’s time is very stable, balanced splits and linear merges but uses extra memory.
Quick Sort is often fastest in practice due to good cache behavior and in-place partitioning
but worst-case can be slower if pivots are poor which is not common on random data.
*/
