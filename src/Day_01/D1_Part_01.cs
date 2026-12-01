
using Advent_of_Code_2026.Helpers;
using System.Collections.Immutable;

namespace Advent_of_Code_2026.Day_01
{
    internal class D1_Part_01
    {
        private readonly string[] input = FileHelper.ReadFile("Day_01.txt");
        public void Run()
        {
            if (input == null || input.Length == 0)
            {
                Console.WriteLine("No input found for Day 01");
                return;
            }

            var counted = input.GroupBy(x => x)
                .Select(g => new { Key = g.Key, Count = g.Count() })
                .OrderByDescending(x => x.Count)
                .ToDictionary(x => x.Key, x => x.Count);

            var topThree = counted.Keys.Take(3).Select(int.Parse).ToList();

            var result = topThree[0] * topThree[1] * topThree[2];

            Console.WriteLine($"Day 01 - Part 01: {result}");
        }
    }
}
