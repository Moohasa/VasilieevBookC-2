/*Quyidagilardan iborat dastur yozing:
Matnli(string) o'zgaruvchi yarating
Ko'rsatkichlar yordamida shu matnning xotirasiga to'g'ridan-to'g'ri kirish orqali
Matnni teskari tartibga o'zgartiring (inversiya)
Masalan: "Salom" → "molSa"
Buni to'g'ridan-to'g'ri string obyektida bajaring
Natijani ekranga chiqaring
*/

using System;
class Program
{
    unsafe static void Main()
    {
        string s = "Salom dunyo";
        Console.WriteLine(s);
        fixed (char* p = s)
        {
            int len = s.Length;
            for(int i = 0; i < len/2; i++)
            {
                char temp = p[i];
                p[i] = p[len - 1  - i];
                p[len - 1 - i] = temp;

            }
        }
        Console.WriteLine(s);
    }
}