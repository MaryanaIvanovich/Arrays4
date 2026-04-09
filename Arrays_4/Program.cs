using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrays_4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Сформировать одномерный массив из 20 случайных чисел в диапазоне [-50;50]. 
             * Определить количество нечетных положительных элементов, стоящих на четных местах.*/
            Console.WriteLine("Программа определяет количество нечетных положительных элементов, стоящих на четных местах:");
            const int n = 20;
            int[] array = new int[n];
            Random random = new Random();
            for (int i = 0; i < n; i++)
            {
                array[i] = random.Next(-50, 51);
                Console.Write("{0} ", array[i]);
            }
            Console.WriteLine();
            int count = 0;
            for (int i = 0; i < n; i++)
            {
                if (i % 2 != 0) //если имелось ввиду на чётных местах индекса то == 0
                {
                    if (array[i] > 0 && array[i] % 2 != 0)
                    {
                        Console.WriteLine("Элемент {0,2} на месте {1} ", array[i], i+=1);//если имелось ввиду на чётных местах индекса то просто i без +=1
                        count++;
                    }
                }
            }
            Console.WriteLine($"Количество нечетных положительных элементов, стоящих на четных местах = {count}.");
            Console.WriteLine("Завершите программу, нажав любую клавишу клавиатуры.");
            Console.ReadKey();
        }
    }
}
