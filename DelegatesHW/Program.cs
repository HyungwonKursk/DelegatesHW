using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace FileSearchAndMaxDemo
{
    // ---------------- 1. Обобщённая функция расширения ----------------
    public static class Extensions
    {
        public static T GetMax<T>(this IEnumerable<T> collection, Func<T, float> convertToNumber) where T : class
        {
            if (collection == null || !collection.Any())
                throw new ArgumentException("Коллекция пуста");

            T maxElement = null;
            float maxValue = float.MinValue;

            foreach (var item in collection)
            {
                float value = convertToNumber(item);
                if (maxElement == null || value > maxValue)
                {
                    maxElement = item;
                    maxValue = value;
                }
            }

            return maxElement;
        }
    }

    // ---------------- 3. Аргументы события ----------------
    public class FileArgs : EventArgs
    {
        public string FileName { get; }
        public bool Cancel { get; set; }   // 4. Возможность отмены

        public FileArgs(string fileName)
        {
            FileName = fileName;
            Cancel = false;
        }
    }

    // ---------------- 2. Класс для обхода каталогов ----------------
    public class FileSearcher
    {
        public event EventHandler<FileArgs> FileFound;

        public void Search(string directory)
        {
            foreach (var file in Directory.GetFiles(directory))
            {
                var args = new FileArgs(file);
                OnFileFound(args);
                if (args.Cancel)
                {
                    Console.WriteLine("Поиск прерван обработчиком события.");
                    return;
                }
            }

            foreach (var subDir in Directory.GetDirectories(directory))
            {
                Search(subDir);
            }
        }

        protected virtual void OnFileFound(FileArgs e)
        {
            FileFound?.Invoke(this, e);
        }
    }

    // ---------------- 5. Демонстрация ----------------
    class Program
    {
        static void Main(string[] args)
        {
            var searcher = new FileSearcher();

            // Подписываемся на событие
            searcher.FileFound += (sender, e) =>
            {
                Console.WriteLine($"Найден файл: {e.FileName}");

                // Если нашли .txt, остановим поиск
                if (e.FileName.EndsWith(".txt", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Нашли .txt файл — останавливаем поиск.");
                    e.Cancel = true;
                }
            };

            Console.WriteLine("=== Поиск файлов ===");
            searcher.Search(Directory.GetCurrentDirectory());

            Console.WriteLine("\n=== Поиск максимального элемента ===");

            // Пример использования GetMax
            var people = new List<Person>
            {
                new Person("Аня", 25),
                new Person("Борис", 40),
                new Person("Катя", 32)
            };

            var oldest = people.GetMax(p => p.Age);
            Console.WriteLine($"Самый взрослый: {oldest.Name}, {oldest.Age} лет");
        }
    }

    // Вспомогательный класс для примера с GetMax
    public class Person
    {
        public string Name { get; }
        public int Age { get; }

        public Person(string name, int age)
        {
            Name = name;
            Age = age;
        }
    }
}