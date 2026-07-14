using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Windows_dev_interview
{
    internal class No5
    {
        public static int SortDigitsDescending(int number)
        {
            
            string sortedStr = new string(number.ToString().OrderByDescending(c => c).ToArray());
            return int.Parse(sortedStr);
        }
    }
}
