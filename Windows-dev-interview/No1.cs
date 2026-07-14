using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Windows_dev_interview
{
    internal class No1
    {
        public static bool IsValidBracket(string input)
        {
            Stack<char> stack = new Stack<char>();

            foreach (char c in input)
            {
                // ตรวจวงเล็บ
                if (c == '(' || c == '[' || c == '{')
                {
                    stack.Push(c);
                }
                // เช็ควงเล็บว่าคู่กันมั้ย
                else if (c == ')' || c == ']' || c == '}')
                {
                    if (stack.Count == 0) return false;

                    char open = stack.Pop();
                    if ((c == ')' && open != '(') ||
                        (c == ']' && open != '[') ||
                        (c == '}' && open != '{'))
                    {
                        return false;
                    }
                }
            }

            
            return stack.Count == 0;
        }
    }
}
