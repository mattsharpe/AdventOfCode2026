namespace AdventOfCode2026.Solutions
{
    internal class Day05
    {
        public long Part1(string input)
        {
            var buttons = ParseInput(input);
            HashSet<long> values = new HashSet<long>{0L};
            for(int i = 0; i < 3; i++)
            {   
                values.UnionWith(values.SelectMany(v => buttons.Select(b => b(v))).ToList());
            }
            return values.Sum();
        }

        public long Part2(string input)
        {
            var buttons = ParseInput(input);
            HashSet<long> values = new HashSet<long>{0L};
            var currentCount = values.Count;
            values.UnionWith(values.SelectMany(v => buttons.Select(b => b(v))).ToList());

            while(currentCount != values.Count)
            {
                currentCount = values.Count;
                values.UnionWith(values.SelectMany(v => buttons.Select(b => b(v)))
                .Where(v => v < 10000).ToList());
            }
            
            return values.Sum();
        }

        private IEnumerable<Func<long,long>> ParseInput(string input)
        {
            var buttons = input.Split(' ')
                .Select(token => token.Trim('[', ']'))
                .ToList();

            foreach (var button in buttons)
            {
                if(button == "oct")
                {
                    yield return new Func<long, long>(value => Convert.ToInt64(Convert.ToString(value, 8)));
                }
                else if(button == "bksp")
                {
                    yield return new Func<long, long>(value => value / 10);
                }
                else if(button.StartsWith('/'))
                {
                    var divisor = int.Parse(button[1..]);
                    yield return new Func<long, long>(value => value / divisor);
                }
                else if(button.StartsWith('*'))
                {
                    var factor = int.Parse(button[1..]);
                    yield return new Func<long, long>(value => value * factor);
                }
                else if(button.Split("->").Length == 2)
                {
                    var parts = button.Split("->");
                    var from = int.Parse(parts[0]);
                    var to = int.Parse(parts[1]);
                    yield return new Func<long, long>(value => long.Parse(value.ToString().Replace(from.ToString(), to.ToString())));
                }
                else
                {
                    yield return new Func<long, long>(value => value * 10 + int.Parse(button));
                }
            }
        }
    }
}
