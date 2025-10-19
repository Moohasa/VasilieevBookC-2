/*
 * int turidagi uchta o'zgaruvchi e'lon qiling.
Birinchi ikkisiga tasodifiy (tasodifiy son generatori orqali) qiymat 
berilsin.
Uchinchi o'zgaruvchining xotirasi quyidagicha to'ldirilsin:
Birinchi 2 bayti — birinchi o'zgaruvchining oxirgi 2 bayti 
(yoki birinchi 2 bayti, lekin mantiqiy tarzda)
Keyingi 2 bayti — ikkinchi o'zgaruvchining birinchi 2 bayti 
(yoki oxirgi 2 bayti)
Natijani tekshirish uchun usul taklif qiling. 
 */

using System;
class Program
{
    unsafe static void Main()
    {
        Random rnd = new Random();
        int a = rnd.Next();
        int b = rnd.Next();
        int c = 0;
        Console.WriteLine(a + " " + b + " " + c);
        byte* a1 = (byte*)&a;
        byte* b1 = (byte*)&b;
        byte* c1 = (byte*)&c;

        c1[0] = a1[0]; c1[1] = a1[1];
        c1[2] = b1[0]; c1[3] = b1[1];



        Console.WriteLine("a:  {0} {1}  {2} {3}", 
            a1[0], a1[1], a1[2], a1[3]);
        Console.WriteLine("b:  {0} {1}  {2} {3}",
            b1[0], b1[1], b1[2], b1[3]);
        Console.WriteLine("c:  {0} {1}  {2} {3}",
            c1[0], c1[1], c1[2], c1[3]);

        Console.WriteLine(a + " " + b + " " + c);

    }
}