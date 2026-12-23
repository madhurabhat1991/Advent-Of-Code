using System;
using System.Collections.Generic;
using System.Text;
using Template;
using System.Linq;
using Helpers;

namespace _2015.Day07
{
    public class Day07 : Day<Dictionary<string, (string, string, string)>, long, long>
    {
        public override string DayNumber { get { return "07"; } }

        public override long PartOne(Dictionary<string, (string, string, string)> input)
        {
            return FindSignal(input, "a");
        }

        public override long PartTwo(Dictionary<string, (string, string, string)> input)
        {
            // get signal for a
            int a = (int)FindSignal(input, "a");
            // redo by overriding b with a's signal (my b was a known in input)
            return FindSignal(input, "a", new Dictionary<string, int>() { { "b", a } });
        }

        public override Dictionary<string, (string, string, string)> ProcessInput(string[] input)
        {
            // Dictionary<to, (gate, from1, from2)>
            Dictionary<string, (string, string, string)> connections = new Dictionary<string, (string, string, string)>();
            string[] gates = new string[] { "AND", "OR", "LSHIFT", "RSHIFT" };
            foreach (var line in input)
            {
                var splits = line.Split("->", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                if (gates.Any(splits[0].Contains))
                {
                    var operators = splits[0].Split(" ", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                    connections.Add(splits[1], (operators[1], operators[0], operators[2]));
                }
                else if (splits[0].Contains("NOT"))
                {
                    var operators = splits[0].Split("NOT", StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
                    connections.Add(splits[1], ("NOT", operators[0], String.Empty));
                }
                else
                {
                    connections.Add(splits[1], ("VALUE", splits[0], String.Empty));
                }
            }
            return connections;
        }

        private static int Operate(string gate, int a, int b) => gate switch
        {
            "AND" => a & b,
            "OR" => a | b,
            "NOT" => (ushort)~a,
            "LSHIFT" => a << b,
            "RSHIFT" => a >> b,
            "VALUE" => a,
            _ => throw new InvalidDataException("Gate not found!")
        };

        private long FindSignal(Dictionary<string, (string, string, string)> input, string find, Dictionary<string, int>? overrides = null)
        {
            int result = 0;
            Dictionary<string, int> knowns = overrides == null ? new Dictionary<string, int>() : new Dictionary<string, int>(overrides);
            // find unknowns starting from the letter to find
            Stack<string> unknowns = new([find]);
            while (unknowns.TryPeek(out var wire))
            {
                // do we know?
                if (knowns.TryGetValue(wire, out int value))
                {
                    result = value;
                    unknowns.Pop();
                }
                // get connection from input
                else if (input.TryGetValue(wire, out (string gate, string x, string y) connection))
                {
                    List<int> values = new List<int>();
                    // find value for each operand if known or number, otherwise unknown
                    foreach (var unknown in new string[] { connection.x, connection.y })
                    {
                        int val;
                        if (knowns.TryGetValue(unknown, out val) || int.TryParse(unknown, out val))
                        {
                            values.Add(val);
                        }
                        else if (!String.IsNullOrEmpty(unknown))
                        {
                            unknowns.Push(unknown);
                        }
                    }
                    // solve, add to known, remove from unknown
                    if (((connection.gate == "NOT" || connection.gate == "VALUE") && values.Count == 1) || (values.Count == 2))
                    {
                        result = Operate(connection.gate, values[0], values.Count > 1 ? values[1] : 0);
                        knowns.Add(wire, result);
                        unknowns.Pop();
                    }
                }
            }
            return result;
        }
    }
}
