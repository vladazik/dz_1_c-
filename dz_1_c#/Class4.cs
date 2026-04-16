using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace dz_1_c_
{
    class Class4
    {
        public static void Run()
        {
            Console.Write("Введите число: ");
            int N = int.Parse(Console.ReadLine()!);

            int reverse = 0;

            while (N > 0)
            {
                int digit = N % 10;
                reverse = reverse * 10 + digit;
                N /= 10;
            }

            Console.WriteLine("Перевернутое число: " + reverse);
        }
    }
}