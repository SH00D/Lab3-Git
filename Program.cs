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
            Console.WriteLine("Меню калькулятора");
            Console.WriteLine("1. Ввести A");
            Console.WriteLine("2. Ввести B");
            Console.WriteLine("3. Выполнить +");
            Console.WriteLine("4. Выполнить -");
            Console.WriteLine("5. Выполнить *");
            Console.WriteLine("6. Выполнить /");

            Console.ReadKey();
        }
    }
}