using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace dz_1_c_
{
    class Class1
    {
        public static void Run()
        {
            Console.Write("Введите число A: ");
            int A = int.Parse(Console.ReadLine()!);

            Console.Write("Введите число B: ");
            int B = int.Parse(Console.ReadLine()!);

            Console.Write("Введите число C: ");
            int C = int.Parse(Console.ReadLine()!);

            if (C > A || C > B)
            {
                Console.WriteLine("Нельзя разместить ни одного квадрата");
            }
            else
            {
                int count = (A / C) * (B / C);
                int freeArea = A * B - count * C * C;

                Console.WriteLine("Количество квадратов: " + count);
                Console.WriteLine("Свободная площадь: " + freeArea);
            }
        }
    }
}