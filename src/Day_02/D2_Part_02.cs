using Advent_of_Code_2026.Helpers;

namespace Advent_of_Code_2026.Day_02
{
    internal class D2_Part_02
    {
        private readonly string[] input = FileHelper.ReadFile("Day_02.txt");

        public void Run()
        {
            if (input == null || input.Length == 0)
            {
                Console.WriteLine("No input found for Day 02");
                return;
            }

            Dictionary<char, int> waypoints = new Dictionary<char, int>
            {
                { 'r', 0 },
                { 'o', 1 },
                { 'y', 2 },
                { 'g', 3 },
                { 'b', 4 },
                { 'v', 5 }
            };

            Dictionary<char, int> mask = new Dictionary<char, int>
            {
                { 'r', 0 },
                { 'v', 1 },
                { 'b', 2 },
                { 'g', 3 },
                { 'y', 4 },
                { 'o', 5 }
            };

            string sortedInput;
            sortedInput = String.Concat(input);

            sortedInput = new string(sortedInput.OrderBy(c => mask.TryGetValue(c, out int order) ? order : int.MaxValue).ToArray());

            int CIRCULAR_VALUE = waypoints.Count;

            int result = 0;
            int prevWaypoint = waypoints['r'];
            int currWaypoint;
            foreach (var c in sortedInput)
            {
                currWaypoint = waypoints[c];
                if (currWaypoint <= prevWaypoint)
                {
                    result += CIRCULAR_VALUE - (Math.Abs(prevWaypoint - currWaypoint));
                }
                else
                {
                    result += currWaypoint - prevWaypoint;
                }
                prevWaypoint = currWaypoint;
            }

            Console.WriteLine($"Day 02 - Part 02: {result}");
        }
    }
}
