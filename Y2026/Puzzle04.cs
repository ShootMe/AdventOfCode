using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using AdventOfCode.Core;
namespace AdventOfCode.Y2026 {
    [Description("Perilous Pier")]
    public class Puzzle04 : ASolver {
        private string[] barcodes;

        public override void Setup() {
            barcodes = Input.Split('\n');
        }

        [Description("What is the total number of required instructions?")]
        public override string SolvePart1() {
            int total = 0;
            for (int i = 0; i < barcodes.Length; i++) {
                string barcode = barcodes[i];
                total += CountInstructions(barcode);
            }
            return $"{total}";
        }

        [Description("What is the fewest number of instructions required to reprint the single giant barcode?")]
        public override string SolvePart2() {
            StringBuilder sb = new();
            for (int i = 0; i < barcodes.Length; i++) {
                sb.Append(barcodes[i]);
            }
            return $"{CountInstructions(sb.ToString())}";
        }

        private int CountInstructions(string barcode) {
            List<int> knownPos = new();
            for (int i = 0; i < barcode.Length; i++) {
                char c = barcode[i];
                if (c != '?') { knownPos.Add(i); }
            }

            char[] slotColor = new char[barcode.Length + 1];
            int[] slotStamp = new int[barcode.Length + 1];

            for (int j = 1; j < barcode.Length; j++) {
                bool ok = true;
                foreach (int i in knownPos) {
                    int r = i % j;
                    char c = barcode[i];
                    if (slotStamp[r] != j) {
                        slotStamp[r] = j;
                        slotColor[r] = c;
                    } else if (slotColor[r] != c) {
                        ok = false;
                        break;
                    }
                }
                if (ok) { return j; }
            }
            return Math.Max(barcode.Length, 1);
        }
    }
}