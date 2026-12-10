using System.Data;
using System.Numerics;

namespace AdventOfCode2026.Solutions
{
    class Day09 : ISolution
    {
        public string Part1(TextReader input)
        {
            var board = input.ReadToEnd().Split("\n", StringSplitOptions.RemoveEmptyEntries).Select(s => s.ToArray()).ToArray();
            Connections[][] connections = new Connections[board.Length][];
            Queue<(uint row, uint col)> decidable = [];

            for (uint row = 0; row < board.Length; row++)
            {
                connections[row] = new Connections[board[row].Length];

                for (uint col = 0; col < board[row].Length; col++)
                {
                    if ((connections[row][col] = GetConnections(board, row, col)).Entropy() == 0) 
                    { 
                        decidable.Enqueue((row, col)); 
                    }
                }
            }

            while (decidable.TryDequeue(out var position))
            {
                if (board[position.row][position.col] != '.') { continue; }

                Connections current = connections[position.row][position.col];

                const int AL = Connections.Above | Connections.Left,
                          AR = Connections.Above | Connections.Right,
                          AB = Connections.Above | Connections.Below,
                          BL = Connections.Below | Connections.Left,
                          BR = Connections.Below | Connections.Right,
                          LR = Connections.Left | Connections.Right;
                if      (current.Connected == AL || current.Blocked == BR) { board[position.row][position.col] = 'J'; }
                else if (current.Connected == AR || current.Blocked == BL) { board[position.row][position.col] = 'L'; }
                else if (current.Connected == AB || current.Blocked == LR) { board[position.row][position.col] = '|'; }
                else if (current.Connected == BL || current.Blocked == AR) { board[position.row][position.col] = '7'; }
                else if (current.Connected == BR || current.Blocked == AL) { board[position.row][position.col] = 'F'; }
                else if (current.Connected == LR || current.Blocked == AB) { board[position.row][position.col] = '-'; }

                for (int i = -1; i <= 1; i += 2)
                {
                    uint row = (uint)(position.row + i), col = (uint)(position.col + i);
                    if (row < board.Length && (connections[row][position.col] = GetConnections(board, row, position.col)).Entropy() == 0)
                    {
                        decidable.Enqueue((row, position.col));
                    }

                    if (col < board[position.row].Length && (connections[position.row][col] = GetConnections(board, position.row, col)).Entropy() == 0)
                    {
                        decidable.Enqueue((position.row, col)); 
                    }
                }
            }

            long sum = 0;
            for (uint row = 0; row < board.Length; row++)
            {
                for (uint col = 0; col < board[row].Length; col++)
                {
                    long traceCost = board[row][col] switch
                    {
                        '|' => 2,
                        '-' => 3,
                        'F' => 5,
                        '7' => 7,
                        'L' => 11,
                        'J' => 13,
                        _ => 0,
                    };

                    long positionFactor = 1 + 1 * row + 1000 * col;
                    sum += traceCost * positionFactor;
                } 
            }

            return sum.ToString();
        }

        public string Part2(TextReader input)
        {
            return null;
        }

        public TextReader GetExample()
        {
            return new StringReader("..........\n.|.F..|...\n..|....-..\n...L.F-..J\nL...#...-.\n.....-...|\n..7#L..|..\n|.........\n..||..-.-.\n..........");
        }

        internal struct Connections(byte connected, byte blocked)
        {
            public const int AboveBit = 3, LeftBit = 2, RightBit = 1, BelowBit = 0;
            public const int Above = 1 << AboveBit, Left = 1 << LeftBit, Right = 1 << RightBit, Below = 1 << BelowBit;

            public byte Connected = connected; // Only low 4 bits used 
            public byte Blocked = blocked;     // Only low 4 bits used 

            public readonly int Entropy()
                => Math.Min(Math.Abs(2 - BitOperations.PopCount(Connected)), Math.Abs(2 - BitOperations.PopCount(Blocked)));
        };

        static Connections GetConnections(char[][] board, uint row, uint col)
        {
            if (row >= board.Length || col >= board[row].Length || board[row][col] != '.') return new(0, 0);

            bool firstRow = row == 0, lastRow = row == board.Length - 1, firstCol = col == 0, lastCol = col == board[row].Length - 1;

            int connected = Convert.ToByte(!firstRow && (board[row - 1][col] == '7' || board[row - 1][col] == 'F' || board[row - 1][col] == '|')) << Connections.AboveBit
                          | Convert.ToByte(!firstCol && (board[row][col - 1] == 'F' || board[row][col - 1] == 'L' || board[row][col - 1] == '-')) << Connections.LeftBit
                          | Convert.ToByte(!lastCol && (board[row][col + 1] == '7' || board[row][col + 1] == 'J' || board[row][col + 1] == '-')) << Connections.RightBit
                          | Convert.ToByte(!lastRow && (board[row + 1][col] == 'L' || board[row + 1][col] == 'J' || board[row + 1][col] == '|')) << Connections.BelowBit;

            int empty = Convert.ToByte(!firstRow && board[row - 1][col] == '.') << Connections.AboveBit
                      | Convert.ToByte(!firstCol && board[row][col - 1] == '.') << Connections.LeftBit
                      | Convert.ToByte(!lastCol && board[row][col + 1] == '.') << Connections.RightBit
                      | Convert.ToByte(!lastRow && board[row + 1][col] == '.') << Connections.BelowBit;

            return new((byte)connected, (byte)(0b1111 & ~connected & ~empty));
        }
    }
}