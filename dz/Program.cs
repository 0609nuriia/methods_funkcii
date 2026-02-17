using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dz
{
    internal class Program
    {
        // подсчет уникальных слов
        static Dictionary<string, int> CountUniqueWords(string text)
        {
            string[] words = text.Split(' ');
            Dictionary<string, int> wordCount = new Dictionary<string, int>();

            foreach (string word in words)
            {
                string cleanWord = word.ToLower();
                cleanWord = cleanWord.Trim('.', ',', '!', '?', ';', ':');

                if (wordCount.ContainsKey(cleanWord))
                {
                    wordCount[cleanWord]++; 
                }
                else
                {
                    wordCount[cleanWord] = 1; 
                }
            }
            return wordCount; 
        }

        // определение тона текста
        static string Tone(string text, Dictionary<string, int> positiveWords, Dictionary<string, int> negativeWords)
        {
            // Разбиваем текст на слова
            string[] words = text.Split(' ');

            int positiveCount = 0;
            int negativeCount = 0;

            foreach (string word in words)
            {
                string cleanWord = word.ToLower();
                cleanWord = cleanWord.Trim('.', ',', '!', '?', ';', ':');

                if (positiveWords.ContainsKey(cleanWord))
                {
                    positiveCount++;
                }

                if (negativeWords.ContainsKey(cleanWord))
                {
                    negativeCount++;
                }
            }

            // тон текста
            if (positiveCount > negativeCount)
            {
                return $"позитивный (позитивных: {positiveCount}, негативных: {negativeCount})";
            }
            else if (negativeCount > positiveCount)
            {
                return $"негативный (позитивных: {positiveCount}, негативных: {negativeCount})";
            }
            else if (positiveCount == 0 && negativeCount == 0)
            {
                return $"нейтральный (нет ключевых слов)";
            }
            else
            {
                return $"нейтральный (позитивных: {positiveCount}, негативных: {negativeCount})";
            }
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
            positiveWords.Add("круто", 1);
            positiveWords.Add("супер", 1);
            positiveWords.Add("класс", 1);
            positiveWords.Add("замечательный", 1);

            Dictionary<string, int> negativeWords = new Dictionary<string, int>();
            negativeWords.Add("плохой", 1);
            negativeWords.Add("ужасный", 1);
            negativeWords.Add("грустный", 1);
            negativeWords.Add("злость", 1);
            negativeWords.Add("ненависть", 1);
            negativeWords.Add("печаль", 1);
            negativeWords.Add("проблема", 1);
            negativeWords.Add("боль", 1);
            negativeWords.Add("отвратительный", 1);
            negativeWords.Add("кошмар", 1);

            List<string> savedTexts = new List<string>();

            bool isWorking = true;

            while (isWorking)
            {
  
                Console.WriteLine("АНАЛИЗ");
                Console.WriteLine("1 - анализ текста");
                Console.WriteLine("2 - история текстов");
                Console.WriteLine("3 - выход");
                Console.Write("выберите действие: ");

                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    Console.Write("\nвведите текст: ");
                    string text = Console.ReadLine();

                    if (text == "")
                    {
                        Console.WriteLine("текст пустой!");
                    }
                    else
                    {
                        savedTexts.Add(text);

                        Console.WriteLine("РЕЗУЛЬТАТ");

                        Dictionary<string, int> uniqueWords = CountUniqueWords(text);

                        Console.WriteLine($"всего слов в тексте: {text.Split(' ').Length}");
                        Console.WriteLine($"уникальных слов: {uniqueWords.Count}");

    
                        Console.WriteLine("уникальные слова и их количество:");
                        foreach (var word in uniqueWords)
                        {
                            Console.WriteLine($"  {word.Key}: {word.Value}");
                        }

                        string mostFrequent = "";
                        int maxCount = 0;

                        foreach (var word in uniqueWords)
                        {
                            if (word.Value > maxCount)
                            {
                                maxCount = word.Value;
                                mostFrequent = word.Key;
                            }
                        }

                        if (mostFrequent != "")
                        {
                            Console.WriteLine($"самое частое слово: {mostFrequent} встречается {maxCount} раз");
                        }

                        // 2. Вызываем метод для определения тона текста
                        string tone = Tone(text, positiveWords, negativeWords);
                        Console.WriteLine($"тон текста: {tone}");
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
                        Console.WriteLine("ИСТОРИЯ ТЕКСТОВ");

                        for (int i = 0; i < savedTexts.Count; i++)
                        {
                            string shortText = savedTexts[i];

                            if (shortText.Length > 40)
                            {
                                shortText = shortText.Substring(0, 40) + "...";
                            }

                            Console.WriteLine($"{i + 1}. {shortText}");
                        }

                        Console.WriteLine($"проанализировано текстов: {savedTexts.Count}");
                    }
                }
                else if (choice == "3")
                {
                    isWorking = false;
                    Console.WriteLine("до свидания!");
                }
                else
                {
                    Console.WriteLine("неверный выбор! введите 1, 2 или 3");
                }




            }
        }
    }
}