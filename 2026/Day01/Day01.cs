using Helpers;
using System;
using System.Collections.Generic;
using System.Text;
using Template;

namespace _2026.Day01
{
    public class Day01 : Day<List<long>, long, long>
    {
        public override string DayNumber { get { return "01"; } }

        public override long PartOne(List<long> input)
        {
            return FindOccurrence(input).OrderByDescending(x => x.Value).Take(3).Select(x => x.Key).Aggregate((x, y) => x * y);
        }

        public override long PartTwo(List<long> input)
        {
            return FindOccurrence(input).OrderBy(x => x.Value).Take(3).Select(x => x.Key).Aggregate((x, y) => x * y);
        }

        public override List<long> ProcessInput(string[] input)
        {
            return input.StringArrayToLongList();
        }

        private Dictionary<long, int> FindOccurrence(List<long> input)
        {
            Dictionary<long, int> dict = new Dictionary<long, int>();
            foreach (long num in input)
            {
                if (dict.TryGetValue(num, out int value))
                {
                    dict[num]++;
                }
                else
                {
                    dict.Add(num, value);
                }
            }
            return dict;
        }
    }
}
