using System;
using System.IO;
using System.Text.Json;

namespace FractionApp
{
    public static class FractionArrayHandler
    {
        public static Fraction[] InputFractions(int count)
        {
            var fractions = new Fraction[count];
            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"Enter fraction #{i+1} (numerator and denominator separated by space):");
                while (true)
                {
                    var input = Console.ReadLine();
                    var parts = input?.Split(' ');
                    if (parts?.Length == 2
                        && int.TryParse(parts[0], out int numerator)
                        && int.TryParse(parts[1], out int denominator)
                        && denominator != 0)
                    {
                        fractions[i] = new Fraction(numerator, denominator);
                        break;
                    }
                    Console.WriteLine("Error: Invalid input\nTry again (numerator and denominator separated by space):");
                }
            }
            return fractions;
        }

        public static void SerializeToFile(Fraction[] fractions, string file_path)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(fractions, options);
            File.WriteAllText(file_path, json);
        }

        public static Fraction[] DeserializeFromFile(string filePath)
        {
            string json = File.ReadAllText(filePath);
            var fractions = JsonSerializer.Deserialize<Fraction[]>(json);
            if (fractions == null)
                throw new InvalidOperationException("Failed to deserialize fractions from file.");
            return fractions;
        }

    }
}

