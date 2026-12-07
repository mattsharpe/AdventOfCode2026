namespace AdventOfCode2026.Solutions
{
    internal class Day04
    {
        public int Part1(string[] input)
        {
            return input.Sum(MinimumLength);
        }
        public int Part2(string[] input)
        {
            return MinimumLength(string.Join("", input));
        }

        private int MinimumLength(string line)
        {
            return Enumerable.Range(1, line.Length)
                .First(length => LengthFits(line, length));
        }

        private bool LengthFits(string line, int length)
        {
            var scratchPad = Enumerable.Repeat('?', length).ToArray();
            for(int i = 0; i < line.Length; i++)
            {
                if(line[i] == '?')
                {
                    continue;
                }

                var position = i % length;
                if(scratchPad[position] == '?')
                {
                    scratchPad[position] = line[i];
                }
                else if(scratchPad[position] != line[i])
                {
                    return false;
                }
            }
            return true;
        }
    }
}
