using System;
using System.Diagnostics;
using System.Threading;
class Program
{
    static int DarajaKutarish(int n, int m)
    {
        int res = 1;
        if (m == 0)
            return 1;
        
        else
        {
            for (int i = 1; i <= m; i++)
            {
                res *= n;
            }
            return res;
        }
        
    }
    static void Main()
    {
        Console.WriteLine(DarajaKutarish(5, 2));
        int satr = 9,  ustun = 9;
        int[,] matritsa = new int[satr, ustun];
        Thread[] oqimlar = new Thread[satr];
        for (int i = 0; i < satr; i++)
        {
            int s = i;
            oqimlar[s] = new Thread(() =>
            {
                int basaSon = s + 2;
                for (int j = 0; j < ustun; j++)
                {
                    matritsa[s, j] = DarajaKutarish(basaSon, j);
                    Console.WriteLine("matritsa massiviga {0} - satr, {1} ustunga {2} sonining {3} darajasi bilan to'ldirildi\n" +
                        "natija {4} soni", s, j, basaSon, j, DarajaKutarish(basaSon, j));
                   Thread.Sleep(2000);
                }
            });
        }
        for (int i = 0; i < oqimlar.Length; i++)
        {
            oqimlar[i].Start();
        }
        for (int i = 0; i < oqimlar.Length; i++)
        {
            oqimlar[i].Join();
        }
        Console.WriteLine("\n\nYakuniy matritsa ko'rinishi");
        for(int i = 0;i<satr; i++)
        {
            for(int j = 0;j < ustun; j++)
            {
                Console.Write("{0,10}  ", matritsa[i,j]);
            }
            Console.WriteLine();
        }
    }
}