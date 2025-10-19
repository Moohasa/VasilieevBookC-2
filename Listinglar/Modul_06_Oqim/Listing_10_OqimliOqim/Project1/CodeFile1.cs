using System;
using System.Threading;

// Massivni rekursiv tarzda, har satr uchun yangi oqim yaratib to'ldirish
class ThreadInThread
{
    // Rekursiv metod: massivning i-satrini to'ldiradi, agar kerak bo'lsa keyingi satr uchun oqim ochadi
    static void fill(int[,] a, int i, Random r)
    {
        Thread t = null; // Keyingi oqim uchun havola

        // Agar joriy satr oxirgi satr bo'lmasa...
        if (i < a.GetLength(0) - 1)
        {
            // ... yangi oqim yaratiladi, unda keyingi satr (i+1) to'ldiriladi
            t = new Thread(() =>
            {
                fill(a, i + 1, r); // Rekursiv chaqiruv: keyingi satr
            });

            // Oqim ishga tushirildi
            t.Start();
        }

        // Joriy satrni to'ldirish
        for (int m = 0; m < a.GetLength(1); m++) // 9 ustun
        {
            a[i, m] = i * 10 + r.Next(10); // Masalan: 00-09, 10-19, ..., 50-59
        }

        // Agar keyingi oqim yaratilgan bo'lsa va hali ishlayotgan bo'lsa — kut
        if (t != null && t.IsAlive)
            t.Join(); // Joriy oqim keyingisi tugaguncha kutadi
    }
    static void Main()
    {
        // 6x9 o'lchamli ikki o'lchovli massiv
        int[,] nums = new int[6, 9];

        // Tasodifiy son generatori
        Random rnd = new Random();

        // Rekursiv to'ldirishni boshlash: 0-satr
        fill(nums, 0, rnd);

        // Yakuniy natijani chop etish
        for (int i = 0; i < nums.GetLength(0); i++)
        {
            for (int j = 0; j < nums.GetLength(1); j++)
            {
                Console.Write("{0,-4}", nums[i, j]); // Chapga tekislangan chiqish
            }
            Console.WriteLine();
        }
    }
}