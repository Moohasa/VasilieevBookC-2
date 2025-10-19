/*Quyidagilardan iborat dastur yozing:
int turidagi o'zgaruvchi e'lon qiling
Ko'rsatkich ustida ko'rsatkich (char**) e'lon qiling
Shu char** orqali:
int o'zgaruvchining birinchi 2 baytiga 'A' belgisini yozing
Keyingi 2 baytiga 'B' belgisini yozing
int o'zgaruvchining qiymatini ekranga chiqaring
Natijani tahlil qiling va nima uchun shunday bo'lganini tushuntiring
*/

using System;
class Program
{
    unsafe static void Main()
    {
        int a = 0; 
        char* p = (char*)&a;
        char** pp = &p;

        (*pp)[0] =(char)( 'A' | ('A' << 8)); 
        (*pp)[1] =(char) ('B' | ('B' << 8));
        

        byte* b = (byte*)&a;

        Console.WriteLine("a o'zgaruvchini char tipida tarkibi");
        for(int i = 0; i < 4; i++)
        {
            Console.Write(b[i] + " ");
        }
        Console.WriteLine();
        Console.WriteLine(a);
    }
}