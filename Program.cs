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

            Console.WriteLine("1 - Сложение");
            Console.WriteLine("2 - Вычитание");
            Console.WriteLine("3 - Умножение");
            Console.WriteLine("4 - Деление");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    Console.WriteLine("Результат = " + (a + b));
                    break;

                case "2":
                    Console.WriteLine("Результат = " + (a - b));
                    break;

                case "3":
                    Console.WriteLine("Результат = " + (a * b));
                    break;

                case "4":
                    if (b != 0)
                        Console.WriteLine("Результат = " + (a / b));
                    else
                        Console.WriteLine("Ошибка: деление на ноль!");
                    break;

                default:
                    Console.WriteLine("Неверный выбор");
                    break;
            }

            Console.ReadKey();
        }
    }
}