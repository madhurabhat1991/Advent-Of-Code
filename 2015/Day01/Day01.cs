using System;
using System.Collections.Generic;
using System.Text;
using Template;

namespace _2015.Day01
{
    public class Day01 : Day<string, long, long>
    {
        public override string DayNumber { get { return "01"; } }

        public override long PartOne(string input)
        {
            long floor = 0;
            foreach (var c in input)
            {
                if (c == '(') { floor++; }
                else if (c == ')') { floor--; }
            }
            return floor;
        }

        public override long PartTwo(string input)
        {
            long floor = 0;
            for (int position = 0; position < input.Length; position++)
            {
                if (input[position] == '(') { floor++; }
                else if (input[position] == ')') { floor--; }

                if (floor == -1) { return position + 1; }
            }
            throw new InvalidDataException("Santa never went to the basement!");
        }

        public override string ProcessInput(string[] input)
        {
            return input[0];
        }
    }
}
