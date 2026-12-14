using System.Collections.Generic;
using System.ComponentModel;
using AdventOfCode.Common;
using AdventOfCode.Core;
namespace AdventOfCode.Y2026 {
    [Description("Dusty Shed")]
    public class Puzzle01 : ASolver {
        private List<int> numbers = new();
        private int[] counts = new int[1000];

        public override void Setup() {
            string[] lines = Input.Split('\n');
            foreach (string line in lines) {
                int num = line.ToInt();
                numbers.Add(num);
                counts[num]++;
            }
        }

        [Description("What do you get if you multiply together the three IDs which appear most often?")]
        public override string SolvePart1() {
            int max1 = 0, max2 = 0, max3 = 0;
            for (int i = 0; i < counts.Length; i++) {
                int number = counts[i];
                if (number > counts[max1]) {
                    max3 = max2;
                    max2 = max1;
                    max1 = i;
                } else if (number > counts[max2]) {
                    max3 = max2;
                    max2 = i;
                } else if (number > counts[max3]) {
                    max3 = i;
                }
            }
            return $"{(long)max1 * max2 * max3}";
        }

        [Description("What do you get if you multiply together the three IDs which appear least often?")]
        public override string SolvePart2() {
            int min1 = int.MaxValue, min2 = int.MaxValue, min3 = int.MaxValue;
            for (int i = 0; i < counts.Length; i++) {
                int number = counts[i];
                if (number == 0) { continue; }
                if (min1 == int.MaxValue || number < counts[min1]) {
                    min3 = min2;
                    min2 = min1;
                    min1 = i;
                } else if (min2 == int.MaxValue || number < counts[min2]) {
                    min3 = min2;
                    min2 = i;
                } else if (min3 == int.MaxValue || number < counts[min3]) {
                    min3 = i;
                }
            }
            return $"{(long)min1 * min2 * min3}";
        }
    }
}