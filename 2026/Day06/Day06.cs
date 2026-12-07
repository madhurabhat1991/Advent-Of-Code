using Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using Template;
using static System.Net.Mime.MediaTypeNames;

namespace _2026.Day06
{
    public class Day06 : Day<Dictionary<int, List<int>>, long, string>
    {
        public override string DayNumber { get { return "06"; } }

        public override long PartOne(Dictionary<int, List<int>> input)
        {
            int side = FindSide(input);

            // To get to the center of a square grid of points with a side of x
            // start from any corner that is connected to 2 lights, maintain visited to avoid backing, accumulate path score
            // find the diagonal point of the current corner = common connection from the connections of current point
            // first point to be reached with x path score is the center of the square
            // 1-2-.
            // | | |
            // 2-3-.
            // | | |
            // .-.-.
            HashSet<int> visited = new HashSet<int>();
            visited = new HashSet<int>();
            int next = input.Where(x => x.Value.Count == 2).Select(x => x.Key).First();
            while (side > 0)
            {
                visited.Add(next);
                var connections = input[next].Where(x => !visited.Contains(x)).ToList();
                connections.ForEach(x => visited.Add(x));
                side--;
                next = connections.Select(x => input[x])
                    .Aggregate((previousList, nextList) => previousList.Intersect(nextList).ToList())
                    .Where(x => !visited.Contains(x))
                    .First();
                side--;
            }
            return next;
        }

        public override string PartTwo(Dictionary<int, List<int>> input)
        {
            (int, int) coord1 = (0, 0);
            (int, int) coord2 = (0, 0);
            (int, int) coord3 = (0, 0);
            (int, int) coord2026 = (0, 0);  // Part 2

            // assume and assign first 2 places in grid from (0,0) and (0,1)
            // traverse through till (x, x) while finding remaining connection and diagonal
            int side = FindSide(input);
            int[,] grid = new int[side + 1, side + 1];
            HashSet<int> visited = new HashSet<int>();
            Queue<(int, int)> queue = new Queue<(int, int)>();
            // (0,0)
            int corner = input.Where(x => x.Value.Count == 2).Select(x => x.Key).First();
            grid[0, 0] = corner;
            visited.Add(corner);
            queue.Enqueue((0, 0));
            // (0,1)
            int next = input[corner].First();
            grid[0, 1] = next;
            visited.Add(next);
            queue.Enqueue((0, 1));

            while (queue.Count > 0)
            {
                var (row, col) = queue.Dequeue();
                next = grid[row, col];
                // have you found ID 1, 2, 3 or 2026?
                if (next == 1) { coord1 = (row, col); }
                else if (next == 2) { coord2 = (row, col); }
                else if (next == 3) { coord3 = (row, col); }
                else if (next == 2026) { coord2026 = (row, col); }
                // find remaining connection and assign it to the remaining adjacent empty cell
                var adjacent = input[next].FirstOrDefault(x => !visited.Contains(x));
                var (rowRight, colRight) = (0, 0);
                var (rowBottom, colBottom) = (0, 0);
                if (col + 1 < grid.GetLength(1))
                {
                    (rowRight, colRight) = (row, col + 1);
                }
                if (row + 1 < grid.GetLength(0))
                {
                    (rowBottom, colBottom) = (row + 1, col);
                }
                if (adjacent != 0)  // Default = still not visited
                {
                    if ((rowRight, colRight) != (0, 0) && grid[rowRight, colRight] == 0)
                    {
                        grid[rowRight, colRight] = adjacent;
                        queue.Enqueue((rowRight, colRight));
                    }
                    else if ((rowBottom, colBottom) != (0, 0) && grid[rowBottom, colBottom] == 0)
                    {
                        grid[rowBottom, colBottom] = adjacent;
                        queue.Enqueue((rowBottom, colBottom));
                    }
                    visited.Add(adjacent);
                }
                // find diagonal point, common from the connections
                if (row + 1 < grid.GetLength(0) && col + 1 < grid.GetLength(1))
                {
                    var connections = new List<int>() { grid[rowRight, colRight], grid[rowBottom, colBottom] };
                    var diagonal = connections.Select(x => input[x])
                        .Aggregate((previousList, nextList) => previousList.Intersect(nextList).ToList())
                        .Where(x => !visited.Contains(x))
                        .First();
                    grid[row + 1, col + 1] = diagonal;
                    visited.Add(diagonal);
                    queue.Enqueue((row + 1, col + 1));
                }
            }
            // grid.Print();

            // find the actual co-ordinates - determined direction by hand
            int x = PartTwo1.Item1 - coord1.Item1 + coord2026.Item1;
            int y = PartTwo1.Item2 + coord1.Item2 - coord2026.Item2;

            return $"{x},{y}";
        }

        public override Dictionary<int, List<int>> ProcessInput(string[] input)
        {
            // Dictionary<light, List<connections>>
            Dictionary<int, List<int>> lights = new Dictionary<int, List<int>>();
            foreach (var line in input)
            {
                var blocks = line.Split('-', StringSplitOptions.RemoveEmptyEntries);
                var light = int.Parse(blocks[0]);
                var conns = blocks[1].Split(',', StringSplitOptions.RemoveEmptyEntries).StringArrayToIntList();
                foreach (var conn in conns)
                {
                    // add connection both ways
                    if (lights.ContainsKey(light))
                    {
                        lights[light].Add(conn);
                    }
                    else
                    {
                        lights[light] = new List<int>() { conn };
                    }
                    if (lights.ContainsKey(conn))
                    {
                        lights[conn].Add(light);
                    }
                    else
                    {
                        lights[conn] = new List<int>() { light };
                    }
                }
            }
            return lights;
        }

        private (int, int) PartOne1 = (11, 20);
        private (int, int) PartOne2 = (10, 22);
        private (int, int) PartOne3 = (12, 20);

        private (int, int) PartTwo1 = (47, 30);
        private (int, int) PartTwo2 = (29, 59);
        private (int, int) PartTwo3 = (56, 35);

        private int FindSide(Dictionary<int, List<int>> input)
        {
            // find the length of the side of the square grid = x
            // start from any corner that is connected to 2 lights, maintain visited to avoid backing, accumulate path score
            // traverse through the points with 2 or 3 connections until you reach another corner with 2 connections
            int side = 0;
            HashSet<int> visited = new HashSet<int>();
            int next = input.Where(x => x.Value.Count == 2).Select(x => x.Key).First();
            while (true)
            {
                side++;
                visited.Add(next);
                next = input[next].First(x => !visited.Contains(x) && (input[x].Count == 2 || input[x].Count == 3));
                if (input[next].Count == 2) { break; }
            }
            return side;
        }
    }
}
