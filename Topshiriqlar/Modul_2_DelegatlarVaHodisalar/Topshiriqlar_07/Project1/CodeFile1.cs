using System;
using System.Runtime.Remoting.Messaging;
delegate int Unversial(int x);
class Program
{
   
    static int[] nums(int[] a, Unversial func)
    {
        int[] rsult = new int[a.Length];
        for (int i = 0; i < a.Length; i++)
        {
            rsult[i] = func(a[i]);
            
        }
        return rsult;
    }
   
    static void Main()
    {
        //  Unversial Squad = x => x * x;
        Unversial Squad;
        Unversial Cube;
        int[] sonlar = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        int[] sonKv = nums(sonlar, Squad = x => x * x);
        int[] sonCube = nums(sonlar, Cube = x => x*x*x);

        Console.WriteLine("sonlar  |  kv  |  kub");
        Console.WriteLine("_____________________");
        for (int i = 0;i < sonlar.Length; i++)
        {
            Console.WriteLine("   {0}  | {1} |  {2}  ",
                sonlar[i],
                sonKv[i],
                sonCube[i]);
     
        }
    }
}