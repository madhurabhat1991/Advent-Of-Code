using System;

namespace Helpers
{
    public static class NumberConverters
    {
        /// <summary>
        /// Convert char to int
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        public static Int32 CharToInt(this Char input)
        {
            return input - '0';
        }

        /// <summary>
        /// Convert hexadecimal to decimal number
        /// </summary>
        /// <param name="hex"></param>
        /// <returns></returns>
        public static Int32 HexToDecimal(this String hex)
        {
            return Int32.Parse(hex, System.Globalization.NumberStyles.HexNumber);
        }

        /// <summary>
        /// Convert binary string to decimal number
        /// </summary>
        /// <param name="binary"></param>
        /// <returns></returns>
        public static Int64 StringBinaryToDecimal(this String binary)
        {
            return Convert.ToInt64(binary, 2);
        }

        /// <summary>
        /// Convert Decimal number to Octal Number
        /// </summary>
        /// <param name="dec"></param>
        /// <returns></returns>
        public static long DecimalToOctal(this long dec)
        {
            return long.Parse(Convert.ToString(dec, 8));
        }
    }
}
