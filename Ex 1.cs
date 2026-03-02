using System;
using System.Collections.Generic; // Використовуємо, як ви і дозволили

namespace Random_List
{
    class Program
    {
        static void Main(string[] args)
        {
            Random rng = new Random();
            List<int> numbers = new List<int>();

            //  Генеруємо кількість елементів 
            int count = rng.Next(3, 12);

            for (int i = 0; i < count; i++)
            {
                numbers.Add(rng.Next(1, 100));
            }

            // Вивід початкового списку
            Console.WriteLine("Згенерований список:");
            Console.WriteLine(string.Join(" ", numbers));

            // Вивід кількості та перевірка на непарність
            Console.WriteLine($"\nКiлькiсть елементiв: {numbers.Count}");

            if (numbers.Count % 2 != 0)
            {
                Console.WriteLine("Кiлькiсть непарна — останнiй елемент залишається на мiсцi.");
            }

            //  Логіка перестановки сусідніх елементів
           
            for (int i = 0; i < numbers.Count - 1; i += 2)
            {
                int temp = numbers[i];
                numbers[i] = numbers[i + 1];
                numbers[i + 1] = temp;
            }

            Console.WriteLine("\nСписок пiсля перестановки сусiдiв:");
            Console.WriteLine(string.Join(" ", numbers));


        }
    }
}

