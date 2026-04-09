using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrays_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Обязательная задача*. Сформировать одномерный массив из 7 элементов. 
             * Заполнить массив числами, вводимыми с клавиатуры, определить среднее арифметическое элементов.*/
            Console.WriteLine("Введите 7 целых чисел по одному. \nПрограмма вычислит их среднее арифметическое:");
            int[] array = new int[7];
            int s = 0;
            for (int i = 0; i < 7; i++)
            {
                array[i] = Convert.ToInt32(Console.ReadLine());
                s += array[i]; 
            }
            Console.WriteLine("Среднее арифметическое = {0:f2}",(double)s / 7);
            Console.WriteLine("Завершите программу, нажав любую клавишу клавиатуры.");
            Console.ReadKey();
        }
    }
}
