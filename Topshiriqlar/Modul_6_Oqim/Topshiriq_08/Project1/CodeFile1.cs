using System;
using System.Threading;
class Program
{
 
    static void Main()
    {

        int satr = 5, ustun=6;
        char[,] matritsa = new char[satr, ustun];
        Thread[] oqimlar = new Thread[ustun];

        for (int j =0; j < ustun; j++)
        {
            int ust = j;
            oqimlar[ust] = new Thread(() =>
            {
                Thread.Sleep(ust * 15);
                Random rnd = new Random();
                for(int i = 0; i < satr; i++)
                {
                    char c = (char)('A' + rnd.Next(0, 26));
                    matritsa[i, ust] = c;
                    Console.WriteLine("{0} ustun {1} satr \'{2}\' bilan to'ldirildi",
                        ust, i, c);
                    Thread.Sleep(100);
                }
            });
        }

        for(int i = 0; i<oqimlar.Length; i++)
        {
            oqimlar[i].Start();
        }
        for (int i = 0; i < oqimlar.Length; i++)
        {
            oqimlar[i].Join();
        }
        Console.WriteLine("\nmatritsa massivi quyidagicha to'ldirildi");
        for(int i = 0; i < satr; i++)
        {
            for(int j = 0; j < ustun; j++)
            {
                Console.Write("\'{0,3}\'\t", matritsa[i,j]);
            }
            Console.WriteLine();
        }
    }
}