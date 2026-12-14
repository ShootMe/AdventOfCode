using System.ComponentModel;
using AdventOfCode.Core;
namespace AdventOfCode.Y2026 {
    [Description("Fulminating Farmland")]
    public class Puzzle02 : ASolver {
        [Description("What distance would the program cause the robot to travel?")]
        public override string SolvePart1() {
            int total = 0;
            int pos = 0;
            for (int i = 0; i < Input.Length; i++) {
                char waypoint = Input[i];
                int offset = GetOffset(waypoint);
                int diff = offset - pos;
                if (diff <= 0) { diff += 6; }
                total += diff;
                pos = offset;
            }
            return $"{total}";
        }

        [Description("What distance would the rearranged program cause the robot to travel?")]
        public override string SolvePart2() {
            int[] counts = new int[6];
            int total = 0;
            for (int i = 0; i < Input.Length; i++) {
                char waypoint = Input[i];
                counts[GetOffset(waypoint)]++;
            }
            int pos = 0;
            for (int i = 0; i < 6; i++) {
                int offset = 6 - i;
                if (i == 0) { offset = 0; }
                int count = counts[offset];
                if (count == 0) { continue; }
                int diff = offset - pos;
                if (diff <= 0) { diff += 6; }
                pos = offset;
                total += (count - 1) * 6 + diff;
            }
            return $"{total}";
        }
        private int GetOffset(char c) {
            return c switch {
                'o' => 1,
                'y' => 2,
                'g' => 3,
                'b' => 4,
                'v' => 5,
                _ => 0
            };
        }
    }
}