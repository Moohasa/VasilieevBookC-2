using System;
using System.Threading;

// 6 ta satrli massivni har bir satrini alohida oqimda to'ldirish
class ThreadArrayDemo
{
    static void Main()
    {
        // 1. 6x9 o'lchamli ikki o'lchovli butun sonlar massivi yaratildi
        int[,] nums = new int[9, 9];

        // 2. 6 ta oqim saqlash uchun massiv yaratildi (har bir satr uchun bitta oqim)
        Thread[] t = new Thread[nums.GetLength(0)]; // nums.GetLength(0) = 6

        // 3. Har bir oqimni yaratish va ishga tushirish
        for (int i = 0; i < t.GetLength(0); i++) // i = 0 dan 5 gacha
        {
            int p = i; // Muhim: 'i' ni lambda ichiga o'tkazish uchun nusxasi olindi

            // Yangi oqim yaratilmoqda
            t[i] = new Thread(() =>
            {
                // Har bir ustun uchun
                for (int j = 0; j < nums.GetLength(1); j++) // j = 0 dan 8 gacha
                {
                    // Satr raqami (p+1) * Ustun raqami (j+1) → Kopaytma jadvali
                    nums[p, j] = (p + 1) * (j + 1);

                    // Har bir katak to'ldirilgandan keyin 1 soniya kutish
                    Thread.Sleep(1000);
                }
            });

            // Oqim ishga tushirildi
            t[i].Start();
        }
        // 4. Asosiy oqim hamma oqimlar tugaguncha kutadi
        for (int i = 0; i < t.Length; i++)
        {
            if (t[i].IsAlive)
                t[i].Join(); // i-oqim tugaguncha kut
        }
        // 5. Yakuniy massivni chop etish (ko'paytirish jadvalining bir qismi)
        for (int i = 0; i < nums.GetLength(0); i++)
        {
            for (int j = 0; j < nums.GetLength(1); j++)
            {
                // Qiymatni chapga tekislab (align) chiqarish
                Console.Write("{0,-4}", nums[i, j]);
            }
            Console.WriteLine(); // Har bir satrdan keyin yangi qator
        }
    }
}