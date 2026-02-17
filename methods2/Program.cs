using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace methods2
{
    internal class Program
    {
        static int CountWords(string text) //метод для подсчета слов
        {
            string[] words = text.Split(new char[] {' ', '.', '!', ':', ';', '?'}, StringSplitOptions.RemoveEmptyEntries); //разбиваем на слова и убираем лишние пробелы
            return words.Length; //возвращаем кол-во слов           
        }
        static int CountsSymbolsWithoutSpaces(string text)
        {
            int counter = 0;
            foreach (char symbol in text)
            {
                if (symbol != ' ') 
                counter++;
            }
            return counter;  
        }
        static string SearchVeryLongWord(string text)//ищем самое длинное слово
        {
            string[] words = text.Split(new char[] { ' ', '.', '!', ':', ';', '?' }, StringSplitOptions.RemoveEmptyEntries); //разбиваем на слова и убираем лишние пробелы
            string veryLong = "";
            foreach (string word in words)
            {
                if(word.Length > veryLong.Length)
                    veryLong = word;      
            }
            return veryLong;
        }

        static bool IsItQuestion(string text)
        {
            string cleartext = text.Trim();
            if (cleartext.Length == 0)
               return false;
            return cleartext[cleartext.Length - 1] == '?';
        }
        
        static void Main(string[] args)
        {
        }
    }
}
