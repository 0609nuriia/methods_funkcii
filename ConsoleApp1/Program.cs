using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1 //дз
{
    internal class Program
    {
        // подсчет уникальных слов 
        static string CountUniqueWords(string text)
        {
            string[] words = text.Split(' ');
            Dictionary<string, int> wordCount = new Dictionary<string, int>();

            foreach (string word in words)
            {
                string cleanWord = word.ToLower();
                cleanWord = cleanWord.Trim('.', ',', '!', '?');

                if (wordCount.ContainsKey(cleanWord))
                    wordCount[cleanWord]++;
                else
                    wordCount[cleanWord] = 1;
            }

            string result = "уникальные слова: ";
            foreach (var word in wordCount)
            {
                result = result + word.Key + + word.Value;
            }

            return result;
        }


        // определение тона текста
        static string Tone(string text, Dictionary<string, int> positiveWords, Dictionary<string, int> negativeWords)
        {
            string[] words = text.Split(' ');

            int positiveCount = 0;
            int negativeCount = 0;

            foreach (string word in words)
            {
                string cleanWord = word.ToLower();
                cleanWord = cleanWord.Trim('.', ',', '!', '?');

                if (positiveWords.ContainsKey(cleanWord))
                    positiveCount++;

                if (negativeWords.ContainsKey(cleanWord))
                    negativeCount++;
            }

            if (positiveCount > negativeCount)
                return "позитивный";
            else if (negativeCount > positiveCount)
                return "негативный";
            else
                return "нейтральный";
        }

        static void Main(string[] args)
        {
            Dictionary<string, int> positiveWords = new Dictionary<string, int>();
            positiveWords.Add("хороший", 1);
            positiveWords.Add("отличный", 1);
            positiveWords.Add("прекрасный", 1);
            positiveWords.Add("радость", 1);
            positiveWords.Add("счастье", 1);
            positiveWords.Add("любовь", 1);

            Dictionary<string, int> negativeWords = new Dictionary<string, int>();
            negativeWords.Add("плохой", 1);
            negativeWords.Add("ужасный", 1);
            negativeWords.Add("грустный", 1);
            negativeWords.Add("злость", 1);
            negativeWords.Add("ненависть", 1);
            negativeWords.Add("печаль", 1);

            List<string> savedTexts = new List<string>();

            bool isWorking = true;

            while (isWorking)
            {
                Console.WriteLine("1 - анализ текста");
                Console.WriteLine("2 - история");
                Console.WriteLine("3 - выход");
                Console.Write("выберите: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("введите текст: ");
                    string text = Console.ReadLine();

                    if (text == "")
                    {
                        Console.WriteLine("текст пустой");
                    }
                    else
                    {
                        savedTexts.Add(text);

                        string uniqueResult = CountUniqueWords(text);
                        Console.WriteLine(uniqueResult);

                        string tone = Tone(text, positiveWords, negativeWords);
                        Console.WriteLine("тон: " + tone);
                    }
                }
                else if (choice == "2")
                {
                    if (savedTexts.Count == 0)
                    {
                        Console.WriteLine("история пуста");
                    }
                    else
                    {
                        for (int i = 0; i < savedTexts.Count; i++)
                        {
                            string shortText = savedTexts[i];
                            if (shortText.Length > 30)
                                shortText = shortText.Substring(0, 30) + "...";

                            Console.WriteLine((i + 1) + ". " + shortText);
                        }
                    }
                }
                else if (choice == "3")
                {
                    isWorking = false;
                    Console.WriteLine("пока");
                }
                else
                {
                    Console.WriteLine("неверный выбор");
                }

                Console.WriteLine();
            }

        }
    }
}
    

