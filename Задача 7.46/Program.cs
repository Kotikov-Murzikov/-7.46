
using System;
class Program
{
    static void Main()
    {
        Console.Write("Введите n: ");
         int n = int.Parse(Console.ReadLine());
         


        int[] h = new int[n];


        for (int i = 0; i < n; i++)
            h[i] = int.Parse(Console.ReadLine());

        
            int s = h[0] + h[n - 1];







        Console.WriteLine($"{s}");
    }
}