using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Testing
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Подсчёт различных элементов в массиве");

            Console.Write("Введите количество элементов в массиве: ");
            int n = int.Parse(Console.ReadLine());
            int[] array = new int[n];

            Console.WriteLine("Введите элементы массива:");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"Элемент {i + 1}: ");
                array[i] = int.Parse(Console.ReadLine());
            }

            //List<int> uniqueElements = new List<int>();
            //for (int i = 0; i < n; i++)
            //{

            //    uniqueElements.Add(array[i]);
            //}
            //int count = uniqueElements.Count;

            //Console.WriteLine($"Результат: {count} (должно быть меньше или равно {n})");

            //после отладки
            HashSet<int> correctUnique = new HashSet<int>(array);
            int correctCount = correctUnique.Count;

            Console.WriteLine($"Количество различных элементов: {correctCount}");
            Console.ReadKey();
        }
    }
}
