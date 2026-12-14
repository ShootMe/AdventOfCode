using System;
using System.Collections.Generic;
using System.ComponentModel;
using AdventOfCode.Common;
using AdventOfCode.Core;
namespace AdventOfCode.Y2026 {
    [Description("Obscured Airfield")]
    public class Puzzle06 : ASolver {
        private Dictionary<int, HashSet<int>> grid = new();
        private Dictionary<int, (int X, int Y)> coords;

        public override void Setup() {
            string[] lines = Input.Split('\n');
            foreach (string line in lines) {
                int dash = line.IndexOf('-');
                int id = line[..dash].ToInt();
                if (!grid.ContainsKey(id)) { grid[id] = new(); }
                string[] splits = line[(dash + 1)..].Split(',', StringSplitOptions.RemoveEmptyEntries);
                foreach (string other in splits) {
                    int otherID = other.ToInt();
                    if (!grid.TryGetValue(id, out var sa)) grid[id] = sa = new();
                    if (!grid.TryGetValue(otherID, out var sb)) grid[otherID] = sb = new();
                    sa.Add(otherID);
                    sb.Add(id);
                }
            }

            coords = CenteredCoordinates();
        }

        [Description("What is the ID of the light which is exactly in the middle of the grid?")]
        public override string SolvePart1() {
            foreach (var pair in coords) {
                if (pair.Value == (0, 0)) {
                    return $"{pair.Key}";
                }
            }

            return string.Empty;
        }

        [Description("What are the coordinates of the light with ID 2026?")]
        public override string SolvePart2() {
            (int X, int Y)[] known = grid.Count == 9 ? new[] { (11, 20), (10, 22), (12, 20) } : new[] { (47, 30), (29, 59), (56, 35) };
            List<(Func<int, int, (int X, int Y)> Map, int Dx, int Dy)> fits = new();
            KeyValuePair<int, (int X, int Y)> center = default, c2026 = default, c1 = default, c2 = default, c3 = default;
            foreach (var pair in coords) {
                if (pair.Value == (0, 0)) {
                    center = pair;
                }
                if (pair.Key == (grid.Count == 9 ? 7 : 2026)) {
                    c2026 = pair;
                } else if (pair.Key == 1) {
                    c1 = pair;
                } else if (pair.Key == 2) {
                    c2 = pair;
                } else if (pair.Key == 3) {
                    c3 = pair;
                }
            }

            Func<int, int, (int X, int Y)>[] symmetries =
            {
                (u, v) => ( u,  v),
                (u, v) => (-v,  u),
                (u, v) => (-u, -v),
                (u, v) => ( v, -u),
                (u, v) => (-u,  v),
                (u, v) => ( u, -v),
                (u, v) => ( v,  u),
                (u, v) => (-v, -u),
            };

            foreach (var map in symmetries) {
                var p1 = map(c1.Value.X, c1.Value.Y);
                int dx = known[0].X - p1.X, dy = known[0].Y - p1.Y;

                var p2 = map(c2.Value.X, c2.Value.Y);
                if (known[1].X != p2.X + dx || known[1].Y != p2.Y + dy) { continue; }

                var p3 = map(c3.Value.X, c3.Value.Y);
                if (known[2].X == p3.X + dx && known[2].Y == p3.Y + dy) {
                    var p2026 = map(c2026.Value.X, c2026.Value.Y);
                    return $"{p2026.X + dx},{p2026.Y + dy}";
                }
            }

            return string.Empty;
        }

        private Dictionary<int, int> CalculateDistances(int start) {
            Dictionary<int, int> dist = new() { [start] = 0 };
            Queue<int> queue = new([start]);
            while (queue.Count > 0) {
                int cur = queue.Dequeue();
                foreach (var next in grid[cur]) {
                    if (dist.TryAdd(next, dist[cur] + 1)) {
                        queue.Enqueue(next);
                    }
                }
            }
            return dist;
        }
        private Dictionary<int, (int X, int Y)> CenteredCoordinates() {
            int size = (int)Math.Sqrt(grid.Count);
            Dictionary<int, int> dA = null;
            foreach (var pair in grid) {
                if (pair.Value.Count == 2) {
                    dA = CalculateDistances(pair.Key);
                    break;
                }
            }

            Dictionary<int, int> dB = null;
            foreach (var pair in dA) {
                if (pair.Value == size - 1) {
                    dB = CalculateDistances(pair.Key);
                    break;
                }
            }

            Dictionary<int, (int X, int Y)> returnVal = new();
            int k = size / 2;
            foreach (var id in grid.Keys) {
                returnVal.Add(id, (
                X: (dA[id] - dB[id] + size - 1) / 2 - k,
                Y: (dA[id] + dB[id] - size + 1) / 2 - k));
            }
            return returnVal;
        }
    }
}