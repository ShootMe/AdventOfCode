using System;
using System.Collections.Generic;
using System.ComponentModel;
using AdventOfCode.Common;
using AdventOfCode.Core;
namespace AdventOfCode.Y2026 {
    [Description("Lava Flows")]
    public class Puzzle07 : ASolver {
        private List<Direction> directions = new();

        public override void Setup() {
            string[] lines = Input.Split('\n');

            foreach (string line in lines) {
                string[] splits = line.SplitOn(" is at ", " is between ", " is ", " and ", ",", " from ");

                Direction direction = null;
                if (!string.IsNullOrEmpty(splits[1])) {
                    direction = new BetweenDirection() {
                        Name = splits[1],
                        A = splits[3],
                        B = splits[6]
                    };
                } else if (!string.IsNullOrEmpty(splits[2])) {
                    direction = new RelativeDirection() {
                        Name = splits[2],
                        X = splits[4].ToInt(),
                        Y = splits[5].ToInt(),
                        RelativeTo = splits[6]
                    };
                } else {
                    direction = new AbsoluteDirection() {
                        Name = splits[0],
                        X = splits[4].ToInt(),
                        Y = splits[6].ToInt()
                    };
                }

                directions.Add(direction);
            }
        }

        [Description("What are the coordinates of the SHOVEL?")]
        public override string SolvePart1() {
            return Locate("SHOVEL");
        }

        [Description("What are the coordinates of the X?")]
        public override string SolvePart2() {
            return Locate("X");
        }

        public string Locate(string name) {
            List<(Dictionary<string, double> Coef, double X, double Y)> rows = new();
            Dictionary<string, int> pivotRow = new();

            foreach (Direction direction in directions) {
                Dictionary<string, double> coef = new();
                double x = 0, y = 0;
                switch (direction) {
                    case AbsoluteDirection absolute:
                        coef[absolute.Name] = 1; x = absolute.X; y = absolute.Y;
                        break;
                    case RelativeDirection relative:
                        coef[relative.Name] = 1; coef[relative.RelativeTo] = -1; x = relative.X; y = relative.Y;
                        break;
                    case BetweenDirection between:
                        coef[between.Name] = 2;
                        coef[between.A] = coef.GetValueOrDefault(between.A) - 1;
                        coef[between.B] = coef.GetValueOrDefault(between.B) - 1;
                        break;
                }

                List<string> coefKeys = [.. coef.Keys];
                foreach (string key in coefKeys) {
                    if (!coef.TryGetValue(key, out double factor) || !pivotRow.TryGetValue(key, out int r)) { continue; }
                    var row = rows[r];
                    foreach (var (k, v) in row.Coef) {
                        AddTo(coef, k, -factor * v);
                    }
                    x -= factor * row.X;
                    y -= factor * row.Y;
                }
                if (coef.Count == 0) { continue; }

                string pivot = null;
                double pivotValue = double.MinValue;
                foreach (var pair in coef) {
                    if (pair.Value > pivotValue) {
                        pivotValue = pair.Value;
                        pivot = pair.Key;
                    }
                }

                coefKeys = [.. coef.Keys];
                foreach (string key in coefKeys) {
                    coef[key] /= pivotValue;
                }
                x /= pivotValue;
                y /= pivotValue;

                for (int i = 0; i < rows.Count; i++) {
                    var row = rows[i];
                    if (!row.Coef.TryGetValue(pivot, out double factor)) { continue; }
                    foreach (var (k, v) in coef) {
                        AddTo(row.Coef, k, -factor * v);
                    }
                    rows[i] = (row.Coef, row.X - factor * x, row.Y - factor * y);
                }
                pivotRow[pivot] = rows.Count;
                rows.Add((coef, x, y));
            }

            if (!pivotRow.TryGetValue(name, out int index) || rows[index].Coef.Count != 1) { return string.Empty; }
            return $"{Math.Round(rows[index].X)},{Math.Round(rows[index].Y)}";
        }
        private static void AddTo(Dictionary<string, double> coef, string key, double amount) {
            double value = coef.GetValueOrDefault(key) + amount;
            if (Math.Abs(value) < 1e-9) { coef.Remove(key); } else { coef[key] = value; }
        }

        private class Direction {
            public string Name;
        }
        private class AbsoluteDirection : Direction {
            public int X, Y;
            public override string ToString() => $"{Name} at {X},{Y}";
        }
        private class RelativeDirection : Direction {
            public int X, Y;
            public string RelativeTo;
            public override string ToString() => $"{Name} at {X},{Y} from {RelativeTo}";
        }
        private class BetweenDirection : Direction {
            public string A, B;
            public override string ToString() => $"{Name} between {A} and {B}";
        }
    }
}