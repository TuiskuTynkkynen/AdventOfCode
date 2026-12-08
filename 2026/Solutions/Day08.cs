namespace AdventOfCode2026.Solutions
{
    class Day08 : ISolution
    {
        private static char CharacterAt(string seed, long index)
        {
            if (index < 0) return (char)0;
            if (index < seed.Length) return seed[(int)index];

            long previousIteration = (long)(0.5 * Math.Sqrt(8 * (index - seed.Length) + 1) + 0.5) - 1;
            long previousLength = seed.Length + previousIteration * (previousIteration + 1) / 2;
            long positionInIteration = index - previousLength;

            return CharacterAt(seed, 2 * previousIteration - positionInIteration);
        }

        private static string Solve(TextReader input, long offset)
        {
            string seed = input.ReadLine()!.Split(':', StringSplitOptions.TrimEntries).Last();
            int start = int.Parse(input.ReadLine()!.Split(':', StringSplitOptions.TrimEntries).Last());
            int length = int.Parse(input.ReadLine()!.Split(':', StringSplitOptions.TrimEntries).Last());

            return String.Concat(Enumerable.Range(-1, length).Select(i => CharacterAt(seed, start + offset + i)));
        }

        public string Part1(TextReader input) { return Solve(input, 0); }

        public string Part2(TextReader input) { return Solve(input, 100000000000000); }

        public TextReader GetExample()
        {
            return new StringReader("Seed: abcde\nPassword start: 60\nPassword length: 8");
        }
    }
}