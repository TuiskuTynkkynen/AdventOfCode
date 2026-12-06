namespace AdventOfCode2026.Solutions
{
    class Day03 : ISolution
    {
        public string Part1(TextReader input)
        {
            string[] lines = [.. input.ReadToEnd().Split('\n').Where(s => !s.IsWhiteSpace())];

            long sum = 0;
            for (int y = 0; y < lines.Length; y++)
            {
                int[] xs = [.. lines[y].Index().Where(v => v.Item == '#').Select(v => v.Index)];

                sum += xs.Select((a, i)
                    => xs.Skip(i + 1)
                        .TakeWhile(b => y + b - a < lines.Length)
                        .Sum(b => Convert.ToInt64(lines[y + b - a][a] == '#' && lines[y + b - a][b] == '#')))
                    .Sum();
            }

            return sum.ToString();
        }

        public string Part2(TextReader input)
        {
            string[] lines = [.. input.ReadToEnd().Split('\n').Where(s => !s.IsWhiteSpace())];
            List<(int x, int y)> positions = [..
                lines.SelectMany((line, y) => line.Index()
                    .Where(v => v.Item == '#')
                    .Select(v => (v.Index, y)))
                ];

            long sum = 0;
            foreach (var (a, b) in positions.SelectMany((a, i) => positions.Skip(i + 1).Where(b => b.x > a.x), Tuple.Create))
            {
                int dY = b.x - a.x, dX = a.y - b.y;
                sum += Convert.ToInt64(a.x + dX >= 0 
                    && b.y + dY < lines.Length 
                    && lines[b.y + dY][b.x + dX] == '#' && lines[a.y + dY][a.x + dX] == '#');
            }

            return sum.ToString();
        }

        public TextReader GetExample(uint part)
        {
            return new StringReader(part == 1 ? "#####\n#####\n#####\n#####\n#####" : "#######\n#######\n#######\n#######\n#######\n#######\n#######");
        }
    }
}