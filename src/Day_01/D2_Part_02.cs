using Advent_of_Code_2026.Helpers;
using System;
using System.Collections.Generic;
using System.Text;

namespace Advent_of_Code_2026.Day_01
{
    internal class D2_Part_02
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
                .OrderBy(x => x.Count)
                .ToDictionary(x => x.Key, x => x.Count);

            var bottomThree = counted.Keys.Take(3).Select(int.Parse).ToList();

            var result = bottomThree[0] * bottomThree[1] * bottomThree[2];

            Console.WriteLine($"Day 01 - Part 02: {result}");
        }
    }
}
