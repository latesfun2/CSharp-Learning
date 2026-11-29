using System;
using System.Collections.Generic;
using System.Linq;

/*
Этот код проверяет отсортировон ли массив по возрастанию и выводи резльтат в виде bool и значения переменной out
true -1 если массив отсортирован правильно или он состоит из 0 или 1 элемента
переменная возвращает индекс элемента в массиве который нарушает сортировку, иначе возвращает -1
*/

namespace CSharp_Learning
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] a = { 1, 2, 3 };
            int[] b = { 1, 2, 2, 3 };
            int[] c = {};
            int[] d = {5};
            Console.WriteLine(IsSorted(a, out int badIndex) + " " + badIndex);
            Console.WriteLine(IsSorted(b, out badIndex) + " " + badIndex);
            Console.WriteLine(IsSorted(c, out badIndex) + " " + badIndex);
            Console.WriteLine(IsSorted(d, out badIndex) + " " + badIndex);
        }

        static bool IsSorted(int[] numbers, out int badIndex)
        {
            badIndex = -1;
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i - 1] >= numbers[i])
                {
                    badIndex = i;
                    return false;
                }
                 
            }

            return true;
        }
    }
}
