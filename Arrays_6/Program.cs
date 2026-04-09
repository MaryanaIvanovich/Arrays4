using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Arrays_6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Запросить у пользователя целочисленное значение N. 
             * Сформировать двумерный массив размера NxN. Заполнить массив числами, 
             * вводимыми с клавиатуры. Проверить, является ли введенная с клавиатуры матрица 
             * магическим квадратом. Магическим квадратом называется матрица, сумма элементов 
             * которой в каждой строке, в каждом столбце и по каждой диагонали одинакова.*/
            Console.Write("Введите размерность: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int[,] array = new int[n, n];
            bool f = true;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    array[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }
            Console.WriteLine();
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.Write("|{0,2}| ", array[i, j]);
                }
                Console.WriteLine();
                Console.WriteLine();
            }
            //сумма строки для проверки
            int review = 0;
            for (int j = 0; j < n; j++)
            {
                review += array[0, j];
            }
            //проверка строки
            for (int i = 1; i < n; i++)
            {
                int row = 0;
                for (int j = 0; j < n; j++)
                {
                    row += array[i, j];
                }
                if (row != review) { f = false; break; }
            }
            //проверка столбца
            for (int j = 1; j < n; j++)
            {
                int column = 0;
                for (int i = 0; i < n; i++)
                {
                    column += array[i, j];
                }
                if (column != review) { f = false; break; }
            }
            //проверка по каждой диагонали
            int diagonal1 = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == j) diagonal1 += array[i, j];
                }
            }
            int diagonal2 = 0;
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i + j == n - 1) diagonal2 += array[i, j];
                }
            }
            if( diagonal1 != review || diagonal2 != review) 
            { 
                f = false; 
            }
            if (f) { Console.WriteLine("Является магическим квадратом."); }
            else { Console.WriteLine("Не является магическим квадратом."); }

            Console.WriteLine("Завершите программу, нажав любую клавишу клавиатуры.");
            Console.ReadKey();
        }
    }
}
