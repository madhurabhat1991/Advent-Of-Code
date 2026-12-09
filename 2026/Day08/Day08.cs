using System;
using System.Collections.Generic;
using System.Text;
using Template;

namespace _2026.Day08
{
    public class Day08 : Day<(string, int, int), string, string>
    {
        public override string DayNumber { get { return "08"; } }

        public override string PartOne((string, int, int) input)
        {
            string result = input.Item1;
            int start = input.Item2;
            int length = input.Item3;

            int i = 0;
            while (result.Length <= start + length)
            {
                var rev = result.Substring(i, i + 1).ToCharArray();
                Array.Reverse(rev);
                result = $"{result}{new string(rev)}";
                i++;
            }

            return result.Substring(start - 1, length);
        }

        public override string PartTwo((string, int, int) input)
        {
            // C# string is limited to int.MaxValue
            // need to find repeating pattern/equation
            throw new NotImplementedException();
        }

        public override (string, int, int) ProcessInput(string[] input)
        {
            return (input[0][(input[0].IndexOf(':') + 2)..],
                int.Parse(input[1][(input[1].IndexOf(':') + 2)..]),
                int.Parse(input[2][(input[2].IndexOf(':') + 2)..]));
        }
    }
}
