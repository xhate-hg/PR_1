using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace DictionaryTask
{
    class Program
    {
        static void Main(string[] args)
        {
            // Початковий словник
            var items = new Dictionary<string, int>
            {
                { "MacBook", 45000 },
                { "Mouse", 800 },
                { "Monitor", 12000 },
                { "Keyboard", 2000 },
                { "Headphones", 3500 }
            };

            // Знаходимо мінімальне та максимальне значення
            int minValue = items.Min(x => x.Value);
            int maxValue = items.Max(x => x.Value);

            // Видаляємо елементи з мінімальним і максимальним значенням
            var filtered = items
                .Where(x => x.Value != minValue && x.Value != maxValue)
                .ToDictionary(x => x.Key, x => x.Value);

            // Сортуємо словник по ключах
            var sortedDictionary = filtered
                .OrderBy(x => x.Key)
                .ToDictionary(x => x.Key, x => x.Value);

            // Налаштування JSON
            var options = new JsonSerializerOptions
            {
                WriteIndented = true
            };

            string jsonString = JsonSerializer.Serialize(sortedDictionary, options);

            // Збереження на Робочий стіл
            string desktopPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string filePath = Path.Combine(desktopPath, "result.json");

            File.WriteAllText(filePath, jsonString);

            Console.WriteLine("Результат:");
            Console.WriteLine(jsonString);
            Console.WriteLine($"\nФайл збережено за шляхом: {filePath}");
        }
    }
}