using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using AdventOfCode.Common;
using AdventOfCode.Core;
namespace AdventOfCode.Y2026 {
    [Description("Rhythmic Factory")]
    public class Puzzle05 : ASolver {
        private List<Button> buttons = new();

        public override void Setup() {
            string[] btns = Input.Split(' ');
            for (int i = 0; i < btns.Length; i++) {
                string btn = btns[i];
                btn = btn.Trim('[').Trim(']');
                switch (btn) {
                    case "oct": buttons.Add(new OctButton()); break;
                    case "bksp": buttons.Add(new BkspButton()); break;
                    default:
                        if (btn[0] == '*') {
                            buttons.Add(new MultiplyButton(btn.ToInt()));
                        } else if (btn[0] == '/') {
                            buttons.Add(new DivideButton(btn.ToInt()));
                        } else {
                            int index = btn.IndexOf('-');
                            if (index > 0) {
                                buttons.Add(new ReplaceButton(btn[0], btn[3]));
                            } else {
                                buttons.Add(new AppendButton(btn[0]));
                            }
                        }
                        break;
                }
            }
        }

        [Description("What is the sum of every number reachable in at most three button presses?")]
        public override string SolvePart1() {
            HashSet<string> values = new();
            values.Add("0");
            FindAllValues(values, new StringBuilder("0"), 0, 3);

            int total = 0;
            foreach (string value in values) {
                total += int.Parse(value);
            }
            return $"{total}";
        }

        [Description("What is the sum of every number reachable in any number of button presses?")]
        public override string SolvePart2() {
            HashSet<string> values = new();
            values.Add("0");
            FindAllValues(values, new StringBuilder("0"), 0);

            int total = 0;
            foreach (string value in values) {
                total += int.Parse(value);
            }
            return $"{total}";
        }

        private void FindAllValues(HashSet<string> values, StringBuilder display, int level, int maxLevel = 0) {
            StringBuilder next = new();
            for (int i = 0; i < buttons.Count; i++) {
                Button button = buttons[i];
                next.Clear();
                next.Append(display);
                button.Click(next);
                bool added = values.Add(next.ToString());
                if ((maxLevel == 0 && added) || level + 1 < maxLevel) {
                    FindAllValues(values, next, level + 1, maxLevel);
                }
            }
        }

        private class Button {
            public virtual void Click(StringBuilder display) { }
            public override string ToString() {
                return "[null]";
            }
        }
        private class OctButton : Button {
            public override void Click(StringBuilder display) {
                if (display[0] == '0') { return; }
                int x = int.Parse(display.ToString());
                StringBuilder next = new();
                while (x != 0) {
                    next.Insert(0, x % 8);
                    x /= 8;
                }
                if (next.Length <= 4) {
                    display.Clear();
                    display.Append(next.ToString());
                }
            }
            public override string ToString() {
                return "[oct]";
            }
        }
        private class BkspButton : Button {
            public override void Click(StringBuilder display) {
                if (display.Length > 1) {
                    display.Length--;
                } else if (display.Length > 0) {
                    display[0] = '0';
                }
            }
            public override string ToString() {
                return "[bksp]";
            }
        }
        private class ReplaceButton : Button {
            public char A, B;
            public ReplaceButton(char a, char b) {
                A = a;
                B = b;
            }

            public override void Click(StringBuilder display) {
                for (int i = 0; i < display.Length; i++) {
                    if (display[i] == A) {
                        display[i] = B;
                    }
                }
            }
            public override string ToString() {
                return $"[{A}->{B}]";
            }
        }
        private class DivideButton : Button {
            public int Value;
            public DivideButton(int v) {
                Value = v;
            }

            public override void Click(StringBuilder display) {
                int x = int.Parse(display.ToString());
                display.Clear();
                display.Append(x / Value);
            }
            public override string ToString() {
                return $"[/{Value}]";
            }
        }
        private class MultiplyButton : Button {
            public int Value;
            public MultiplyButton(int v) {
                Value = v;
            }

            public override void Click(StringBuilder display) {
                int x = int.Parse(display.ToString()) * Value;
                if (x <= 9999) {
                    display.Clear();
                    display.Append(x);
                }
            }
            public override string ToString() {
                return $"[*{Value}]";
            }
        }
        private class AppendButton : Button {
            public char Value;
            public AppendButton(char v) {
                Value = v;
            }

            public override void Click(StringBuilder display) {
                if (display[0] == '0') { display.Clear(); }
                if (display.Length < 4) { display.Append(Value); }
            }
            public override string ToString() {
                return $"[{Value}]";
            }
        }
    }
}