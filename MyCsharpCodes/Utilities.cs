using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyCsharpCodes
{
    internal class Utilities
    {
        public static String mergeStrings(String str1, String str2)
        {
            int minLength = Math.Min(str1.Length, str2.Length);
            string largerString = str1.Length >= str2.Length ? str1 : str2;
            StringBuilder merged = new StringBuilder();
            for (int i = 0; i < minLength; i++)
            {
                merged.Append(str1[i]);
                merged.Append(str2[i]);
            }
            merged.Append(largerString.Substring(minLength));
            return merged.ToString();
        }
        public static Char FindTheDifference(string s, string t)
        {
            int[] charCount = new int[26];
            foreach (char c in s)
            {
                charCount[c - 'a']++;
            }
            foreach (char c in t)
            {
                charCount[c - 'a']--;
                if (charCount[c - 'a'] < 0)
                {
                    return c;
                }
            }
            return '\0'; // This line should never be reached if input is valid
        }
    }
}
