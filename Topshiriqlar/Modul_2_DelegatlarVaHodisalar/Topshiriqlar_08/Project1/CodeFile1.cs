using System;
delegate int Num(int n);
class Program
{
    static Num Nums(Num a, Num b)
    {
        return result => a(b(result));
    }
    static Num kvYig (Num a, Num b)
    {
        return n => a(n) + b(n);
    }
    static Num funcx = x => x + 1;
    static Num funcy = y => y * 3;
    static Num kvx = x => x * x;
    static Num kvy = y => y * y;// shunchaki tushunish uchun



    static void Main()
    {
        Num Birl = Nums(funcx, funcy);
        Console.WriteLine(Birl(4));//(4 * 3) + 1 = 12 + 1 = 13
        Console.WriteLine(Birl(2));//(2 * 3) + 1 = 6 + 1 = 7

        Num tushunish = kvYig(kvx, kvy);
        Console.WriteLine(tushunish(5));// 50 chiqishi kerak hammasi to'g'ri bo'lsa
    }
}
