using System;
class Program
{
    static void Swap<T>(ref T first, ref T second)
    {
        T temp = first;
        first = second;
        second = temp;
        Console.WriteLine($"Birinchi  = {first}, ikkinchi  = {second}");
    }
    static void Main()
    {
        int a = 20;
        int b = 30;
        Console.WriteLine(a);
        Console.WriteLine(b);


        string A = "Birinchi";
        string B = "Ikkinchi";
        Console.WriteLine(A);
        Console.WriteLine(B);

        Swap(ref a, ref b);
        Console.WriteLine(a);
        Console.WriteLine(b);



        Swap(ref A, ref B);
        Console.WriteLine(A);
        Console.WriteLine(B);
    }
}