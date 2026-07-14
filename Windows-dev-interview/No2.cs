using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Windows_dev_interview
{
    internal class No2
    {
        public static string[] SortStrings(string[] input)
        {
            // ใช้ LINQ เพื่อจัดเรียง
            
            return input.OrderBy(s => new string(s.Where(char.IsLetter).ToArray()))
                        .ThenBy(s => int.Parse(new string(s.Where(char.IsDigit).ToArray())))
                        .ToArray();
        }
    }
}
