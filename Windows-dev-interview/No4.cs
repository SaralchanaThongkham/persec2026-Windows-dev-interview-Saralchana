using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Windows_dev_interview
{
    internal class No4
    {
        private static readonly Dictionary<int, string> IntToRomanMap = new Dictionary<int, string>
        {
            {1000, "M"}, {900, "CM"}, {500, "D"}, {400, "CD"}, {100, "C"},
            {90, "XC"}, {50, "L"}, {40, "XL"}, {10, "X"}, {9, "IX"}, {5, "V"}, {4, "IV"}, {1, "I"}
        };

        
        public static string ToRoman(int number)
        {
            string result = "";
            foreach (var item in IntToRomanMap.OrderByDescending(x => x.Key))
            {
                while (number >= item.Key)
                {
                    result += item.Value;
                    number -= item.Key;
                }
            }
            return result;
        }

        
        public static int FromRoman(string roman)
        {
            
            var values = new Dictionary<char, int> { { 'I', 1 }, { 'V', 5 }, { 'X', 10 }, { 'L', 50 }, { 'C', 100 }, { 'D', 500 }, { 'M', 1000 } };
            int total = 0;
            for (int i = 0; i < roman.Length; i++)
            {
                if (i + 1 < roman.Length && values[roman[i]] < values[roman[i + 1]])
                    total -= values[roman[i]];
                else
                    total += values[roman[i]];
            }
            return total;
        }
    }
}
