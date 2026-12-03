using Helpers;
using System;
using System.Collections.Generic;
using System.Text;
using Template;

namespace _2026.Day03
{
    public class Day03 : Day<char[,], long, long>
    {
        public override string DayNumber { get { return "03"; } }

        public override long PartOne(char[,] input)
        {
            return FindSquares(input);
        }

        public override long PartTwo(char[,] input)
        {
            return FindSquares(input) + FindRotatedSquares(input);
        }

        public override char[,] ProcessInput(string[] input)
        {
            return input.CreateGrid2D();
        }

        private char Tree = '#';

        private long FindSquares(char[,] input)
        {
            long squares = 0;
            for (var r = 0; r < input.GetLength(0); r++)
            {
                for (var c = 0; c < input.GetLength(1); c++)
                {
                    var topLeft = input[r, c];
                    if (topLeft == Tree)
                    {
                        for (var c2 = c + 1; c2 < input.GetLength(1); c2++)
                        {
                            var topRight = input[r, c2];
                            if (topRight == Tree)
                            {
                                var distance = c2 - c;
                                var bottomLeft = (r + distance) < input.GetLength(0) ? input[r + distance, c] : ' ';
                                var bottomRight = (r + distance) < input.GetLength(0) && c2 < input.GetLength(1) ? input[r + distance, c2] : ' ';
                                if (bottomLeft == Tree && bottomRight == Tree)
                                {
                                    squares++;
                                }
                            }
                        }
                    }
                }
            }
            return squares;
        }

        private long FindRotatedSquares(char[,] input)
        {
            long squares = 0;
            for (var r = 0; r < input.GetLength(0); r++)
            {
                for (var c = 0; c < input.GetLength(1); c++)
                {
                    var topLeft = input[r, c];
                    if (topLeft == Tree)
                    {
                        for (var r2 = r + 1; r2 < input.GetLength(0); r2++)
                        {
                            for (var c2 = c + 1; c2 < input.GetLength(1); c2++)
                            {
                                var topRight = input[r2, c2];
                                if (topRight == Tree)
                                {
                                    var depth = r2 - r;
                                    var breadth = c2 - c;
                                    var bottomLeft = (r + breadth) < input.GetLength(0) && c - depth >= 0 ? input[r + breadth, c - depth] : ' ';
                                    var bottomRight = (r2 + breadth) < input.GetLength(0) && c2 - depth >= 0 ? input[r2 + breadth, c2 - depth] : ' ';
                                    if (bottomLeft == Tree && bottomRight == Tree)
                                    {
                                        squares++;
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return squares;
        }
    }
}
