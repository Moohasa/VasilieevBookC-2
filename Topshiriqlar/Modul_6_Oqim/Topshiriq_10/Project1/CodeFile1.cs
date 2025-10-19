using System;
using System.Threading;
class Program
{
    static double hosila = 1;
    static void tekshiruv()
    {
        double tek = 2.0 / 3.0;
        Console.WriteLine("Tekshiruv soni  =  " + tek);
    }
    static void run()
    {
        int n = 2; double term;

        do
        {
            double numerator = Math.Pow(n, 3) - 1;
            double denominator = Math.Pow(n, 3) + 1;
            term = numerator / denominator;
            hosila *= term;
            Console.WriteLine("n = {0} : {1}, Hosila = {2}  ",
                n, term, hosila);
            n++;
            Thread.Sleep(1000);
        } while (term < 0.999999 || n < 100);
    }
    static void Main()
    {
        Thread oqim = new Thread(run);
        oqim.Start(); oqim.Join();
        tekshiruv();
    }
}