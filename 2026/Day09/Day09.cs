using Helpers;
using System;
using System.Collections.Generic;
using System.Text;
using Template;

namespace _2026.Day09
{
    public class Day09 : Day<char[,], long, long>
    {
        public override string DayNumber { get { return "09"; } }

        public override long PartOne(char[,] input)
        {
            throw new NotImplementedException();
        }

        public override long PartTwo(char[,] input)
        {
            throw new NotImplementedException();
        }

        public override char[,] ProcessInput(string[] input)
        {
            return input.CreateGrid2D();
        }

        private char Obstruction = '#';
        private char Damaged = '.';
        private char Vertical = '|';
        private char Horizontal = '-';
        private char BottomToRight = 'F';
        private char BottomToLeft = '7';
        private char TopToRight = 'L';
        private char TopToLeft = 'J';
    }
}
