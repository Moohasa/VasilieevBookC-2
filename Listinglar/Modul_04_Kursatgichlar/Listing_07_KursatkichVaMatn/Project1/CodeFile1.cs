// System nomlar fazosini ulash — Console.WriteLine() uchun kerak
using System;

// Asosiy klass
class StringAndPointers
{
    // Asosiy dastur metodi — unsafe (xavfsiz bo'lmagan) kontekstda
    // Chunki ko'rsatkichlar ishlatilmoqda
    unsafe static void Main()
    {
        // string txt — matnli o'zgaruvchi
        // "C#da dasturlash" — satr literali
        // Satrlar C#da "ozgarmas" (immutable) — ularni o'zgartirib bo'lmaydi
        string txt = "C#da dasturlash";

        // Satr ekranga chiqarilmoqda
        Console.WriteLine(txt);
        // Natija: C#da dasturlash

        // fixed(char* p = txt) — satrning xotira manzilini "bog'lash"
        // Sababi: satr heapda saqlanadi, GC uni siljitishi mumkin
        // fixed — GC ni to'xtatmaydi, lekin siljitishni bloklaydi
        // p — txt satrining birinchi belgining manzilini saqlaydi
        // char* — har bir belgi 2 bayt (16 bit), Unicode (UTF-16)
        fixed (char* p = txt)
        {
            // for sikli: p orqali satrni boshidan oxirigacha o'qish
            // Shart: p[i] != '\0' — null belgigacha davom et
            // Lekin: C# satrlari oxirida \0 bo'lmasa ham, uzunligi ma'lum
            // Bu shart aslida xavfli — lekin .NET satrlari ichki qurilishi tufayli ishlaydi
            for (int i = 0; p[i] != '\0'; i++)
            {
                // Har bir belgi ekranga chiqarilmoqda
                Console.Write("|" + p[i]);
                // Natija: |C|#|d|a| |d|a|s|t|u|r|l|a|s|h

                // p[i] = (char)('A' + i);
                // Bu yerda — satrning i-indeksdagi belgini o'zgartirish
                // 'A' + 0 = 'A', 'A' + 1 = 'B', 'A' + 2 = 'C', ...
                // Ya'ni: 
                //   p[0] = 'A'
                //   p[1] = 'B'
                //   p[2] = 'C'
                //   ...
                //   p[14] = 'O'
                // Lekin: bu — satrning xotirasiga to'g'ridan-to'g'ri yozish
                // Bu — xavfli, lekin `fixed` orqali ruxsat etilgan
                p[i] = (char)('A' + i);
            }
            Console.WriteLine("|"); // yakunlovchi vertikal chiziq

            // fixed blok ichida txt satrini qayta chiqarish
            // Lekin: txt — hali ham eski qiymatni saqlaydimi?
            Console.WriteLine(txt);
            // Natija: ABCDEFGHIJKLMNO
            // Chunki: biz xotirani o'zgartirdik, lekin satr havolasi o'zgarmadi
        }
        // fixed blok tugadi
        // Endi GC satrni siljitishi mumkin
    }
}