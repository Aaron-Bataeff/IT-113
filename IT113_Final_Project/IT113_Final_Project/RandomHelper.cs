using System;

namespace FinalProject_AbstractFactory
{
    // helper for randomness
    static class RandomHelper
    {
        private static readonly Random _random = new Random();

        // choose a random name from a list
        public static string PickName(params string[] options)
        {
            if (options == null || options.Length == 0)
                return "unknown";

            return options[_random.Next(options.Length)];
        }

        // random double between min and max
        public static double NextDouble(double min, double max)
        {
            return min + _random.NextDouble() * (max - min);
        }
    }
}