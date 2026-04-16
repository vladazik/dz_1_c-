using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System;

namespace dz_1_c_
{
    class Class2
    {
        public static void Run()
        {
            Console.Write("Введите процент P: ");
            double P = double.Parse(Console.ReadLine()!);

            double S = 10000;
            int K = 0;

            while (S <= 11000)
            {
                S += S * P / 100;
                K++;
            }

            Console.WriteLine("Месяцев: " + K);
            Console.WriteLine("Итоговая сумма: " + S);
        }
    }
}