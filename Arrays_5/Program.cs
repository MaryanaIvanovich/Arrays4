using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrays_5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Обязательная задача*. Запросить у пользователя целочисленное значение N. 
             * Сформировать двумерный массив размера NxN следующего вида:

                1 0 1 0 1

                0 1 0 1 0

                1 0 1 0 1

                0 1 0 1 0

                1 0 1 0 1*/
            Console.Write("Введите размерность: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int[,] array = new int[n, n];
            Console.WriteLine();//просто для красоты
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    array[i, j] = ((i + j) % 2 == 0) ? 1 : 0;
                    Console.Write("{0} ", array[i, j]);
                }
                Console.WriteLine();
            }
            Console.WriteLine();//просто для красоты, чтобы всё было ровно
            Console.WriteLine("Завершите программу, нажав любую клавишу клавиатуры.");
            Console.ReadKey();

        }
    }
}
