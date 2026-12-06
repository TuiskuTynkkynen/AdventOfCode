using System.Text.RegularExpressions;
internal static partial class Rgx { [GeneratedRegex("[0-9]+")] public static partial Regex Digits(); }

namespace AdventOfCode2026.Solutions
{
    class Day06 : ISolution
    {
        private static Dictionary<int, List<int>> GetConnections(TextReader input)
        {

            Dictionary<int, List<int>> result = [];
            for (string? line = input.ReadLine(); line != null;  line = input.ReadLine())
            {
                int light = int.Parse(line.Split('-').First());
                int[] connections = [.. Rgx.Digits()
                    .Matches(line.Split('-').Last())
                    .Select(m => int.Parse(m.Value))
                ];

                if (!result.TryGetValue(light, out var fwd)) { result.Add(light, fwd = []); }
                fwd.AddRange(connections);
                
                foreach (int connectedTo in connections)
                {
                    if (!result.TryGetValue(connectedTo, out var bwd)) { result.Add(connectedTo, bwd = []); }
                    bwd.Add(light);
                }
            }

            return result;
        }

        public string Part1(TextReader input)
        {
            Dictionary<int, List<int>> connections = GetConnections(input);

            int[] current = [.. connections.Where(v => v.Value.Count <= 2).Select(v => v.Key)]; // Get corners
            while (current.Length > 0 && connections.Count > 1)
            {
                var next = current
                    .SelectMany(light => connections.GetValueOrDefault(light, []))
                    .Distinct()
                    .ToArray();

                foreach (int light in current) { connections.Remove(light); } 
                current = next;
            }

            return connections.Single().Key.ToString();
        }

        public string Part2(TextReader input)
        {
            Dictionary<int, List<int>> connections = GetConnections(input);

            int[] corners = [.. connections.Where(v => v.Value.Count <= 2).Select(v => v.Key)];
            Dictionary<int, (int from, int distance)> visited = [];

            // Calculate distances to corner[0]
            for (PriorityQueue<int, int> queue = new([(corners[0], 1)]); queue.TryDequeue(out int from, out int distance); )
            {
                foreach (int to in connections[from].Where(to => !visited.ContainsKey(to)))
                {
                    visited[to] = (from, distance);
                    queue.Enqueue(to, distance + 1);
                }
            }

            Dictionary<int, (int x, int y)> positions = new() { { corners[0], (0, 0) } };
            List<int> veritcal = [], horizontal = [];

            visited.Remove(corners[0]);
            int[] adjacent = [.. corners.Skip(1).OrderBy(light => visited[light].distance).Take(2) ];
            // Calculate positions on vertical edge
            for (int current = adjacent[0]; visited.TryGetValue(current, out var next); current = next.from)
            {
                positions[current] = (0, next.distance);
                veritcal.Add(current);
            }
            // Calculate positions on horizontal edge
            for (int current = adjacent[1]; visited.TryGetValue(current, out var next); current = next.from)
            {
                positions[current] = (next.distance, 0);
                horizontal.Add(current);
            }
            // Calculate positions on for center
            veritcal.Reverse(); horizontal.Reverse();
            foreach (int light in horizontal)
            {
                int previous = light, x = positions[light].x;
                for (int i  = 0; i < veritcal.Count; i++)
                {
                    int intersection = connections[previous]
                        .Intersect(connections[veritcal[i]])
                        .Single(v => !positions.ContainsKey(v));

                    positions[intersection] = (x, positions[veritcal[i]].y);
                    veritcal[i] = previous = intersection;
                }
            }

            bool exampleInput = connections.Count < 10;
            (int x, int y)[] correct = exampleInput 
                ? [(11, 20), (12, 22), (12, 20)] 
                : [(47, 30), (29, 59), (56, 35)]; 

            // Calulate rotations and mirrors
            int flipXY = 0, mirrorX = 1, mirrorY = 1;
            for (int i = 0; i < 2; i++)
            {
                int[] correctDelta = [correct[0].x - correct[i + 1].x, correct[0].y - correct[i + 1].y];
                int[] currentDelta = [positions[1].x - positions[i + 2].x, positions[1].y - positions[i + 2].y];

                float cross = currentDelta[0] * correctDelta[1] - correctDelta[0] * currentDelta[1];
                if (Math.Abs(cross) >= 1e-5) { flipXY = 1; }

                if (currentDelta[flipXY]     == -correctDelta[0]) { mirrorY = -1; }
                if (currentDelta[1 - flipXY] == -correctDelta[1]) { mirrorX = -1; }
            }

            // Calculate offset
            static int[] asArray((int, int) tuple) => [tuple.Item1, tuple.Item2];
            int offsetX = correct[0].x - asArray(positions[1])[flipXY] * mirrorX;
            int offsetY = correct[0].y - asArray(positions[1])[1 - flipXY] * mirrorY;
            
            // Calculate final position
            int[] original = asArray(positions[exampleInput ? 7 : 2026]);
            return (original[flipXY] * mirrorX + offsetX, original[1 - flipXY] * mirrorY + offsetY).ToString();
        }

        public TextReader GetExample(uint part)
        {
            return new StringReader("7-8\n6-9,8\n1-4,6\n5-7,6,2\n9-2,4\n3-1\n8-3");
        }
    }
}