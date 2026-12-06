namespace AdventOfCode2026.Solutions
{
    class Day04 : ISolution
    {
        private long MinInstructionCount(string line)
        {
            char[] colors = { 'r', 'o', 'y', 'g', 'b', 'v' };
            var colorIndices = line.Index()
                .Where(v => colors.Contains(v.Item))
                .GroupBy(v => v.Item, v => v.Index)
                .Select(g => g.ToArray())
                .ToArray();

            for (int count = colorIndices.Length; count <= line.Length; count++)
            {
                bool[] duplicate = new bool[count];
                bool valid = !colorIndices.AsParallel()
                    .SelectMany(v => v.Select(idx => idx % count).Distinct())
                    .Any(idx => Interlocked.Exchange(ref duplicate[idx], true));

                if (valid) { return count + Convert.ToInt64(count == 0); }
            }

            return -1;
        }

        public string Part1(TextReader input)
        {
            return input.ReadToEnd()
                .Split('\n')
                .Where(s => !s.IsWhiteSpace())
                .Sum(MinInstructionCount)
                .ToString();
        }

        public string Part2(TextReader input)
        {
            return MinInstructionCount(String.Concat(input.ReadToEnd().Where(c => !Char.IsWhiteSpace(c)))).ToString();
        }

        public TextReader GetExample(uint part)
        {
            return new StringReader(part == 1 
                ? "rgbrgbrgbr\n?rv\no??v???y\n??bg?v??\n??b?????\n???" 
                : "rro??\n?g\n?g???\n??r?????\n??g?\n??\nyy?v?o\n???v\nb?g??\n?y??v?or\n????r?o\n??\n?????\n?r??v?r");
        }
    }
}