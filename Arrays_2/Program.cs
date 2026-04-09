using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrays_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Сформировать одномерный массив из 15 элементов, 
             * которые выбираются случайным образом из диапазона [0; 50]. 
             * Определить сумму максимального и минимального элементов массива.*/

            Console.WriteLine("Программа определяет сумму максимального и минимального элемента массива, \nкоторые выбираются случайным образом из диапазона от 0 до 50.");
            int[] array = new int[15];
            Random random = new Random();
            int s = 0;
            for (int i = 0; i < 15; i++)
            {
                array[i] = random.Next(0, 51);
                Console.WriteLine(array[i]);
            }
            int max = array[0];
            int min = array[0];
            foreach (int a in array)
            {
                if (a > max) max = a;
                if (a < min) min = a;
            }
            s = max + min;
            Console.WriteLine("Минимальное значение = {0}. \nМаксимальное значение = {1}. \nСумма минимального и максимального значения = {2}.", min, max, s);
            Console.WriteLine("Завершите программу, нажав любую клавишу клавиатуры.");
            Console.ReadKey();
        }
    }
}
