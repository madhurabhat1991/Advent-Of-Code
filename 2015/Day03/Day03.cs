using System;
using System.Collections.Generic;
using System.Text;
using Template;

namespace _2015.Day03
{
    public class Day03 : Day<string, long, long>
    {
        public override string DayNumber { get { return "03"; } }

        public override long PartOne(string input)
        {
            (int, int) house = (0, 0);
            HashSet<(int, int)> visited = new HashSet<(int, int)>() { house };
            foreach (var direction in input)
            {
                house = Move(house, direction);
                visited.Add(house);
            }
            return visited.Count;
        }

        public override long PartTwo(string input)
        {
            (int, int) santa = (0, 0), robot = (0, 0);
            HashSet<(int, int)> visited = new HashSet<(int, int)>() { santa };
            for (int s = 0, r = 1; s < input.Length; s += 2, r += 2)
            {
                santa = Move(santa, input[s]);
                visited.Add(santa);
                if (r < input.Length)   // handles odd length, one move left for santa
                {
                    robot = Move(robot, input[r]);
                    visited.Add(robot);
                }
            }
            return visited.Count;
        }

        public override string ProcessInput(string[] input)
        {
            return input[0];
        }

        private static (int, int) Move((int row, int col) now, char direction) => direction switch
        {
            '^' => (now.row - 1, now.col),
            'v' => (now.row + 1, now.col),
            '>' => (now.row, now.col + 1),
            '<' => (now.row, now.col - 1),
            _ => throw new InvalidDataException("Direction not found!")
        };
    }
}
