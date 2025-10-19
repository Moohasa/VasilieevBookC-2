// System nomlar fazosini ulash — Console.WriteLine() uchun kerak
using System;

// Asosiy klass
class OparationWithPointersDemo
{
    // Asosiy dastur metodi — unsafe (xavfsiz bo'lmagan) kontekstda
    unsafe static void Main()
    {
        // double turidagi o'zgaruvchi e'lon qilinmoqda
        // Bu o'zgaruvchi xotirada 8 bayt joy egallaydi (sizeof(double) == 8)
        double val;

        // Yordamchi o'zgaruvchi — sikl uchun
        int k = 1;

        // Ikki ta double* ko'rsatkich e'lon qilinmoqda
        // start — val o'zgaruvchining manzilini saqlaydi
        // end — start dan keyingi double blok manzilini saqlaydi
        double* start, end;

        // start ga val o'zgaruvchining manzili o'tkazilmoqda
        start = &val;

        // end = start + 1;
        // Bu yerda "1" — 1 ta double blok (8 bayt)
        // Ya'ni: end = start + 8 bayt
        end = start + 1;

        // start va end manzillari ekranga chiqarilmoqda
        // (uint) — manzilni butun son sifatida ko'rsatish
        Console.WriteLine("start manzili\t{0}", (uint)start);
        Console.WriteLine("end manzili\t {0}", (uint)end);

        // Ikkala manzil orasidagi farq bayt sifatida
        // (uint)end - (uint)start → 8 (chunki double 8 bayt)
        Console.WriteLine("Manzil o'rtasidagi farq{0,6}", (uint)end - (uint)start);

        // Ko'rsatkichlar orasidagi farq (double* uchun)
        // end - start = 1 → 1 ta double blok oraliq
        Console.WriteLine("double ko'rsatkich farqlari\t{0}", end - start);

        // int* ga o'tkazib farq hisoblanmoqda
        // Lekin: int 4 bayt → 8 bayt / 4 = 2 ta int bloki
        // Shu sababli: (int*)end - (int*)start = 2
        Console.WriteLine("int ko'rsatgich farqlari\t{0}", (int*)end - (int*)start);

        // char* ga o'tkazib farq hisoblanmoqda
        // char 2 bayt → 8 bayt / 2 = 4 ta char bloki
        // Natija: 4
        Console.WriteLine("char ko'rsatgich farqlari\t{0}", (char*)end - (char*)start);

        // byte* ga o'tkazib farq hisoblanmoqda
        // byte 1 bayt → 8 bayt / 1 = 8 ta byte bloki
        // Natija: 8
        Console.WriteLine("byte ko'rsatgich farqlari\t{0}", (byte*)end - (byte*)start);

        // byte* turidagi ko'rsatkich e'lon qilinmoqda
        // p = start manzilini byte sifatida ko'radi
        byte* p = (byte*)start;

        // char* turidagi ko'rsatkich
        // q = start manzilini char sifatida ko'radi (2 bayt)
        char* q = (char*)start;

        // int* turidagi ko'rsatkich
        // r = start manzilini int sifatida ko'radi (4 bayt)
        int* r = (int*)start;

        // 1-BO'LM: byte* orqali yozish
        Console.WriteLine("byte turi:");
        Console.WriteLine("Manzil\tqiymat");

        // while (p < end) — p endi start dan end gacha aylanadi
        // Har bir iteratsiyada:
        //  - *p = k (k = 1, 3, 5, 7, 9, 11, 13, 15)
        //  - p++ → p ni keyingi byte ga siljitish
        //  - k += 2 → k ni 2 taga oshirish
        while (p < end)
        {
            *p = (byte)k;                     // p ko'rsatayotgan joyga k yozilmoqda
            Console.WriteLine("{0}\t{1}", (uint)p, *p); // manzil va qiymat chiqarilmoqda
            p++;                              // p keyingi baytga siljidi (1 bayt)
            k += 2;                           // k 2 taga oshiriladi
        }
        // Natija: 8 ta baytga 1,3,5,7,9,11,13,15 yoziladi

        // 2-BO'LM: char* orqali yozish
        Console.WriteLine("char turi:");
        Console.WriteLine("Manzil\tqiymat");

        // for (k = 0; q + k < end; k++)
        // q + k — q dan k ta char blok oldinga siljish
        // shart: q + k < end → 4 marta aylanadi (chunki 8 bayt = 4 ta char)
        for (k = 0; q + k < end; k++)
        {
            *(q + k) = (char)('A' + 2 * k);   // 'A', 'C', 'E', 'G'
            Console.WriteLine("{0}\t{1}", (uint)(q + k), *(q + k));
        }
        // Natija: 4 ta char blokga 'A', 'C', 'E', 'G' yoziladi
        // Har bir char 2 bayt, jami 8 bayt

        // 3-BO'LM: int* orqali yozish
        Console.WriteLine("int turi:");
        Console.WriteLine("Manzil\tqiymat");

        // for (k = 0; &r[k] < end; k++)
        // &r[k] — r[k] ning manzili
        // r[k] = r + k → k ta int blok oldinga
        // shart: &r[k] < end → 2 marta aylanadi (chunki 8 bayt = 2 ta int)
        for (k = 0; &r[k] < end; k++)
        {
            r[k] = 5 * (k + 1);               // r[0] = 5, r[1] = 10
            Console.WriteLine("{0}\t{1}", (uint)&r[k], r[k]);
        }
        // Natija: 2 ta int blokga 5 va 10 yoziladi

        // Eslatma: Barcha yozuvlar bitta xotira bo'lagiga (val) amal qiladi
        // Lekin turli turlarda: byte, char, int
        // Oxirgi yozuv (int) — avvalgilarini qisman yozib yuboradi
    }
}