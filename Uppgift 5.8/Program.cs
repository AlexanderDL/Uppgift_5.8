using System;
using System.Threading;

namespace Uppgift_5._8
{
    class Program
    {
        static void Main(string[] args)
        {
            int[] tal = { 1234, 5678, 9876, 4321, 2468 };

            foreach (int nummer in tal)
            {
                string text = nummer.ToString();

                foreach (char siffra in text)
                {
                    Console.Write(siffra);
                    Thread.Sleep(200);
                }

                Console.WriteLine();

                Thread.Sleep(1000);
            }
        }
    }
}