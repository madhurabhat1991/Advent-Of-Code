using Helpers;
using System;
using System.Collections.Generic;
using System.Text;
using Template;

namespace _2026.Day04
{
    public class Day04 : Day<List<string>, long, long>
    {
        public override string DayNumber { get { return "04"; } }

        public override long PartOne(List<string> input)
        {
            long instructions = 0;
            foreach (string barcode in input)
            {
                instructions += FindInstructions(barcode);
            }
            return instructions;
        }

        public override long PartTwo(List<string> input)
        {
            string barcode = String.Concat(input);
            return FindInstructions(barcode);
        }

        public override List<string> ProcessInput(string[] input)
        {
            return input.ToList();
        }

        private char Unknown = '?';
        private char Random = 'x';

        private long FindInstructions(string barcode)
        {
            long instructions = 0;
            HashSet<char> uniqueColors = new HashSet<char>(barcode);
            // all unknowns or all same color = 1 instruction
            if (uniqueColors.Count == 1) { instructions++; }
            // all different colors = barcode length
            else if (!uniqueColors.Contains(Unknown) && uniqueColors.Count == barcode.Length) { instructions += barcode.Length; }
            // one color and all unknowns = 1 instruction
            else if (uniqueColors.Contains(Unknown) && uniqueColors.Count == 2) { instructions++; }
            // find sequence length = instruction
            else
            {
                // test for every length greater than 1
                for (var len = 2; len <= barcode.Length; len++)
                {
                    string test = barcode[0..len];
                    bool isMatch = true;
                    for (var i = len; i < barcode.Length; i += len)
                    {
                        // compare with next same length or rest of the barcode
                        string compare = barcode[i..Math.Min(i + len, barcode.Length)];

                        // replace any known colors from each other; assign random at first, replace if avail later
                        if (test.Contains(Unknown) || test.Contains(Random) || compare.Contains(Unknown))
                        {
                            for (int t = 0; t < test.Length; t++)
                            {
                                char[] cList = test.ToCharArray();
                                cList[t] = (test[t] == Unknown || test[t] == Random) && t < compare.Length && compare[t] != Unknown ? compare[t]    // known
                                    : test[t] == Unknown ? Random     //random
                                    : test[t];
                                test = new string(cList);
                            }
                            for (int c = 0; c < compare.Length; c++)
                            {
                                if (compare[c] == Unknown && test[c] != Unknown)
                                {
                                    char[] cList = compare.ToCharArray();
                                    cList[c] = test[c];
                                    compare = new string(cList);
                                }
                            }
                        }

                        // exact match or partial when leftover
                        if (!test.StartsWith(compare))
                        {
                            isMatch = false;
                            break;
                        }
                    }

                    if (isMatch)
                    {
                        instructions += len;
                        break;
                    }
                }
            }
            return instructions;
        }
    }
}
