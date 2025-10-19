/*
 * int turidagi o'zgaruvchi e'lon qiling.
Birinchi va oxirgi baytga 1 sonini yozing,
Ikki ichki baytga esa 'A' belgisini yozing.
 */

using System;
class Program
{
    unsafe static void Main()
    {
        int a = 0;
        byte* b;
        b = (byte*)&a;
        b[0] = 1; b[1]=(byte) 'A'; b[2] = (byte)'A'; b[3] = 1;
       Console.WriteLine(a);
        for(int i = 0; i < 4; i++)
        {
            Console.Write(b[i]+" ");
        }
        Console.WriteLine();
        Console.WriteLine(a);
       
    }
}