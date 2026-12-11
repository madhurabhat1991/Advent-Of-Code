using Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Xml.Linq;
using Template;

namespace _2026.Day10
{
    public class Day10 : Day<List<char[,]>, long, long>
    {
        public override string DayNumber { get { return "10"; } }

        public override long PartOne(List<char[,]> input)
        {
            long result = 1;
            foreach (var region in input)
            {
                var robots = region.GetCellsEqualToValue(Robot);
                long instructions = 0;
                foreach (var robot in robots)
                {
                    // PriorityQueue<(current position, HashSet<visited>), cost>
                    PriorityQueue<((char, int, int), HashSet<(char, int, int)>), long> paths = new PriorityQueue<((char, int, int), HashSet<(char, int, int)>), long>();
                    paths.Enqueue((robot, new HashSet<(char, int, int)>()), 0);
                    while (paths.TryDequeue(out var next, out long cost))
                    {
                        var position = next.Item1;
                        var visited = next.Item2;
                        visited.Add(position);
                        // reached shelter?
                        if (position.Item1 == Shelter) { instructions += cost; break; }
                        // travel along path
                        var neighbors = region.GetNeighbors(position.Item2, position.Item3, includeDiagonal: false)
                            .Where(x => x.Item1 == Path || x.Item1 == Shelter).ToList();
                        foreach (var neighbor in neighbors)
                        {
                            if (!visited.Contains(neighbor))
                            {
                                paths.Enqueue((neighbor, visited), cost + 1);
                            }
                        }
                    }
                }
                result *= instructions;
            }
            return result;
        }

        public override long PartTwo(List<char[,]> input)
        {
            // this logic is wrong. revisit does not unlock only after reaching S
            // in ex region 1, 3rd robot goes right and returns same way to go to S. this wont be able to travel. need new logic.
            long result = 1;
            // PriorityQueue<(List<(current position, revisit)>, HashSet<visited>), cost>
            PriorityQueue<(List<((char, int, int), bool)>, HashSet<(char, int, int)>), long> paths
                = new PriorityQueue<(List<((char, int, int), bool)>, HashSet<(char, int, int)>), long>();
            foreach (var region in input)
            {
                var robots = region.GetCellsEqualToValue(Robot);
                paths.Enqueue((robots.Select(x => (x, false)).ToList(), new HashSet<(char, int, int)>()), 0);
                while (paths.TryDequeue(out var next, out long cost))
                {
                    var positions = next.Item1.ToList();
                    var visited = next.Item2.ToHashSet();
                    positions.ForEach(x => visited.Add(x.Item1));
                    // reached shelter?
                    if (positions.All(x => x.Item1.Item1 == Shelter))
                    {
                        result *= cost; break;
                    }
                    // Try to move in all directions
                    paths = TryMove(region, positions, visited, cost, paths, Up);
                    paths = TryMove(region, positions, visited, cost, paths, Right);
                    paths = TryMove(region, positions, visited, cost, paths, Down);
                    paths = TryMove(region, positions, visited, cost, paths, Left);
                }
            }
            return result;
            //throw new NotImplementedException();
        }

        public override List<char[,]> ProcessInput(string[] input)
        {
            return input.Blocks().Select(x => x.ToArray().CreateGrid2D()).ToList();
        }

        private char Path = '.';
        private char Crystal = '#';
        private char Robot = '@';
        private char Shelter = 'S';

        private char Up = 'U';
        private char Right = 'R';
        private char Down = 'D';
        private char Left = 'L';

        private PriorityQueue<(List<((char, int, int), bool)>, HashSet<(char, int, int)>), long> TryMove(char[,] region, List<((char, int, int), bool)> positions,
            HashSet<(char, int, int)> visited, long cost, PriorityQueue<(List<((char, int, int), bool)>, HashSet<(char, int, int)>), long> paths,
            char direction)
        {
            bool moved = false;
            List<((char, int, int), bool)> newPositions = new List<((char, int, int), bool)>();
            foreach (var position in positions)
            {
                var robot = position.Item1;
                var revisit = position.Item2;
                (char, int, int) neighbor = robot;
                if (direction == Up) { neighbor = region.GetTopCell(robot.Item2, robot.Item3); }
                else if (direction == Right) { neighbor = region.GetRightCell(robot.Item2, robot.Item3); }
                else if (direction == Down) { neighbor = region.GetBottomCell(robot.Item2, robot.Item3); }
                else { neighbor = region.GetLeftCell(robot.Item2, robot.Item3); }

                if ((neighbor.Item1 == Path || neighbor.Item1 == Shelter) && (!visited.Contains(neighbor) || revisit))
                {
                    moved = true;
                    revisit = neighbor.Item1 == Shelter ? true : revisit;
                    newPositions.Add((neighbor, revisit));
                }
                else if (neighbor.Item1 == Crystal) { newPositions.Add((robot, revisit)); }
            }
            if (moved) { paths.Enqueue((newPositions, visited.ToHashSet()), cost + 1); }
            return paths;
        }
    }
}
