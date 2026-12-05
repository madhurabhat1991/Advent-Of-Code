using Helpers;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using Template;

namespace _2026.Day05
{
    public class Day05 : Day<List<(String, int, int)>, long, long>
    {
        public override string DayNumber { get { return "05"; } }

        public override long PartOne(List<(String, int, int)> input)
        {
            HashSet<long> numbers = new HashSet<long>();
            for (int i = 0; i < input.Count; i++)
            {
                var button1 = input[i];
                long result = operations[button1.Item1](0, button1.Item2, button1.Item3);
                numbers.Add(result);
                for (int j = 0; j < input.Count; j++)
                {
                    var button2 = input[j];
                    long result2 = operations[button2.Item1](result, button2.Item2, button2.Item3);
                    numbers.Add(result2);
                    for (int k = 0; k < input.Count; k++)
                    {
                        var button3 = input[k];
                        long result3 = operations[button3.Item1](result2, button3.Item2, button3.Item3);
                        numbers.Add(result3);
                    }
                }
            }
            return numbers.Sum();
        }

        public override long PartTwo(List<(String, int, int)> input)
        {
            HashSet<long> numbers = new HashSet<long>() { 0 };
            Queue<long> queue = new Queue<long>();
            queue.Enqueue(0);
            while (queue.Count > 0)
            {
                var current = queue.Dequeue();
                foreach (var button in input)
                {
                    var result = operations[button.Item1](current, button.Item2, button.Item3);
                    if (result <= 9999 && numbers.Add(result))
                    {
                        queue.Enqueue(result);
                    }
                }
            }
            return numbers.Sum();
        }

        public override List<(String, int, int)> ProcessInput(string[] input)
        {
            var lines = input[0]
                .Split(" ", StringSplitOptions.RemoveEmptyEntries)
                .Select(x => x.Replace("[", "").Replace("]", ""))
                .ToList();
            List<(String, int, int)> buttons = new List<(string, int, int)>();
            foreach (var line in lines)
            {
                if (line.Contains("*")) { buttons.Add((Buttons["*"], int.Parse(line[1..]), 0)); }
                else if (line.Contains("/")) { buttons.Add((Buttons["/"], int.Parse(line[1..]), 0)); }
                else if (line.Contains("->")) { buttons.Add((Buttons["->"], int.Parse(line[0..line.IndexOf('-')]), int.Parse(line[(line.IndexOf('>') + 1)..].ToString()))); }
                else if (line.Contains("oct")) { buttons.Add((Buttons["oct"], 0, 0)); }
                else if (line.Contains("bksp")) { buttons.Add((Buttons["bksp"], 0, 0)); }
                else { buttons.Add((Buttons["N"], int.Parse(line), 0)); }
            }
            return buttons;
        }

        // Dictionary<Expression, Button>
        private readonly Dictionary<string, string> Buttons = new Dictionary<string, string>()
        {
            { "N", "Append" }, { "*", "Multiply" }, { "/", "Divide" }, { "->", "Replace" }, { "oct", "Octal" }, { "bksp", "Backspace" }
        };

        // Dictionary<Button, Func<Screen value, Operator A, Operator B, Result>>
        private readonly Dictionary<string, Func<long, long, long, long>> operations = new Dictionary<string, Func<long, long, long, long>>()
        {
            { "Append", new Func<long, long, long, long>(Append) },
            { "Multiply", new Func<long, long, long, long>(Multiply) },
            { "Divide", new Func<long, long, long, long>(Divide) },
            { "Replace", new Func<long, long, long, long>(Replace) },
            { "Octal", new Func<long, long, long, long>(Octal) },
            { "Backspace", new Func<long, long, long, long>(Backspace) }
        };

        private static readonly Func<long, long, long, long> Append = (val, a, b) => val == 0 ? a : long.Parse($"{val}{a}");
        private static readonly Func<long, long, long, long> Multiply = (val, a, b) => val * a;
        private static readonly Func<long, long, long, long> Divide = (val, a, b) => val / a;
        private static readonly Func<long, long, long, long> Replace = (val, a, b) => long.Parse(val.ToString().Replace(a.ToString(), b.ToString()));
        private static readonly Func<long, long, long, long> Octal = (val, a, b) => val.DecimalToOctal();
        private static readonly Func<long, long, long, long> Backspace = (val, a, b) => val < 10 ? 0 : long.Parse(val.ToString().Remove(val.ToString().Length - 1));
    }
}
