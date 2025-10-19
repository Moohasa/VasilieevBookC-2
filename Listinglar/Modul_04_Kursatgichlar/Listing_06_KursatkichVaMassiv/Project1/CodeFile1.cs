// System nomlar fazosini ulash — Console.WriteLine() uchun kerak
using System;

// Asosiy klass
class ArrayPointerDemo
{
    // Asosiy dastur metodi — unsafe (xavfsiz bo'lmagan) kontekstda
    // Chunki ko'rsatkichlar ishlatilmoqda
    unsafe static void Main()
    {
        // massiv hajmi — 10 ta element
        int size = 10;

        // int* turidagi ko'rsatkich e'lon qilinmoqda
        // q — massiv oxiriga ishora qiladi
        int* q;

        // 10 ta elementli butun sonli massiv yaratilmoqda
        // massiv heapda saqlanadi
        // GC uni siljitishi mumkin
        int[] nums = new int[size];

        // Ekranga xabar chiqarilmoqda
        Console.WriteLine("Massivni to'ldirish");

        // fixed — massiv manzilini "bog'lab" qo'yadi
        // GC nums massivni siljitmaydi
        // p — nums massivining boshlanish manzilini saqlaydi
        fixed (int* p = nums)
        {
            // q = p + size - 1;
            // p — birinchi element manzili
            // p + 9 — oxirgi element manzili (chunki size=10)
            // q endi oxirgi elementga ishora qiladi
            q = p + size - 1;

            // Sikl: massivni 1 dan 10 gacha sonlar bilan to'ldirish
            // p[i] = i + 1;
            // Bu — ko'rsatkich orqali massivga yozish
            // p[0]=1, p[1]=2, ..., p[9]=10
            for (int i = 0; i < nums.Length; i++)
            {
                p[i] = i + 1;                 // nums[i] = i + 1 bilan bir xil
                Console.Write("|" + nums[i]); // ekranga chiqarish
            }
            Console.WriteLine("|"); // yakunlovchi vertikal chiziq

            // while(p <= q) — q ko'rsatkichni boshidan oxirigacha siljitish
            // Har bir iteratsiyada:
            //  - *q — q ko'rsatayotgan element
            //  - (*q) *= (*q) — elementni kvadratga ko'tarish
            //  - q-- — q ni oldingi elementga siljitish (1 int blok orqaga)
            while (p <= q)
            {
                (*q) *= (*q);  // q ko'rsatayotgan elementni kvadratga ko'tarish
                q--;           // q ni bitta int blok orqaga siljitish
            }
            // Sikl tugagach:
            // barcha elementlar kvadratga ko'tarilgan
            // q = p - 1 → sikl sharti buziladi
        }
        // fixed blok tugadi
        // Endi GC nums ni siljitishi mumkin

        // Ekranga xabar chiqarilmoqda
        Console.WriteLine("Massiv o'zgarishdan so'ng");

        // Massivni o'qish va ekranga chiqarish
        for (int i = 0; i < nums.Length; i++)
        {
            Console.Write("|" + nums[i]); // 1, 4, 9, 16, 25, 36, 49, 64, 81, 100
        }
        Console.WriteLine("|"); // yakunlovchi vertikal chiziq

        // Eslatma:
        // fixed — massiv manzilini vaqtincha "bog'laydi"
        // Ko'rsatkichlar faqat fixed blok ichida ishlaydi
        // Massivga to'g'ridan-to'g'ri kirish uchun kerak
    }
}