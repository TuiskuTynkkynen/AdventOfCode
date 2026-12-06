namespace AdventOfCode2026.Solutions
{
    class Day02 : ISolution
    {
        public string Part1(TextReader input)
        {
            char[] waypoints = { 'o', 'y', 'g', 'b', 'v', 'r' };
            
            var indices = input.ReadToEnd()
                .Trim()
                .Select(c => waypoints.IndexOf(c))
                .Prepend(waypoints.IndexOf('r'));

            return indices.Zip(indices.Skip(1))
                .Sum(pair => pair.Second - pair.First + ((pair.Second <= pair.First) ? waypoints.Length : 0))
                .ToString();
        }

        public string Part2(TextReader input)
        {
            char[] waypoints = { 'o', 'y', 'g', 'b', 'v', 'r' };

            var indices = input.ReadToEnd()
                .Trim()
                .Select(c => waypoints.IndexOf(c))
                .OrderDescending()
                .Prepend(waypoints.IndexOf('r'));

            return indices.Zip(indices.Skip(1))
                .Sum(pair => pair.Second - pair.First + ((pair.Second <= pair.First) ? waypoints.Length : 0))
                .ToString();
        }

        public TextReader GetExample(uint part)
        {
            return new StringReader(part == 1 ? "obbvb" : "rybryb");
        }
    }
}