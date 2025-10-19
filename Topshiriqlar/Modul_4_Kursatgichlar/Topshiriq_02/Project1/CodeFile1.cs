/*
 * double turidagi o'zgaruvchi e'lon qiling.
Unga ajratilgan 8 baytlik xotiraga quyidagilarni yozing:
Birinchi baytga — 1
Keyingi 2 baytga — 'A' belgisi
Keyingi 4 baytga — 2
Oxirgi (sakkizinchi) baytga — 3
 */

using System;
class Program
{
    unsafe static void Main()
    {
        double a = 0;
        byte* b =(byte*) &a;

        b[0] = 1; b[1] = (byte)'A'; b[2] = (byte)'A'; b[3] = 2;
        b[4] = 2; b[5] = 2; b[6] = 2; b[7] = 3;

        int size = sizeof(double)/sizeof(byte);

        for(int i = 0; i < size; i++)
        {
            Console.Write(b[i] + "  ");
        } 

        Console.WriteLine();
        Console.WriteLine(a);
    }
}