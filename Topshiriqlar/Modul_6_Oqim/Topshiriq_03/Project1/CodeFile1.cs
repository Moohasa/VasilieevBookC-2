using System;
using System.Threading;
class Program
{
    static char[] symbs = new char[24];
    static object obj = new object();
    static void Main()
    {
        Thread Latin = new Thread(() =>
        {
            for (int i = 0; i < symbs.Length; i += 2)
            {
                lock (obj)
                {
                    symbs[i] = (char)('A' + i/2);
                }
                Thread.Sleep(1000);
                Console.Write("|"+symbs[i]);
            }
           // Console.WriteLine("|");
        });
        Thread Krill = new Thread(() =>
        {
            for (int i = 1; i < symbs.Length; i += 2)
            {
                lock (obj)
                {
                    symbs[i] = (char)('а' + (i - 1)/2);
                }
                Thread.Sleep(1000);
                Console.Write("|" + symbs[i]);
          
            }
           
        });

        Latin.Start();
        Krill.Start();

        Latin.Join();
        Krill.Join();

        Console.WriteLine("\nMassiv to'ldirildi:");
        for (int i = 0; i < symbs.Length; i++)
        {
            Console.Write("|" + symbs[i]);
        }
        Console.WriteLine("|");

    }

}