using System;
using Windows_dev_interview; // อย่าลืมใช้ namespace ของโปรเจกต์เรา

class Program
{
    static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("\n--- เมนูทดสอบข้อสอบ (กรุณาเลือกข้อ) ---");
            Console.WriteLine("1. ตรวจสอบวงเล็บ (Bracket Check)");
            Console.WriteLine("2. เรียงลำดับ String (Sort)");
            Console.WriteLine("3. ค้นหาคำอัตโนมัติ (Autocomplete)");
            Console.WriteLine("4. แปลงเลขโรมัน (Roman Numerals)");
            Console.WriteLine("5. เรียงลำดับตัวเลข (Sort Digits)");
            Console.WriteLine("6. ลำดับ Tribonacci (Tribonacci)");
            Console.WriteLine("0. ออกจากโปรแกรม");
            Console.Write("เลือก: ");

            string choice = Console.ReadLine() ?? "";
            if (choice == "0") break;

            switch (choice)
            {
                case "1": RunNo1(); break;
                case "2": RunNo2(); break;
                case "3": RunNo3(); break;
                case "4": RunNo4(); break;
                case "5": RunNo5(); break;
                case "6": RunNo6(); break;
                default: Console.WriteLine("เลือกเลขข้อใหม่นะครับ!"); break;
            }
        }
    }

    static void RunNo1()
    {
        Console.WriteLine(">> ข้อ 1: ตรวจสอบวงเล็บ () [] {}");
        Console.Write("ใส่ชุดวงเล็บ (เช่น ({})): ");
        string input = Console.ReadLine() ?? "";
        Console.WriteLine($"ผลลัพธ์: {No1.IsValidBracket(input)}");
    }

    static void RunNo2()
    {
        Console.WriteLine(">> ข้อ 2: เรียงลำดับ String");
        string[] data = { "TH19", "SG20", "TH2" };
        Console.WriteLine($"Input: {string.Join(", ", data)}");
        var result = No2.SortStrings(data);
        Console.WriteLine("Output: " + string.Join(", ", result));
    }

    static void RunNo3()
    {
        Console.WriteLine(">> ข้อ 3: ค้นหาคำอัตโนมัติ (Autocomplete)");
        string[] items = { "Mother", "Think", "Worthy", "Apple", "Android" };
        string search = "th";
        Console.WriteLine($"ค้นหาคำว่า '{search}' ใน {string.Join(", ", items)}");
        var result = No3.Autocomplete(search, items, 2);
        Console.WriteLine("Output: " + string.Join(", ", result));
    }

    static void RunNo4()
    {
        Console.WriteLine(">> ข้อ 4: แปลงเลขโรมัน");
        int num = 1989;
        string roman = "MCMLXXXIX";
        Console.WriteLine($"{num} => {No4.ToRoman(num)}");
        Console.WriteLine($"{roman} => {No4.FromRoman(roman)}");
    }

    static void RunNo5()
    {
        Console.WriteLine(">> ข้อ 5: เรียงลำดับตัวเลขจากมากไปน้อย");
        int num = 3008;
        Console.WriteLine($"Input: {num} => Output: {No5.SortDigitsDescending(num)}");
    }

    static void RunNo6()
    {
        Console.WriteLine(">> ข้อ 6: ลำดับ Tribonacci");
        int[] sig = { 1, 3, 5 };
        int n = 5;
        Console.WriteLine($"เริ่มที่ {string.Join(",", sig)} ต้องการ {n} ตัว");
        var result = No6.Tribonacci(sig, n);
        Console.WriteLine("Output: " + string.Join(", ", result));
    }
}