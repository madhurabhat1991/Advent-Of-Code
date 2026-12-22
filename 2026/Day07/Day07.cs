using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using Template;

namespace _2026.Day07
{
    public class Day07 : Day<Dictionary<string, List<(string, string, string)>>, string, string>
    {
        public override string DayNumber { get { return "07"; } }

        public override string PartOne(Dictionary<string, List<(string, string, string)>> input)
        {
            // use example1.txt for part 1
            string result = "";
            string name = "SHOVEL";
            Dictionary<string, string> knowns = new Dictionary<string, string>();
            Stack<(string, (string, string, string))> unknowns = new Stack<(string, (string, string, string))>();

            var find = (name, input[name].First());
            unknowns.Push(find);
            while (unknowns.TryPeek(out find))
            {
                var who = find.Item1;
                var where = find.Item2;
                if (where.Item1 == "from")
                {
                    string offset = where.Item2;
                    string coordinates = "";
                    // check if known
                    if (knowns.ContainsKey(where.Item3))
                    {
                        coordinates = knowns[where.Item3];
                    }
                    else if (input.ContainsKey(where.Item3) && input[where.Item3].Any(x => x.Item1 == "at"))
                    {
                        coordinates = input[where.Item3].First(x => x.Item1 == "at").Item2;
                    }
                    if (!String.IsNullOrEmpty(coordinates))
                    {
                        // solve
                        result = OffsetCoordinates(ParseOffset(offset), ParseCoordinates(coordinates));
                        // add to knowns
                        knowns.Add(who, result);
                        // remove from unknowns
                        unknowns.Pop();
                    }
                    else if (input.ContainsKey(where.Item3))
                    {
                        // add to unknowns
                        foreach (var item in input[where.Item3])
                        {
                            unknowns.Push((where.Item3, item));
                        }
                    }
                }
                else if (where.Item1 == "between")
                {
                    List<string> coordinates = new List<string>();
                    foreach (var point in new List<string>() { where.Item2, where.Item3 })
                    {
                        // check if known
                        if (knowns.ContainsKey(point))
                        {
                            coordinates.Add(knowns[point]);
                        }
                        else if (input.ContainsKey(point) && input[point].Any(x => x.Item1 == "at"))
                        {
                            coordinates.Add(input[point].First(x => x.Item1 == "at").Item2);
                        }
                        else if (input.ContainsKey(point))
                        {
                            // add to unknowns
                            foreach (var item in input[point])
                            {
                                unknowns.Push((point, item));
                            }
                        }
                    }
                    if (coordinates.Count == 2)
                    {
                        // solve
                        result = BetweenCoordinates(ParseCoordinates(coordinates[0]), ParseCoordinates(coordinates[1]));
                        // add to knowns
                        knowns.Add(who, result);
                        // remove from unknowns
                        unknowns.Pop();
                    }
                }
            }
            return result;
        }

        public override string PartTwo(Dictionary<string, List<(string, string, string)>> input)
        {
            // use example2.txt for part 2, skip part 1 - no given example from AOC website for finding X = expect 0,0
            // tried with Part 1 code and did not work - a) changing the name to X. b) find SHOVEL, gather knowns, find X using knowns
            // there are instructions which cannot be derived left to right
            // also need to solve for the unknown variables on the right using linear equation
            string result = "";
            string name = "X";
            throw new NotImplementedException();
        }

        public override Dictionary<string, List<(string, string, string)>> ProcessInput(string[] input)
        {
            // Dictionary<Point, List<(Direction, Value1, Value2)>>
            Dictionary<string, List<(string, string, string)>> ins = new Dictionary<string, List<(string, string, string)>>();
            foreach (string line in input)
            {
                var splits = line.Split(" ", StringSplitOptions.RemoveEmptyEntries);
                (string, string, string) val = default;
                if (line.Contains("at"))
                {
                    val = ("at", splits[3], "");
                }
                else if (line.Contains("from"))
                {
                    val = ("from", splits[2], splits[4]);
                }
                else if (line.Contains("between"))
                {
                    val = ("between", splits[3], splits[5]);
                }
                if (!ins.ContainsKey(splits[0])) { ins.Add(splits[0], new List<(string, string, string)>() { val }); }
                else { ins[splits[0]].Add(val); }
            }
            return ins;
        }

        private (char, long, char, long) ParseOffset(string offset)
        {
            var splits = offset.Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
            return (splits[0][0], long.Parse(splits[0][1..]), splits[1][0], long.Parse(splits[1][1..]));
        }

        private (long, long) ParseCoordinates(string coordinates)
        {
            var splits = coordinates.Split(",", StringSplitOptions.RemoveEmptyEntries).ToList();
            return (long.Parse(splits[0]), long.Parse(splits[1]));
        }

        private string OffsetCoordinates((char, long, char, long) offset, (long, long) coordinates)
        {
            var x = (offset.Item1 == '+' ? coordinates.Item1 + offset.Item2 : coordinates.Item1 - offset.Item2);
            var y = (offset.Item3 == '+' ? coordinates.Item2 + offset.Item4 : coordinates.Item2 - offset.Item4);
            return $"{x},{y}";
        }

        private string BetweenCoordinates((long, long) coordinates1, (long, long) coordinates2)
        {
            var x = (coordinates1.Item1 + coordinates2.Item1) / 2;
            var y = (coordinates1.Item2 + coordinates2.Item2) / 2;
            return $"{x},{y}";
        }
    }
}
