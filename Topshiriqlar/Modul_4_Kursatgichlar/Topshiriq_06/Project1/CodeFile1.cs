/*
 Quyidagilardan iborat dastur yozing:
Klass e'lon qiling, unda bitta int maydoni bo'lsin
Shu klass asosida obyekt yarating
Ko'rsatkichlar yordamida:
Maydonning birinchi 2 baytiga 'A' belgisini yozing
Keyingi 2 baytiga 'B' belgisini yozing
Keyin maydonning qiymatini ekranga chiqaring
Natijani tahlil qiling va nima uchun shunday bo'lganini tushuntiring
 */
using System;

class MyClass
{
    public int value;  // 4 bayt
}

class Program
{
    unsafe static void Main()
    {
        MyClass myClass = new MyClass();
        fixed(int*point = &myClass.value)
        {
            byte* p = (byte*)point;
            p[0] =(byte)'A';
            p[1] = (byte)'A';
            p[2] = (byte)'B';
            p[3] = (byte)'B';

            // Tekshirish: har bir bayt to'g'ri yozilganligini ko'ring
            Console.WriteLine($"p[0] = {p[0]} ({(char)p[0]})");
            Console.WriteLine($"p[1] = {p[1]} ({(char)p[1]})");
            Console.WriteLine($"p[2] = {p[2]} ({(char)p[2]})");
            Console.WriteLine($"p[3] = {p[3]} ({(char)p[3]})");

            Console.WriteLine(1111638337.ToString("X8")); // Natija: 42414141
            Console.WriteLine(myClass.value);
        }
        Console.WriteLine(myClass.value);
    }
}