using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr2
{
    internal class Program //кофемашина
    {
        static int coffee = 10;
        static int milk = 5;
        static int sugar = 15;

        static void Show()
        {
            Console.WriteLine($"Запасы");
            Console.WriteLine($"Кофе {coffee} порций");
            Console.WriteLine($"Молоко {milk} порций");
            Console.WriteLine($"Сахар {sugar} порций");
        }

        static bool Need (int Coffee, int Milk, int Sugar)
        {
            return coffee >= Coffee && milk>= Milk && sugar >= Sugar;
        }
        static void MakeCoffee (int Coffee, int Milk, int Sugar)
        {
            if (Need(Coffee, Milk, Sugar))
            {
                coffee -= Coffee;
                milk -= Milk;
                sugar -= Sugar;
                Console.WriteLine("Напиток готов!");
            }
            else
            {
                Console.WriteLine("Не хватает ресурсов");
            }
        }

            static void Espresso()
            {
                MakeCoffee(1, 0, 0);
            }
            static void Latte()
            {
                MakeCoffee(1, 2, 0);
            }
            static void Cappuccino()
            {
                MakeCoffee(1, 1, 0);
            }

            static void AddSugar()
            {
                if (sugar >= 1)
                {
                    sugar--;
                    Console.WriteLine("Сахар добавлен");
                }
                else
                    Console.WriteLine("Сахар закончился");
            }
        static void Refill()
        {
            coffee = 10;
             milk = 5;
             sugar = 15;
            Console.WriteLine("Кофемашина заправлена");
        }

       
        static void Main(string[] args)
        {
            Console.WriteLine("Кофемашина");
            bool exit = false;

            while (!exit) 
            {
                Console.WriteLine("Меню:");
                Console.WriteLine("1. Эспрессо");
                Console.WriteLine("2. Латте");
                Console.WriteLine("3. Капучино");
                Console.WriteLine("4. Добавить сахар");
                Console.WriteLine("5. Показать остатки");
                Console.WriteLine("6. Заправить");
                Console.WriteLine("7. Выход");
                Console.Write("Выберите: ");

                string choice = Console.ReadLine();

                switch(choice)
                {
                    case "1": 
                        Espresso();
                        break;
                    case "2":
                        Latte();
                        break;
                    case "3": 
                        Cappuccino();
                        break;
                    case "4":
                        AddSugar();
                        break;
                    case "5": 
                        Show(); 
                        break;
                    case "6":
                        Refill();
                        break;
                    case "7": 
                        exit = true; 
                        break;
                    default:
                        Console.WriteLine("Неверный выбор"); 
                        break;
                }
            }
        }

    }
}
