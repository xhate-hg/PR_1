using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqTask
{
    class Program
    {
        static void Main(string[] args)
        {
            var numbers = new List<int> { -3, 4, 7, 10, 15, -8, 2, 9 };

            // Кількість додатних елементів
            int positiveCount = numbers
                .Where(x => x > 0)
                .Count();

            // Сума непарних елементів
            int oddSum = numbers
                .Where(x => x % 2 != 0)
                .Sum();

            Console.WriteLine($"Кількість додатних елементів: {positiveCount}");
            Console.WriteLine($"Сума непарних елементів: {oddSum}");
        }
    }
}