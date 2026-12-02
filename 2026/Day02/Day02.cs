using System;
using System.Collections.Generic;
using System.Text;
using Template;

namespace _2026.Day02
{
    public class Day02 : Day<List<Char>, long, long>
    {
        public override string DayNumber { get { return "02"; } }

        public override long PartOne(List<Char> input)
        {
            List<int> waypoints = Enumerable.Range(Indices.First().Value, Indices.Count).ToList();
            var currentIndex = Indices['r'];
            foreach (var next in input)
            {
                var nextIndex = waypoints[Indices[next]];
                if (nextIndex <= currentIndex)
                {
                    waypoints = waypoints.Select(x => x + Indices.Count).ToList();  // refresh values for next set
                    nextIndex = waypoints[Indices[next]];
                }
                currentIndex = nextIndex;
            }
            return currentIndex;
        }

        public override long PartTwo(List<Char> input)
        {
            long distance = 0;
            var occurrences = FindOccurrence(input);
            char current = 'r';
            while (occurrences.Count > 0)
            {
                var next = NextClosestWaypoint(occurrences, current);
                var occurrence = occurrences[next];
                var firstTrip = (Indices[next] - Indices[current]) <= 0 ? (Indices[next] - Indices[current] + Indices.Count) : Indices[next] - Indices[current];
                var subsequentTrips = Indices.Count * (occurrence - 1);
                distance += firstTrip + subsequentTrips;
                occurrences.Remove(next);
                current = next;
            }
            return distance;
        }

        public override List<Char> ProcessInput(string[] input)
        {
            return input[0].ToCharArray().ToList();
        }

        private Dictionary<char, int> Indices = new Dictionary<char, int>()
        {
            { 'r', 0 }, { 'o', 1 }, { 'y', 2 }, { 'g', 3 }, { 'b', 4 }, { 'v', 5 }
        };

        private Dictionary<char, int> FindOccurrence(List<Char> input)
        {
            Dictionary<char, int> dict = new Dictionary<char, int>();
            foreach (var ch in input)
            {
                if (dict.TryGetValue(ch, out int value))
                {
                    dict[ch]++;
                }
                else
                {
                    dict.Add(ch, 1);
                }
            }
            return dict;
        }

        private char NextClosestWaypoint(Dictionary<char, int> occurrences, char current)
        {
            if (occurrences.ContainsKey(current))
            {
                return current;
            }
            else
            {
                var nextIndex = (Indices[current] - 1) < 0 ? (Indices[current] - 1 + Indices.Count) : (Indices[current] - 1);
                return NextClosestWaypoint(occurrences, Indices.Where(x => x.Value == nextIndex).Select(x => x.Key).First());
            }
        }
    }
}
