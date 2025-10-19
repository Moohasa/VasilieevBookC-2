// System nomlar fazosini ulash — Console.WriteLine() uchun kerak
using System;

// Asosiy klass
class MiniArrayDemo
{
    // Asosiy dastur metodi — unsafe (xavfsiz bo'lmagan) kontekstda
    unsafe static void Main()
    {
        // double turidagi o'zgaruvchi e'lon qilinmoqda
        // Bu o'zgaruvchi xotirada 8 bayt joy egallaydi (sizeof(double) == 8)
        double miniarray;

        // double turining hajmi (bayt) / byte turining hajmi (1 bayt) = 8
        // Ya'ni: double 8 ta byte dan iborat
        int m = sizeof(double) / sizeof(byte); // m = 8

        // Umumiy ko'rsatkich (void*) e'lon qilinmoqda
        // void* — istalgan turdagi manzilni saqlaydi, lekin bevosita ishlatib bo'lmaydi
        void* pnt;

        // pnt ga miniarray o'zgaruvchining manzili o'tkazilmoqda
        pnt = &miniarray;

        // byte* turidagi ko'rsatkich e'lon qilinmoqda
        byte* p;

        // void* ni byte* ga o'tkazish — endi xotirani 1 baytlik bloklar sifatida ko'rish mumkin
        p = (byte*)pnt;

        // Birinchi sikl: 8 ta baytga ketma-ket 1 dan 8 gacha qiymatlar yozilmoqda
        for (int i = 0; i < m; i++)
        {
            p[i] = (byte)(i + 1);           // p[i] — i-indeksdagi baytga (i+1) yoziladi
            Console.Write("|" + p[i]);      // Natija: |1|2|3|4|5|6|7|8
        }
        Console.WriteLine("|"); // Yakunlovchi vertikal chiziq

        // p endi oxirgi baytga ishora qiladi (miniarray ning oxirgi bayti)
        // chunki &miniarray birinchi bayt manzilini beradi, +m-1 → oxirgisiga
        p = (byte*)pnt + m - 1;

        // Ikkinchi sikl: oxiridan boshlab, teskari tartibda o'qish
        // q[-i] — p dan i ta blok orqaga siljish
        for (int i = 0; i < m; i++)
        {
            Console.Write("|" + p[-i]);     // Natija: |8|7|6|5|4|3|2|1
        }
        Console.WriteLine("|");

        // double turining hajmi (8 bayt) / char turining hajmi (2 bayt) = 4
        // Ya'ni: double 4 ta char dan iborat (har biri 2 bayt)
        int n = sizeof(double) / sizeof(char); // n = 4

        // char* turidagi ko'rsatkich e'lon qilinmoqda
        char* q;

        // void* ni char* ga o'tkazish — endi xotirani 2 baytlik bloklar (char) sifatida ko'rish
        q = (char*)pnt;

        // Uchinchi sikl: 4 ta char blokiga 'A', 'B', 'C', 'D' belgilari yozilmoqda
        for (int i = 0; i < n; i++)
        {
            q[i] = (char)('A' + i);         // q[0]='A', q[1]='B', q[2]='C', q[3]='D'
            Console.Write("|" + q[i]);      // Natija: |A|B|C|D
        }
        Console.WriteLine("|");

        // q endi oxirgi char blokka ishora qiladi
        q = (char*)pnt + n - 1;

        // To'rtinchi sikl: teskari tartibda o'qish
        for (int i = 0; i < n; i++)
        {
            Console.Write("|" + q[-i]);     // Natija: |D|C|B|A
        }
        Console.WriteLine("|");

        // Eslatma: Bu kod xotirani turli usullarda "qidirish" imkonini beradi:
        // - 1 bayt (byte) — har bir bayt alohida
        // - 2 bayt (char) — juft baytlar bitta belgi sifatida
        //
        // Lekin: double o'zgaruvchiga yozilgan qiymatlar — uning haqiqiy qiymati emas,
        // balki xotiraning baytlariga bevosita yozish. Bu — faqat tushuntirish uchun.
    }
}