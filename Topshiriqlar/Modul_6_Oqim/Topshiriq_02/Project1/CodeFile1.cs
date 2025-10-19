using System;
using System.Security;
using System.Threading;
class Program
{
    static int Val = 0; static object lockObj = new object();
    static void run(int n)
    {
        if (n % 2 != 0)
            Console.WriteLine(n + " soni toq son");

        else
            Console.WriteLine(n + " Toq son emas");

        Thread.Sleep(2000);
    }
    static void run2(int n)
    {
        if (n % 3 == 0)
        {
            Console.WriteLine("{0} soni 3 ga bo'linganda {1} bo'ladi", n, n / 3);
        }
        else
            Console.WriteLine(n + " 3 ga qoldiqsiz bo'linmaydi");

        Thread.Sleep(3000);
    }
    static void Main()
    {
        Random rnd = new Random();
     
        Thread toqOqim = new Thread(() =>
        {
            while (true)
            {
                int localVal;
                lock (lockObj)
                {
                    localVal = Val;
                }
                run(localVal);
                Thread.Sleep(2000);
            }
        });
    
        Thread uchBulOqim = new Thread(() =>
        {
            while (true)
            {
                int loclaVal;
                lock (lockObj)
                {
                    loclaVal = Val;
                }
                run2(loclaVal);
                Thread.Sleep(2500);
            }
        });
    //    AsOqim.Start();

        toqOqim.Start();
        uchBulOqim.Start();
        while (true)
        {
            lock (lockObj)
            {
                Val = rnd.Next(1, 100);
            }
            Console.WriteLine("Qiymat = " + Val);
            Thread.Sleep(1000);

        }

    }
}