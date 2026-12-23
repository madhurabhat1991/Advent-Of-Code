using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace Helpers
{
    public static class CollectionConverters
    {
        /// <summary>
        /// Convert each string in an array to int array
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static Int32[] StringArrayToIntArray(this String[] input)
        {
            return input.Select(line => Int32.Parse(line)).ToArray();
        }

        /// <summary>
        /// Convert each string in an array to int list
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static List<Int32> StringArrayToIntList(this String[] input)
        {
            return input.Select(line => Int32.Parse(line)).ToList();
        }

        /// <summary>
        /// Convert each string in an array to long list
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static List<Int64> StringArrayToLongList(this String[] input)
        {
            return input.Select(line => Int64.Parse(line)).ToList();
        }

        /// <summary>
        /// Convert each string in an array to ulong list
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static List<UInt64> StringArrayToUlongList(this String[] input)
        {
            return input.Select(line => UInt64.Parse(line)).ToList();
        }

        /// <summary>
        /// Convert each string in an array to BigInteger list
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static List<BigInteger> StringArrayToBigIntegerList(this String[] input)
        {
            return input.Select(line => BigInteger.Parse(line)).ToList();
        }

        /// <summary>
        /// Convert array of characters to a string
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static String CharArrayToString(this Char[] input)
        {
            return new string(input);
        }

        /// <summary>
        /// Convert list of characters to a string
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static String CharListToString(this List<Char> input)
        {
            return new string(input.ToArray());
        }
    }
}
