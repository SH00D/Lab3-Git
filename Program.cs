using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CalculatorApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Введите A: ");
            double a = Convert.ToDouble(Console.ReadLine());

            Console.Write("Введите B: ");
            double b = Convert.ToDouble(Console.ReadLine());

            if (b != 0)
            {
                Console.WriteLine("Частное = " + (a / b));
            }
            else
            {
                Console.WriteLine("Ошибка: деление на ноль!");
            }

            Console.ReadKey();
        }
    }
}