using System;
using System.Threading;

// Ikki oqim yordamida massivni chap va o'ng tomondan bir vaqtda to'ldirish
class FillingArrayDemo
{
    static void Main()
    {
        // 1. Massiv hajmi belgilanmoqda
        int size = 20;

        // 2. 20 ta elementli char massiv yaratildi
        char[] symbs = new char[size];

        // 3. Boshlang'ich holat: barcha kataklar '*' belgisi bilan to'ldiriladi
        for (int i = 0; i < size; i++)
        {
            symbs[i] = '*';
            Console.Write("|" + symbs[i]); // Har bir katak "|" bilan chetlanib chiqariladi
        }
        Console.WriteLine("|"); // Oxirgi vertikal chiziq va yangi qatorga o'tish

        // Natija: |*|*|*|...|*|       
        // 4. Ikki indeks aniqlandi:
        int first = 0;                    // Chap tomondagi keyingi bo'sh o'rin
        int second = symbs.Length - 1;    // O'ng tomondagi keyingi bo'sh o'rin

        Thread A, B; // Oqimlarni saqlash uchun o'zgaruvchilar
                     // 5. Oqim A: o'ng tomondan chapga qarab to'ldiradi
        A = new Thread(() =>
        {
            char start = 'Y'; // Belgi 'Y' dan boshlanadi va kamaytiriladi: Y, X, W, ...

            while (true) // Cheksiz tsikl
            {
                if (second > first) // Agar o'ngdagi joy chapdan katta bo'lsa (ya'ni orada joy bor)
                {
                    symbs[second] = start; // Joriy o'ng katakka harf yoziladi
                    start--;             // Keyingi harf (oldingi alifboda)
                    second--;            // O'ng indeks bittaga kamaytiriladi
                    Thread.Sleep(100);   // 100 ms kutish (vizual sekinlik uchun)
                }
                else
                {
                    // Joy tugadi, oqim o'zini to'xtatadi
                    Thread.CurrentThread.Abort();
                }
            }
        });
        // 6. Oqim B: chap tomondan o'ngga qarab to'ldiradi
        B = new Thread(() =>
        {
            char start = 'A'; // Belgi 'A' dan boshlanadi va oshiriladi: A, B, C, ...

            while (true) // Cheksiz tsikl
            {
                if (first < second) // Agar chapdagi joy o'ngdan kichik bo'lsa (joy bor)
                {
                    symbs[first] = start; // Joriy chap katakka harf yoziladi
                    start++;              // Keyingi harf (keyingi alifboda)
                    first++;              // Chap indeks bittaga oshiriladi
                    Thread.Sleep(100);    // 100 ms kutish
                }
                else
                {
                    // Joy tugadi, oqim o'zini to'xtatadi
                    Thread.CurrentThread.Abort();
                }
            }
        });
        // 7. Ikkala oqim ishga tushirildi
        A.Start();
        B.Start();

        // 8. Asosiy oqim ularning ikkalasi tugaguncha kutadi
        if (A.IsAlive)
            A.Join(); // A tugaguncha kut
        if (B.IsAlive)
            B.Join(); // B tugaguncha kut
                      // 9. Yakuniy massivni chop etish
        for (int i = 0; i < symbs.Length; i++)
        {
            Console.Write("|" + symbs[i]);
        }
        Console.WriteLine("|");
    }
}