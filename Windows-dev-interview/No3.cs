using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Windows_dev_interview
{
    internal class No3
    {
        public static List<string> Autocomplete(string search, string[] items, int maxResult)
        {
            return items
                // 1. กรองคำที่มี search อยู่ในข้อความ 
                .Where(item => item.Contains(search, StringComparison.OrdinalIgnoreCase))
                // 2. เงื่อนไข:
                // - ขึ้นต้นด้วยคำที่ค้นหาอยู่ลำดับแรก
                // - ถ้าไม่ใช่ให้เรียงตามตัวอักษร
                .OrderByDescending(item => item.StartsWith(search, StringComparison.OrdinalIgnoreCase))
                .ThenBy(item => item)
                // 3.  maxResult
                .Take(maxResult)
                .ToList();
        }
    }
}
