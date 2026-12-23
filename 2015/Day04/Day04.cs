using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using Template;

namespace _2015.Day04
{
    public class Day04 : Day<string, long, long>
    {
        public override string DayNumber { get { return "04"; } }

        public override long PartOne(string input)
        {
            for (int number = 0; ; number++)
            {
                string hash = MD5Hash($"{input}{number}");
                if (hash.StartsWith("00000", StringComparison.Ordinal)) { return number; }
            }
        }

        public override long PartTwo(string input)
        {
            for (int number = 0; ; number++)
            {
                string hash = MD5Hash($"{input}{number}");
                if (hash.StartsWith("000000", StringComparison.Ordinal)) { return number; }
            }
        }

        public override string ProcessInput(string[] input)
        {
            return input[0];
        }

        private string MD5Hash(string input)
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(input);
            byte[] hashBytes = MD5.HashData(inputBytes);
            return Convert.ToHexString(hashBytes);
        }
    }
}
