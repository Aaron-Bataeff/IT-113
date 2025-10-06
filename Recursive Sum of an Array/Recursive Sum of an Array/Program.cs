using System;

namespace RecursiveSumAssignment
{
    class Program
    {
        static void Main(string[] args)
        {
            // creating array
            int[] numbers = new int[50];
            for (int i = 0; i < numbers.Length; i++)
                numbers[i] = i + 1;

            // operation counters
            int iterativeOps = 0;
            int recursiveOps = 0;

            // run both algorithms
            int iterativeResult = IterativeSum(numbers, ref iterativeOps);
            int recursiveResult = RecursiveSum(numbers, 0, ref recursiveOps);

            // display results
            Console.WriteLine("Iterative Sum Result: " + iterativeResult);
            Console.WriteLine("Recursive Sum Result: " + recursiveResult);
            Console.WriteLine("\nOperation Counts:");
            Console.WriteLine($"Iterative operations: {iterativeOps}");
            Console.WriteLine($"Recursive operations: {recursiveOps}");
        }

        // iterative sum function
        static int IterativeSum(int[] arr, ref int operationCount)
        {
            int total = 0;
            foreach (int num in arr)
            {
                total += num;
                operationCount++;
            }
            return total;
        }

        // recursive sum function
        static int RecursiveSum(int[] arr, int index, ref int operationCount)
        {
            operationCount++;

            // base case
            if (index == arr.Length - 1)
                return arr[index];

            // recursive case
            return arr[index] + RecursiveSum(arr, index + 1, ref operationCount);
        }
    }
}

/*
    Reflection

1. Both the iterative and recursive methods produce the same result.
2. The recursive version makes a new function call for every element 
   which uses more memory and can lead to stack overflow for larger arrays.
3. The iterative version is faster and more efficient.
4. Recursion is conceptually simpler but not practical for super large sets of data.
5. Increasing the base case like summing only part of the array changes 
   how many recursive calls are made and can reduce operation count.

*/
