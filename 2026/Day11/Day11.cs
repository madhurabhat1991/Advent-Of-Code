using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using Template;

namespace _2026.Day11
{
    public class Day11 : Day<List<(string, char, string, string, char, string)>, long, long>
    {
        public override string DayNumber { get { return "11"; } }

        public override long PartOne(List<(string, char, string, string, char, string)> input)
        {
            long acc = Pi;
            foreach (var ins in input)
            {
                // compare if exists
                bool evaluate = false;
                if (ins.Item5 != default(char))
                {
                    long x = ins.Item4 == Accumulator ? acc : long.Parse(ins.Item4),
                        y = ins.Item6 == Accumulator ? acc : long.Parse(ins.Item6);
                    evaluate = ins.Item5 == '<' ? x < y : x > y;
                }
                // evaluate
                if (ins.Item5 == default(char) || evaluate)
                {
                    long a = ins.Item1 == Accumulator ? acc : long.Parse(ins.Item1),
                        b = ins.Item3 == Accumulator ? acc : long.Parse(ins.Item3);
                    acc = ins.Item2 == '+' ? a + b : a - b;
                }
            }
            return acc;
        }

        public override long PartTwo(List<(string, char, string, string, char, string)> input)
        {
            // for the final result to be 2026, work backward and check if each condition holds true
            // finding exact possible values, gave correct answer for example but ran forever on input
            // using a range of min-max, had to merge closer ranges for input
            var reverse = input.ToList();
            reverse.Reverse();

            HashSet<(long, long)> possible = new HashSet<(long, long)>() { (Pi, Pi) };
            foreach (var ins in reverse)
            {
                HashSet<(long, long)> nextPossible = new HashSet<(long, long)>();
                foreach (var pAcc in possible)
                {
                    var pMin = pAcc.Item1;
                    var pMax = pAcc.Item2;
                    if (ins.Item5 != default(char))
                    {
                        long threshold = long.Parse(ins.Item6);
                        // either the condition was true - evaluate acc range. does condition satisy the range? yes = possible.
                        var nextMin = SolveAcc(ins, pMin);
                        var nextMax = SolveAcc(ins, pMax);
                        if (nextMin > nextMax) (nextMin, nextMax) = (nextMax, nextMin);     // swap
                        if (ins.Item5 == '<')
                            nextMax = Math.Min(nextMax, threshold - 1);
                        else // >
                            nextMin = Math.Max(nextMin, threshold + 1);
                        if (nextMin <= nextMax)
                            nextPossible.Add((nextMin, nextMax));
                        // or the condition was false - acc range was already current range. does condition satisfy the range? no = possible.
                        nextMin = pMin;
                        nextMax = pMax;
                        if (ins.Item5 == '<')   // opposite of < is >=
                            nextMin = Math.Max(nextMin, threshold);
                        else // opposite of > is <=
                            nextMax = Math.Min(nextMax, threshold);
                        if (nextMin <= nextMax)
                            nextPossible.Add((nextMin, nextMax));
                    }
                    else
                    {
                        var nextMin = SolveAcc(ins, pMin);
                        var nextMax = SolveAcc(ins, pMax);
                        if (nextMin > nextMax) (nextMin, nextMax) = (nextMax, nextMin);     // swap
                        nextPossible.Add((nextMin, nextMax));
                    }
                }
                possible = MergeRanges(nextPossible);
            }
            return possible.Sum(x => x.Item2 - x.Item1 + 1);
        }

        public override List<(string, char, string, string, char, string)> ProcessInput(string[] input)
        {
            // List<(A, operator, B, X, comparator, Z)
            List<(string, char, string, string, char, string)> instructions = new List<(string, char, string, string, char, string)>();
            foreach (var line in input)
            {
                var splits = line[(line.IndexOf('=') + 2)..].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string a = splits[0], b = splits[2], x = "", y = ""; char op = splits[1][0], comp = default(char);
                if (splits.Count() > 3)
                {
                    x = splits[4]; y = splits[6]; comp = splits[5][0];
                }
                instructions.Add((a, op, b, x, comp, y));
            }
            return instructions;
        }

        private string Accumulator = "acc";
        private int Pi = 2026;

        private long SolveAcc((string, char, string, string, char, string) ins, long pVal)
        {
            var acc = pVal - (ins.Item1 == Accumulator ? (ins.Item2 == '-' ? -long.Parse(ins.Item3) : long.Parse(ins.Item3)) : long.Parse(ins.Item1));
            acc = ins.Item2 == '-' && ins.Item3 == Accumulator ? -acc : acc;
            return acc;
        }

        private HashSet<(long, long)> MergeRanges(HashSet<(long, long)> ranges)
        {
            if (ranges.Count <= 1) return ranges;

            // sort all ranges by their Min value (Item1)
            var sorted = ranges.OrderBy(r => r.Item1).ToList();
            var merged = new HashSet<(long, long)>();

            long curMin = sorted[0].Item1;
            long curMax = sorted[0].Item2;

            for (int i = 1; i < sorted.Count; i++)
            {
                // if the next range overlaps or touches curMax (e.g., (1, 5) and (6, 10)), combine them
                if (curMax == long.MaxValue || sorted[i].Item1 <= curMax + 1)
                {
                    curMax = Math.Max(curMax, sorted[i].Item2);
                }
                else
                {
                    // otherwise, save the finished range and start a new one
                    merged.Add((curMin, curMax));
                    curMin = sorted[i].Item1;
                    curMax = sorted[i].Item2;
                }
            }

            merged.Add((curMin, curMax));
            return merged;
        }

    }
}
