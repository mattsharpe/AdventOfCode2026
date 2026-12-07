namespace AdventOfCode2026.Solutions
{
    internal class Day03
    {
        // Grid-aligned squares only.
        public int Part1(string[] input)
        {
            return CountSquares(input, maxOffset: 0);
        }

        public int Part2(string[] input)
        {
            return CountSquares(input, maxOffset: int.MaxValue);
        }

        // Each square is found once, from the corner whose side vector (s, offset) has s > 0 and offset >= 0.
        // The other corners are that vector and its 90° rotation (-offset, s) added on.

        private static int CountSquares(string[] input, int maxOffset)
        {
            var map = ParseInput(input);

            int maxSize = Math.Max(input.Length, input.Max(row => row.Length));
            int count = 0;

            foreach (var (x, y) in map)
            {
                for (int s = 1; s < maxSize; s++)
                for (int offset = 0; offset <= maxOffset && offset < maxSize - s; offset++)
                {
                    if (map.Contains((x + s, y + offset)) && 
                        map.Contains((x + s - offset, y + offset + s)) && 
                        map.Contains((x - offset, y + s)))
                    {
                        count++;
                    }
                }
            }
            return count;
        }

        private static HashSet<(int X, int Y)> ParseInput(string[] input)
        {
            var points = new HashSet<(int X, int Y)>();
            for (int y = 0; y < input.Length; y++)
            {
                for (int x = 0; x < input[y].Length; x++)
                {
                    if (input[y][x] == '#')
                    {
                        points.Add((x, y));
                    }
                }
            }
            return points;
        }
    }
}
