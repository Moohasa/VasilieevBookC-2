/*
Quyidagilardan iborat dastur yozing:
double turidagi o'zgaruvchi e'lon qiling
Bir o'lchamli massiv yarating, uning elementlari byte* turidagi ko'rsatkichlar bo'lsin
Bu massivga double o'zgaruvchining xotirasidagi 1 baytlik bloklarning manzillari yozilsin, lekin faqat toq indekslilari:
1-bayt (indeks 0) → yoziladi ✅
2-bayt (indeks 1) → yozilmaydi ❌
3-bayt (indeks 2) → yoziladi ✅
4-bayt (indeks 3) → yozilmaydi ❌
va h.k.
So'ng, shu ko'rsatkichlar massivi orqali (indekslash orqali) double o'zgaruvchining barcha baytlarini 1, 2, 3, ... bilan to'ldiring
Natijani tekshiring
*/

using System;
class Program
{
    unsafe static void Main()
    {
        double a = 0;
        byte* pointer = (byte*)&a; 
       
        byte*[] arr = new byte*[4];
        byte* basePtr = (byte*)&a;
        arr[0] = basePtr + 0;
        arr[1] = basePtr + 2;
        arr[2] = basePtr + 4;
        arr[3] = basePtr + 6;
        int n = 1;
        for (int i = 0; i < arr.Length; i++)
        {

            *arr[i] = (byte) n;
            n++;
            *(arr[i] +1) = (byte)n;
            n++;
        }
        for(int i = 0; i < sizeof(double); i++)
        {

            Console.Write(pointer[i]+"  ");
        }
        Console.WriteLine();
        Console.WriteLine(a);

    }
}