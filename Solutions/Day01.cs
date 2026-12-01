namespace AdventOfCode2026.Solutions
{
    internal class Day01
    {
        public int Part1(string[] input)
        {
            var groups = ParseInput(input);

            return groups.OrderByDescending(x => x.Count)
                .Take(3)
                .Aggregate(1, (acc, x) => acc * x.Number);
        }

        public int Part2(string[] input)
        {
            var groups = ParseInput(input);

            return groups.OrderBy(x => x.Count)
                .Take(3)
                .Aggregate(1, (acc, x) => acc * x.Number);
        }

        private IEnumerable<(int Number, int Count)> ParseInput(string[] input)
        {
            var groups = input.Select(int.Parse)
                .GroupBy(n => n)
                .Select(g => (Number: g.Key, Count: g.Count()));

            return groups;
        }
    }
}
