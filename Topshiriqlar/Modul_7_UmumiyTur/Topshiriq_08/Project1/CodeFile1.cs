using System;
class Program
{
    static void showTur<T>(T v)
    {
        Type tur = typeof(T);
        if (tur == typeof(int))
            Console.WriteLine("Siz kiritgan qiymat {0} turida", tur);
        else if (tur == typeof(char))
            Console.WriteLine("Siz kiritgan qiymat {0} turida", tur);
        else
            Console.WriteLine("Siz boshqa tur kiritdiz");
    }
    static void Main()
    {
        int a = 123;
        string t = "qanday tur";
        double c = 3.14;
        char symb = 'A';
        showTur(a);showTur(t);showTur(c);showTur(symb);

    }
}