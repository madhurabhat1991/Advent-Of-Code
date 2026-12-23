using System;
using System.Collections.Generic;
using System.Text;
using Template;

namespace _2015.Day05
{
    public class Day05 : Day<string[], long, long>
    {
        public override string DayNumber { get { return "05"; } }

        public override long PartOne(string[] input)
        {
            // use example1.txt
            long nice = 0;
            HashSet<char> vowels = new HashSet<char>() { 'a', 'e', 'i', 'o', 'u' };
            HashSet<string> naughtyWords = new HashSet<string>() { "ab", "cd", "pq", "xy" };
            foreach (var line in input)
            {
                int vowelCount = 0;
                bool repeats = false;
                bool naughty = false;
                for (int i = 0; i < line.Length && !naughty; i++)
                {
                    // check for vowel
                    if (vowels.Contains(line[i])) { vowelCount++; }
                    // check for repeating letters in a row
                    if (i + 1 < line.Length && line[i] == line[i + 1]) { repeats = true; }
                    // check for naughty words
                    if (i + 1 < line.Length && naughtyWords.Contains($"{line[i]}{line[i + 1]}")) { naughty = true; }
                }
                // is the line nice?
                if (vowelCount >= 3 && repeats && !naughty) { nice++; }
            }
            return nice;
        }

        public override long PartTwo(string[] input)
        {
            // use example2.txt
            long nice = 0;
            foreach (var line in input)
            {
                Dictionary<string, int> pairs = new Dictionary<string, int>();
                bool repeatingPairs = false;
                bool sandwich = false;
                for (int i = 0; i < line.Length; i++)
                {
                    // check for repeating pairs without overlapping
                    if (i + 1 < line.Length)
                    {
                        string pair = $"{line[i]}{line[i + 1]}";
                        if (pairs.TryGetValue(pair, out int index))
                        {
                            if (index != i) { repeatingPairs = true; }
                        }
                        else { pairs.Add(pair, i + 1); }
                    }
                    // check for sandwich trio
                    if (i + 2 < line.Length && line[i] == line[i + 2]) { sandwich = true; }
                    if (repeatingPairs && sandwich) { nice++; break; }
                }
            }
            return nice;
        }

        public override string[] ProcessInput(string[] input)
        {
            return input;
        }
    }
}
