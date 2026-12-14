using System;
using System.ComponentModel;
using System.Text;
using AdventOfCode.Common;
using AdventOfCode.Core;
namespace AdventOfCode.Y2026 {
    [Description("Word Pass")]
    public class Puzzle08 : ASolver {
        private string seed;
        private int start;
        private int length;

        public override void Setup() {
            string[] lines = Input.Split('\n');
            seed = lines[0].Substring(6);
            start = lines[1].Substring(16).ToInt();
            length = lines[2].Substring(17).ToInt();
        }

        [Description("What is the password?")]
        public override string SolvePart1() {
            return Password(start);
        }

        [Description("What is the new password?")]
        public override string SolvePart2() {
            return Password(100000000000000L + start);
        }

        private string Password(long myStart) {
            myStart += length - 1;
            StringBuilder sb = new(length);
            for (long i = myStart - length; i < myStart; i++) {
                sb.Append(LetterAt(i));
            }
            return sb.ToString();
        }
        private char LetterAt(long position) {
            long seedLen = seed.Length;
            while (position >= seedLen) {
                long lastStep = LastStepBefore(position - seedLen);
                long blockStart = seedLen + lastStep * (lastStep + 1) / 2;
                position = 2 * lastStep - position + blockStart;
            }
            return seed[(int)position];
        }
        private static long LastStepBefore(long index) {
            long i = (long)((Math.Sqrt(8 * index + 1) - 1) / 2);
            while (i * (i + 1) / 2 > index) { i--; }
            while ((i + 1) * (i + 2) / 2 <= index) { i++; }
            return i;
        }
    }
}