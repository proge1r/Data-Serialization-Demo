using System;

namespace FractionApp
{
    public static class FractionRunner
    {
        public static void Run()
        {
            Console.WriteLine("How many fractions do you want to enter?");
            if (!int.TryParse(Console.ReadLine(), out int count) || count <= 0)
            {
                Console.WriteLine("Error: Invalid number");
                return;
            }

            var fractions = FractionArrayHandler.InputFractions(count);

            string filePath = "fractions.json";

            FractionArrayHandler.SerializeToFile(fractions, filePath);
            Console.WriteLine($"Fraction array saved to file '{filePath}'.");

            var loadedFractions = FractionArrayHandler.DeserializeFromFile(filePath);
            Console.WriteLine("Deserialized fractions:");

            foreach (var frac in loadedFractions)
            {
                Console.WriteLine(frac);
            }
        }
    }
}
