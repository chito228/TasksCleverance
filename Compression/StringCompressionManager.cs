using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Compression
{
    internal static class StringCompressionManager
    {
        private static string PreprocessingString(string valueString)
        {
            if (string.IsNullOrEmpty(valueString))
            {
                return string.Empty;
            }
            if (Regex.IsMatch(valueString, "[A-ZА-ЯЁ]"))
            {
                valueString = valueString.ToLower();
            }
            return valueString;
        }
        internal static string Compression(string valueString)
        {
            valueString = PreprocessingString(valueString);

            int number = 1;
            string compressionString = "";
            for (int i = 0; i < valueString.Length; i++)
            {
                try
                {
                    if (valueString[i] == valueString[i + 1])
                    {
                        number++;
                    }
                    else
                    {
                        compressionString += valueString[i];
                        if (number > 1)
                        {
                            compressionString += number;
                        }
                        number = 1;
                    }
                }
                catch (IndexOutOfRangeException)
                {
                    compressionString += valueString[i];
                    if (number > 1)
                    {
                        compressionString += number;
                    }
                    number = 1;
                }
            }
            return compressionString;
        }
        public static string Decompression(string compressionString)
        {
            compressionString = PreprocessingString(compressionString);
            string decompressionString = "";
            int num = 0;
            for (int i = 0; i < compressionString.Length; i++)
            {
                try
                {
                    if (char.IsLetter(compressionString[i]))
                    {
                        if (char.IsDigit(compressionString[i + 1]))
                        {
                            num = compressionString[i + 1] - '0';
                            decompressionString += new string(compressionString[i], num);
                            num = 0;
                            i++;
                        }
                        else
                        {
                            decompressionString += compressionString[i];
                        }
                    }
                    else
                    {
                        return compressionString;
                    }
                }
                catch (IndexOutOfRangeException)
                {
                    return compressionString;
                }
            }
            return decompressionString;
        }
    }
}
