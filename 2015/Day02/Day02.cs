using System;
using System.Collections.Generic;
using System.Text;
using Template;

namespace _2015.Day02
{
    public class Day02 : Day<List<(int, int, int)>, long, long>
    {
        public override string DayNumber { get { return "02"; } }

        public override long PartOne(List<(int, int, int)> input)
        {
            long result = 0;
            foreach ((int l, int w, int h) in input)
            {
                long a = l * w, b = w * h, c = h * l;
                result += (2 * (a + b + c)) + Math.Min(a, Math.Min(b, c));
            }
            return result;
        }

        public override long PartTwo(List<(int, int, int)> input)
        {
            long result = 0;
            foreach ((int l, int w, int h) in input)
            {
                //long smallestPerimeter = new List<int>() { l, w, h }.Order().Take(2).Select(x => 2 * x).Sum();    // inefficient, use math
                int largestSide = Math.Max(l, Math.Max(w, h));
                int smallestPerimeter = 2 * (l + w + h - largestSide);  // remove the largest side, add 2 smallest sides, mul by 2
                int volume = l * w * h;
                result += smallestPerimeter + volume;
            }
            return result;
        }

        public override List<(int, int, int)> ProcessInput(string[] input)
        {
            List<(int, int, int)> dimensions = new List<(int, int, int)>();
            foreach (var line in input)
            {
                var splits = line.Split('x', StringSplitOptions.RemoveEmptyEntries);
                dimensions.Add((int.Parse(splits[0]), int.Parse(splits[1]), int.Parse(splits[2])));
            }
            return dimensions;
        }
    }
}
