namespace AdventOfCode2026
{
    internal class Program
    {
        static void Main()
        {
            while (true)
            {
                uint day = 0;
                try
                {
                    Console.Write("Day to get the solution for (1 - 12): ");
                    day = uint.Parse(Console.ReadLine()!);
                    if (day == 0 || day > 12) { throw new IndexOutOfRangeException(); }
                }
                catch
                {
                    Console.WriteLine("Not a valid day number\n");
                    continue;
                }

                ISolution? solution = GetSolution(day);
                if (solution == null)
                {
                    Console.WriteLine($"Day {day} hasn't been implemented yet\n");
                    continue;
                }

                Console.WriteLine($"\nDay {day}: ");
                solution.Print(day, GetInput(day));
                Console.WriteLine();
            }
        }

        private static ISolution? GetSolution(uint day)
        {
            Type? type = typeof(Program).Module
                .GetType($"AdventOfCode2026.Solutions.Day{day:d2}");

            if (type != null && type.IsAssignableTo(typeof(ISolution)))
            {
                return (ISolution?)Activator.CreateInstance(type);
            }

            return null;
        }

        private static StreamReader? GetInput(uint day)
        {
            try
            {
                return new StreamReader($"Input/Day{day:d2}.txt");
            }
            catch
            {
                return null;
            }
        }
    }

    public interface ISolution
    {
        public string Part1(TextReader input);
        public string Part2(TextReader input);

        public TextReader GetExample() { return new StringReader(""); }
        public TextReader GetExample(uint part) { return GetExample(); }

        public void Print(uint day, StreamReader? input)
        {
            string example1 = Part1(GetExample(1));
            string example2 = Part2(GetExample(2));

            Console.WriteLine("Puzzle 1 Example " + (example1 != null ? $"= {example1}" : "Not Solved"));
            Console.WriteLine("Puzzle 2 Example " + (example2 != null ? $"= {example2}" : "Not Solved"));
            Console.WriteLine();

            if (input == null)
            {
                Console.WriteLine($"Input for Day {day} is missing. Be sure to get it from the AoC site");
                return;
            }

            string part1 = Part1(input);
            input.BaseStream.Position = 0;
            string part2 = Part2(input);

            Console.WriteLine("Puzzle 1 " + (part1 != null ? $"= {part1}" : "Not Solved"));
            Console.WriteLine("Puzzle 2 " + (part2 != null ? $"= {part2}" : "Not Solved"));
        }
    }
}
