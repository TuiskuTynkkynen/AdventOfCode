namespace AdventOfCode2026.Solutions
{
    class Day01 : ISolution
    {
        public string Part1(TextReader input)
        {
            var ids = input.ReadToEnd()
                .Split('\n')
                .Where(s => !s.IsWhiteSpace())
                .Select(int.Parse);

            return ids
                .CountBy(id => id)
                .OrderByDescending(value => value.Value)
                .Take(3)
                .Aggregate(1, (acc, v) => acc * v.Key)
                .ToString();
        }

        public string Part2(TextReader input)
        {
            var ids = input.ReadToEnd()
                .Split('\n')
                .Where(s => !s.IsWhiteSpace())
                .Select(int.Parse);

            return ids
                .CountBy(id => id)
                .OrderBy(value => value.Value)
                .Take(3)
                .Aggregate(1, (acc, v) => acc * v.Key)
                .ToString();
        }

        public TextReader GetExample()
        {
            return new StringReader("57\n57\n55\n57\n76\n78\n57\n45\n43\n78\n43\n76\n43\n78\n57\n45\n57\n76\n43\n43\n76");
        }
    }
}