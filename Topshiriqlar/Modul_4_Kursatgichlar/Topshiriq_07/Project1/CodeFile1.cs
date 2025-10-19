/*
 * Quyidagilardan iborat dastur yozing:
int turidagi 2 ta elementli massiv yarating
Massivning xotirasini 1 baytlik bloklar sifatida to'ldiring
To'ldirishda natural sonlar ketma-ketligi (1, 2, 3, 4, 5, ...) ishlatilsin
Keyin:
Har bir baytning qiymatini ekranga chiqaring
Har bir massiv elementining qiymatini ekranga chiqaring
Natijani tahlil qiling va nima uchun shunday bo'lganini tushuntiring

 */

using System;
class Program
{
    unsafe static void Main()
    {
        int[] arr = new int[2];
        fixed (int* pointer = arr)
        {
            byte* p = (byte*)pointer;
            byte n = 1;
            int size =  arr.Length * sizeof(int);
            for (int i = 0; i < size; i++)
            {
                p[i] = n;
                Console.Write(p[i]+", ");
                n++;
            }
        }
        Console.WriteLine();
        Console.WriteLine("Massiv elementlari qiymati\n{0}\n{1}", arr[0], arr[1]);
    }
}