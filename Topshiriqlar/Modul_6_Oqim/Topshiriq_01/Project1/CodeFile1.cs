using System;
using System.Threading;
class Program
{
    static int faktorial(int n)
    {
        int result = 1;
        for (int i = 1; i <= n; i++)
        {
            result *= i;
        }
        return result;
    }
    static int IkkiliFaktorial(int n)
    {
        int result = 1;
        for (int i = n; i >= 1; i -= 2)
        {
            result *= i;
        }
        return result;
    }
    static int fibonaci(int n)
    {
        if (n == 1 || n == 2)
            return 1;

        int a = 1, b = 1, next;
        for (int i = 3; i <= n; i++)
        {
            next = a + b;
            a = b;
            b = next;
        }
        return b;
    }

    static void Main()
    {
        int n = 10; 
        int factRes =1, doubFactRes=1, fibRes=1;

        Thread fOqim = new Thread(() => factRes = faktorial(n));
        Thread DFOqim = new Thread(() => doubFactRes = IkkiliFaktorial(n));
        Thread fibOqim = new Thread(()=> fibRes = fibonaci(n));

        fOqim.Start(); DFOqim.Start(); fibOqim.Start();

        fOqim.Join(); DFOqim.Join(); fibOqim.Join();
        Console.WriteLine(n + " ning Faktorili  " + factRes);
        Console.WriteLine(n + " ning ikkilik faktoriali  " + doubFactRes);
        Console.WriteLine(n + " ning fibonachi soni  " + fibRes);
    }
}