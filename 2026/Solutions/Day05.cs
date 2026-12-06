using System.Diagnostics;

namespace AdventOfCode2026.Solutions
{
    class Day05 : ISolution
    {
        private IEnumerable<int> Iterate(int[] previous, HashSet<int> seen, Operation[] operations)
        {
            return previous.AsParallel()
                   .SelectMany(i
                   => operations
                       .Select(op => op.Do(i))
                       .Where(o => o <= 9999 && !seen.Contains(o)))
                   .ToArray();
        }

        public string Part1(TextReader input)
        {
            Operation[] operations = [.. input.ReadToEnd()
                .Split(['[', ']'])
                .Where(s => !s.IsWhiteSpace())
                .Select(s => new Operation(s))];

            int[] next = [0];
            HashSet<int> results = [0];
            for (int i = 0; i < 3; i++)
            {
                next = [.. Iterate(next, results, operations)];
                results.UnionWith(next);
            }

            return results.Sum().ToString();
        }

        public string Part2(TextReader input)
        {
            Operation[] operations = [.. input.ReadToEnd()
                .Split(['[', ']'])
                .Where(s => !s.IsWhiteSpace())
                .Select(s => new Operation(s))];

            HashSet<int> results = [0];
            int[] next = [0];
            while (next.Length != 0)
            {
                next = [.. Iterate(next, results, operations)];
                results.UnionWith(next);
            }

            return results.Sum().ToString();
        }

        public TextReader GetExample(uint part)
        {
            return new StringReader("[9] [*9] [/2] [1->9] [oct] [bksp]");
        }
    }
}

internal readonly struct Operation
{
    private readonly int _Operand1 = 0;
    private readonly int _Operand2 = 0;

    public enum Type
    {
        Append,
        Multiply,
        Divide,
        Replace,
        Octal,
        Backspace
    }
    private readonly Type _Type;

    public Operation(string str)
    {
        if      (str == "bksp")         { _Type = Type.Backspace; }
        else if (str == "oct")          { _Type = Type.Octal; }
        else if (str.Contains("->"))    { _Type = Type.Replace;     _Operand1 = str.First() - '0'; _Operand2 = str.Last() - '0'; }
        else if (str.First() == '/')    { _Type = Type.Divide;      _Operand1 = str.Last() - '0'; }
        else if (str.First() == '*')    { _Type = Type.Multiply;    _Operand1 = str.Last() - '0'; }
        else                            { _Type = Type.Append;      _Operand1 = str.Last() - '0'; }
    }

    public readonly int Do(int input)
    {
        switch (_Type)
        {
            case Type.Append:       return input * 10 + _Operand1;
            case Type.Multiply:     return input * _Operand1;
            case Type.Divide:       return input / _Operand1;
            case Type.Replace:      return Replace(input, _Operand1, _Operand2);
            case Type.Octal:        return Octal(input);
            case Type.Backspace:    return input / 10;
        }

        Debug.Assert(false);
        return -1;
    }

    private static int Octal(int input)
    {
        int result = 0;
        for (int i = 1; input > 0; i *= 10)
        {
            result += (input & 0b111) * i;
            input >>= 3;
        }

        return result;
    }

    private static int Replace(int input, int replaced, int with)
    {
        int result = 0, max = Math.Max(input, 2);
        for (int i = 1; i < max; i *= 10)
        {
            result += i * ((input % 10 == replaced) ? with : input % 10);
            input /= 10;
        }

        return result;
    }
}