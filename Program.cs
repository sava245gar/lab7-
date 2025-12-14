using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите число строк и столбцов");
            int n = Convert.ToInt32(Console.ReadLine());
            int[,] arr = new int[n, n];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    Console.WriteLine($"Введите {i + 1}{j + 1}элемент");
                    arr[i, j] = Convert.ToInt32(Console.ReadLine());
                }
            }
            int min = arr[0, 0];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (i == j)
                    {
                        if (min > arr[i, j])
                        {
                            min = arr[i, j];
                        }
                    }
                }
            }
            Console.WriteLine(min);
        }
    }
}
