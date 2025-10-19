using System;
using System.Security.Cryptography;
using System.Threading;
class Program
{
    static double sum;
    static void Tekshiruv()
    {
        double a = 3, e = Math.Pow(Math.E, 2);
        Console.WriteLine("Aniq natija teng:  " + (a * e - 1));
    }
    static double Factorial(int n)
    {
        double res = 1;
        for (int i = 2; i <= n; i++)
        {
            res *= i;
        }
        return res;
    }

    static void run()
    {
        double n =1, term;
        do
        {
            double power = Math.Pow(2, n);
            double numerator = power * (n + 1);
            double denominator = Factorial((int)n);
            term = numerator / denominator;

            sum += term;
            Console.WriteLine("n = {0},  yig'indi = {1} ", n, sum);
            n++;
        } while (term > 1e-10 && n < 100);

    }
    static void Main()
    {
        Thread tr = new Thread(run);
        tr.Start(); tr.Join();

        Tekshiruv();
    }
}