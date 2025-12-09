using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MN
{
    class Program
    {
        static void Main()
        {
            Console.Write("กรุณากรอกอายุของคุณ: ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int age) || age < 0 || age > 120)
            {
                Console.WriteLine("กรุณากรอกอายุที่ถูกต้อง (ตัวเลข 0 - 120)");
                return;
            }

            int currentYear = DateTime.Now.Year;
            int birthYear = currentYear - age;

            Console.WriteLine("ปีเกิดของคุณคือ: " + birthYear);

            string generation;

            if (birthYear <= 1980)
            {
                generation = "Generation X (Gen X)";
            }
            else if (birthYear >= 1981 && birthYear <= 1996)
            {
                generation = "Generation Y (Millennials)";
            }
            else if (birthYear >= 1997 && birthYear <= 2012)
            {
                generation = "Generation Z (Gen Z)";
            }
            else
            {
                generation = "Generation Alpha";
            }

            Console.WriteLine("คุณอยู่ในกลุ่ม: " + generation);
        }
    }
}








