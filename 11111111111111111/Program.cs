using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace _11111111111111111
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int t = 0;
            for (int i = 0; i < 2; i++) 
            {
                int b = 0; 
                t++;
                for (int j = 0; j < 1; j++) 
                {
                    b += 100;
                }
                Console.WriteLine(b);
            }
            Console.WriteLine(t);
        }
    }
}
