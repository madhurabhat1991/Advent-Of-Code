using Helpers;
using System;
using System.Collections.Generic;
using System.Text;
using Template;

namespace _2015.Day06
{
    public class Day06 : Day<List<(string, (int, int), (int, int))>, long, long>
    {
        public override string DayNumber { get { return "06"; } }

        public override long PartOne(List<(string, (int, int), (int, int))> input)
        {
            // start with all turned off
            bool[,] grid = new bool[1000, 1000];
            foreach ((var command, (int r, int c) start, (int r, int c) end) in input)
            {
                for (int row = start.r; row <= end.r; row++)
                {
                    for (int col = start.c; col <= end.c; col++)
                    {
                        grid[row, col] = command == "on" ? true
                            : command == "off" ? false
                            : !grid[row, col];
                    }
                }
            }
            return grid.CountCellsEqualToValue(true);
        }

        public override long PartTwo(List<(string, (int, int), (int, int))> input)
        {
            int[,] grid = new int[1000, 1000];
            foreach ((var command, (int r, int c) start, (int r, int c) end) in input)
            {
                for (int row = start.r; row <= end.r; row++)
                {
                    for (int col = start.c; col <= end.c; col++)
                    {
                        grid[row, col] = command == "on" ? grid[row, col] + 1
                            : command == "off" ? grid[row, col] - (grid[row, col] > 0 ? 1 : 0)
                            : grid[row, col] + 2;
                    }
                }
            }
            long total = 0;
            foreach (var cell in grid) total += cell;
            return total;
        }

        public override List<(string, (int, int), (int, int))> ProcessInput(string[] input)
        {
            List<(string, (int, int), (int, int))> instructions = new List<(string, (int, int), (int, int))>();
            foreach (var line in input)
            {
                if (line.StartsWith("turn"))
                {
                    var splits = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    var start = splits[2].Split(',', StringSplitOptions.RemoveEmptyEntries);
                    var end = splits[4].Split(',', StringSplitOptions.RemoveEmptyEntries);
                    instructions.Add((splits[1], (int.Parse(start[0]), int.Parse(start[1])), (int.Parse(end[0]), int.Parse(end[1]))));
                }
                else if (line.StartsWith("toggle"))
                {
                    var splits = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    var start = splits[1].Split(',', StringSplitOptions.RemoveEmptyEntries);
                    var end = splits[3].Split(',', StringSplitOptions.RemoveEmptyEntries);
                    instructions.Add((splits[0], (int.Parse(start[0]), int.Parse(start[1])), (int.Parse(end[0]), int.Parse(end[1]))));
                }
            }
            return instructions;
        }
    }
}
