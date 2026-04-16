using System;

namespace dz_1_c_
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Выберите задание, исходя из домашей работы за 26.03 (1-4): ");
            int dz = int.Parse(Console.ReadLine()!);

            switch (dz)
            {
                case 1:
                    Class1.Run();
                    break;
                case 2:
                    Class2.Run();
                    break;
                case 3:
                    Class3.Run();
                    break;
                case 4:
                    Class4.Run();
                    break;
                default:
                    Console.WriteLine("Неверный выбор");
                    break;
            }
        }
    }
}

