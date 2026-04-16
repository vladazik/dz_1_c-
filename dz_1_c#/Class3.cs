using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace dz_1_c_
{
    class Class3
    {
        public static void Run()
        {
            Console.Write("Введите число A для вывода столько раз, сколько желаете видить в\nконсоле (А:2 - 22): ");
            int A = int.Parse(Console.ReadLine()!);

            Console.Write("Введите число В для вывода столько раз, сколько желаете видить в\nконсоле (В:2 - 22):");
            int B = int.Parse(Console.ReadLine()!);

            for (int i = A; i <= B; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write(i + " ");
                }
                Console.WriteLine();
            }
        }
    }
}
