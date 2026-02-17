using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pr1
{
    internal class Program //пароль
    {
        static bool Length (string password)
        {
            return password.Length >= 8;
        }

        static bool Number(string password)
        {
            foreach (char proverka in password)
            {
                if(char.IsDigit(proverka))
                    return true;
            }
            return false;
        }

        static bool Upp(string password)
        {
            foreach (char proverka in password)
            {
                if (char.IsUpper(proverka))
                    return true;
            }
            return false;
        }

        static bool Proverka (string password)
        {
            return Length(password) && Number(password) && Upp(password);         
        }

        static void  Report (string password)
        {
            bool length = Length(password);
            bool number = Number(password);
            bool upp = Upp(password);
            bool pr = Proverka(password);

            Console.WriteLine("Отчет:");
            Console.WriteLine($"Длина: {(length ? "да" : "нет")}");
            Console.WriteLine($"Есть ли цифра: {(number ? "да" : "нет")}");
            Console.WriteLine($"Есть ли заглавная: {(upp ? "да" : "нет")}");
            Console.WriteLine($"Пароль надежный: {(pr ? "да": "нет")}");
        }

        static void Main(string[] args)
        {
            Console.WriteLine("Введите пароль");
            string password = Console.ReadLine();

            Report(password);
        }
    }
}
