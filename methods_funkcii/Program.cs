using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace methods_funkcii
{
    internal class Program
    {
        static int AddNumber()
        {
            Console.WriteLine("введите первое число");
            int num1 = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("введите второе число");
            int num2 = Convert.ToInt32(Console.ReadLine());
            int sum = num1 + num2;
            return sum;
        }
        static void CheckEven()
        {
            Console.WriteLine("введите число");
            int number = Convert.ToInt32(Console.ReadLine());
            if(number % 2 == 0 )
                Console.WriteLine("число четное");
            else
               Console.WriteLine("число нечетное");
        }
        static void CalculateDiscount()
        {
            Console.WriteLine("введите цену товара:");
            double price =  Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("введите процент скидки:");
            double discount = Convert.ToDouble(Console.ReadLine());

            double discountAmount = price=(discount / 100);
            double finalPrice = price - discountAmount;
            Console.WriteLine($"Начальная цена: {price}");
            Console.WriteLine($"Начальная цена: {finalPrice}");
        }
        static void Main(string[] args)
        {
            Console.WriteLine("сумма чисел");
            Console.WriteLine(AddNumber());
            Console.WriteLine(AddNumber());
            Console.WriteLine(AddNumber());

            Console.WriteLine("проверка четности:");
            CheckEven();
            CheckEven();
            CheckEven();

            Console.WriteLine("расчет скидки");
           CalculateDiscount();
           CalculateDiscount();

        }
    }
}
