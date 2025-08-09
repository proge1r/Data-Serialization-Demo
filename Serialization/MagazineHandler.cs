using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace MagazineApp
{
    public static class MagazineHandler
    {
        public static Magazine InputMagazine()
        {
            var magazine = new Magazine();

            Console.WriteLine("Enter magazine title:");
            magazine.Title = Console.ReadLine();

            Console.WriteLine("Enter publisher name:");
            magazine.Publisher = Console.ReadLine();

            Console.WriteLine("Enter release date (yyyy-MM-dd):");
            DateTime date;
            while (!DateTime.TryParse(Console.ReadLine(), out date))
            {
                Console.WriteLine("Invalid date format. Try again (yyyy-MM-dd):");
            }
            magazine.ReleaseDate = date;

            Console.WriteLine("Enter number of pages:");
            int pages;
            while (!int.TryParse(Console.ReadLine(), out pages) || pages <= 0)
            {
                Console.WriteLine("Invalid number. Enter positive integer:");
            }
            magazine.PageCount = pages;

            // 3: список статей
            magazine.Articles = InputArticles();

            return magazine;
        }

        public static List<Article> InputArticles()
        {
            var articles = new List<Article>();

            Console.WriteLine("Enter number of articles:");
            int count;
            while (!int.TryParse(Console.ReadLine(), out count) || count < 0)
            {
                Console.WriteLine("Invalid number. Enter zero or positive integer:");
            }

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"Enter info for article #{i + 1}:");

                Console.Write("Title: ");
                string? title = Console.ReadLine();

                Console.Write("Number of characters: ");
                int char_count;
                while (!int.TryParse(Console.ReadLine(), out char_count) || char_count < 0)
                {
                    Console.WriteLine("Invalid number. Enter zero or positive integer:");
                }

                Console.Write("Article preview (anons): ");
                string? preview = Console.ReadLine();

                articles.Add(new Article
                {
                    Title = title,
                    CharacterCount = char_count,
                    Preview = preview
                });
            }

            return articles;
        }

        public static void PrintMagazine(Magazine mag)
        {
            Console.WriteLine("---- Magazine Info ----");
            Console.WriteLine(mag);

            Console.WriteLine("\n---- Articles ----");
            if (mag.Articles == null || mag.Articles.Count == 0)
            {
                Console.WriteLine("No articles");
            }
            else
            {
                foreach (var article in mag.Articles)
                {
                    Console.WriteLine(article);
                    Console.WriteLine();
                }
            }
        }

        public static void SerializeToFile(Magazine mag, string file_path)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(mag, options);
            File.WriteAllText(file_path, json);
        }

        public static Magazine DeserializeFromFile(string file_path)
        {
            string json = File.ReadAllText(file_path);
            var mag = JsonSerializer.Deserialize<Magazine>(json);
            if (mag == null)
                throw new InvalidOperationException("Failed to deserialize magazine from file");
            return mag;
        }

        // ---- 4 ----
        public static List<Magazine> InputMagazines()
        {
            var magazines = new List<Magazine>();

            Console.WriteLine("Enter number of magazines:");
            int count;
            while (!int.TryParse(Console.ReadLine(), out count) || count < 0)
            {
                Console.WriteLine("Invalid number. Enter zero or positive integer:");
            }

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"\nEntering info for magazine #{i + 1}:");
                magazines.Add(InputMagazine());
            }

            return magazines;
        }

        public static void SerializeMagazinesToFile(List<Magazine> magazines, string file_path)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(magazines, options);
            File.WriteAllText(file_path, json);
        }

        public static List<Magazine> DeserializeMagazinesFromFile(string file_path)
        {
            string json = File.ReadAllText(file_path);
            var magazines = JsonSerializer.Deserialize<List<Magazine>>(json);
            if (magazines == null)
                throw new InvalidOperationException("Failed to deserialize magazines from file");
            return magazines;
        }

        public static void PrintMagazines(List<Magazine> magazines)
        {
            if (magazines == null || magazines.Count == 0)
            {
                Console.WriteLine("No magazines available");
                return;
            }

            Console.WriteLine("\n---- Magazines List ----");
            for (int i = 0; i < magazines.Count; i++)
            {
                Console.WriteLine($"Magazine #{i + 1}:");
                PrintMagazine(magazines[i]);
                Console.WriteLine();
            }
        }
    }
}
