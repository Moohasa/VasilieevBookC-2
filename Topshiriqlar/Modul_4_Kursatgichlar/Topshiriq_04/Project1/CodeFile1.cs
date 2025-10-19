/*
 * int turidagi o'zgaruvchi e'lon qiling.
Unga tasodifiy son (random) qiymat berilsin.
So'ng, ko'rsatkichlar yordamida quyidagi aylanma siljish bajaring:
Birinchi bayt → ikkinchi o'ringa
Ikkinchi bayt → uchinchi o'ringa
Uchinchi bayt → to'rtinchi o'ringa
To'rtinchi bayt → birinchi o'ringa
Natijani tekshirish uchun usul taklif qiling. 
 */

using System;
class Program
{
    unsafe static void Main()
    {
        Random rnd = new Random();
        int a = rnd.Next();
        int size = sizeof(byte);
        byte* b = (byte*)&a;
        Console.WriteLine(b[0] + " " + b[1] + " " + b[2] + " " + b[3]);
        byte b1 = b[0], b2 = b[1], b3 = b[2], b4 = b[3];
        b[0] = b4; b[1] = b1; b[2] = b2; b[3] = b3;
        Console.WriteLine(b[0] + " " + b[1] + " " + b[2] + " " + b[3]);
    }
}
