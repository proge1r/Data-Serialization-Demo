using System;

namespace MagazineApp
{
    public static class MagazineRunner
    {
        public static void Run()    //2 && 3
        {
            
            Console.WriteLine("Enter magazine information:");
            var magazine = MagazineHandler.InputMagazine();

            string file_path = "magazine.json";

            MagazineHandler.SerializeToFile(magazine, file_path);
            Console.WriteLine($"Magazine data saved to file '{file_path}'.");

            var loaded_magazine = MagazineHandler.DeserializeFromFile(file_path);
            Console.WriteLine("\nDeserialized magazine info:");

            MagazineHandler.PrintMagazine(loaded_magazine);
        }
        public static void RunArray()   // 4
        {
            
            Console.WriteLine("Enter magazines information:");
            var magazines = MagazineHandler.InputMagazines();

            string file_path = "magazines.json";

            MagazineHandler.SerializeMagazinesToFile(magazines, file_path);
            Console.WriteLine($"Magazines data saved to file '{file_path}'.");

            var loaded_magazines = MagazineHandler.DeserializeMagazinesFromFile(file_path);
            Console.WriteLine("\nDeserialized magazines info:");

            MagazineHandler.PrintMagazines(loaded_magazines);
        }
    }
}
