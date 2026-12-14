using System.Collections.Generic;
using System.ComponentModel;
using AdventOfCode.Core;
namespace AdventOfCode.Y2026 {
    [Description("Foggy Forest")]
    public class Puzzle03 : ASolver {
        private HashSet<(int x, int y)> treesSet = new();
        private List<(int x, int y)> trees = new();

        public override void Setup() {
            string[] rows = Input.Split('\n');
            for (int i = 0; i < rows.Length; i++) {
                string row = rows[i];
                for (int j = 0; j < row.Length; j++) {
                    if (row[j] == '#') {
                        trees.Add((j, i));
                        treesSet.Add((j, i));
                    }
                }
            }
        }

        [Description("How many squares does the map contain?")]
        public override string SolvePart1() {
            int total = 0;
            for (int i = 0; i < trees.Count; i++) {
                total += CountSquares(i, false);
            }
            return $"{total}";
        }

        [Description("How many squares does the map contain?")]
        public override string SolvePart2() {
            int total = 0;
            for (int i = 0; i < trees.Count; i++) {
                total += CountSquares(i, true);
            }
            return $"{total}";
        }
        private int CountSquares(int index, bool rotated) {
            int count = 0;
            (int x1, int y1) = trees[index];
            for (int i = index + 1; i < trees.Count; i++) {
                (int x2, int y2) = trees[i];
                if (!rotated && y2 != y1) { return count; }

                int sizeX = x2 - x1;
                if (sizeX <= 0) { continue; }
                int sizeY = y2 - y1;

                if (treesSet.Contains((x2 - sizeY, y2 + sizeX)) && treesSet.Contains((x1 - sizeY, y1 + sizeX))) {
                    count++;
                }
            }
            return count;
        }
    }
}