namespace AdventOfCode2026.Solutions
{
    internal class Day02
    {
        private const string Colours = "roygbv";

        public int Part1(string input)
        {
            int current = 0, total = 0;
            foreach (var ch in input)
            {
                int target = Colours.IndexOf(ch);
                total += Distance(current, target);
                current = target;
            }
            return total;

        }

        public int Part2(string input)
        {
            var instructions = input.Select(x => x).GroupBy(c => c)
                .Select(g => (Colour: g.Key, Count: g.Count()))
                .ToList();
            
            int count = 0;
            char current = 'r';
            count += instructions.SingleOrDefault(x => x.Colour == current).Count * Distance(Colours.IndexOf(current), Colours.IndexOf(current));
            instructions.RemoveAll(x => x.Colour == current);

            //take the next colour with the largest calculated distance from the current colour, and repeat until all colours are visited
            while (instructions.Count > 0)
            {
                var next = instructions.OrderByDescending(x => Distance(Colours.IndexOf(current), Colours.IndexOf(x.Colour))).First();
                // The first instruction jumps to the new colour; the rest are same-colour moves of 6.
                count += Distance(Colours.IndexOf(current), Colours.IndexOf(next.Colour)) + (next.Count - 1) * 6;
                current = next.Colour;
                instructions.RemoveAll(x => x.Colour == current);
            }            
            
            return count;

        }

        private static int Distance(int from, int to) => (to - from + 5) % 6 + 1;
    }
}
