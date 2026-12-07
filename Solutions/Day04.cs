namespace AdventOfCode2026.Solutions
{
    internal class Day04
    {
        public int Part1(string[] input)
        {
            return input.Sum(line => MinimumLength(line));
        }
          public int Part2(string[] input)
        {
            return MinimumLength(string.Join("", input));
        }

        private int MinimumLength(string line)
        {
            int count = 0;

            for (int length = 1; length <= line.Length; length++)
                {
                    if(LengthFits(line, length))
                    {
                        count += length;
                        break;
                    }
                }
            return count;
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
