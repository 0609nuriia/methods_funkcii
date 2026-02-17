using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculator
{
    internal class Program
    {
        static int Sum()
        {
            Console.WriteLine("введите первое число");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("введите второе число");
            int num2 = Convert.ToInt32(Console.ReadLine());
            int sum = num1 + num2;
            return sum;
        }
        static int Minus()
        {
            Console.WriteLine("введите первое число");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("введите второе число");
            int num2 = Convert.ToInt32(Console.ReadLine());
            int min = num1 - num2;
            return min;
        }
        static double delen()
        {
            Console.WriteLine("введите первое число");
            double num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("введите второе число");
            double num2 = Convert.ToInt32(Console.ReadLine());
            double delen = num1 / num2;
            return delen;
        }
        static int umnog()
        {
            Console.WriteLine("введите первое число");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("введите второе число");
            int num2 = Convert.ToInt32(Console.ReadLine());
            int umn = num1 * num2;
            return umn;
        }
        static void Main(string[] args)
        {
            Console.WriteLine("1-сложение, 2-вычитание, 3-деление, 4-умножение");
            int a = Convert.ToInt32(Console.ReadLine());
            switch(a)
            { 
                case 1:
            Console.WriteLine("сумма чисел");
            Console.WriteLine(Sum());
                break;
            case 2:
            Console.WriteLine("разность чисел");
            Console.WriteLine(Minus());
                break; 
            case 3:
            Console.WriteLine("деление чисел");
            //double result = delen();
            Console.WriteLine(delen());
            break; 
            case 4:
            Console.WriteLine("умножение чисел");
            Console.WriteLine(umnog());    
                break;
            }

        }
    }
}
