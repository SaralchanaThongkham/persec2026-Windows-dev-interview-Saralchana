using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Windows_dev_interview
{
    internal class No6
    {
        public static List<int> Tribonacci(int[] signature, int n)
        {
            
            if (n == 0) return new List<int>();

            
            if (n <= signature.Length) return signature.Take(n).ToList();

            
            List<int> result = signature.ToList();

            
            for (int i = signature.Length; i < n; i++)
            {
                
                int nextVal = result[i - 1] + result[i - 2] + result[i - 3];
                result.Add(nextVal);
            }

            return result;
        }
    }
}
