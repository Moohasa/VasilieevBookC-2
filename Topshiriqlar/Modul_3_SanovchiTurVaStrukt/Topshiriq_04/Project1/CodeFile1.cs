using System;
using System.Linq;
struct MyStruct
{
    public int[] sonlar;
    public MyStruct(int uzunlik)
    {
        Random rand = new Random();
        sonlar = new int[uzunlik];
        
        for (int i = 0; i < uzunlik; i++)
        {
           sonlar[i] = rand.Next(1, 99); 
        }
    } 
    public int maxSon()
    {
        int max = sonlar[0];
        for (int i = 0; i < sonlar.Length; i++)
        {
            if (sonlar[i] > max)
                max = sonlar[i];
        }
        return max;
    }
    public int minSon()
    {
        int min = sonlar[0];
        for(int i = 0; i < sonlar.Length; i++)
        {
            if(sonlar[i] < min) min = sonlar[i];
        }
        return min;
    }
    public double UrtaQiymat()
    {
        double sum = 0;
        for (int i = 0;i < sonlar.Length;i++)
            sum += sonlar[i];
        return (double)sum/sonlar.Length;
    }


}
class Program
{
    static void Main()
    {
        MyStruct A = new MyStruct(10);
        Console.WriteLine("Massiv elementlari");
        for (int i = 0; i < A.sonlar.Length; i++)
        {
            Console.Write(A.sonlar[i] + "  ");

        }
        Console.WriteLine();

        Console.WriteLine("Katta son:" + A.maxSon()+"\n" 
            + "Kichik son: " + A.minSon() + "\n"+
            "O'rta qiymat:  "+A.UrtaQiymat());
    }
}