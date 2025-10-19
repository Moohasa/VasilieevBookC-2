// System nomlar fazosini ulash — Console.WriteLine() uchun kerak
using System;

// Asosiy klass
class ArrayOfPointersDemo
{
    // Asosiy dastur metodi — unsafe (xavfsiz bo'lmagan) kontekstda
    // Chunki ko'rsatkichlar ishlatilmoqda
    unsafe static void Main()
    {
        // Uchta butun sonli o'zgaruvchi e'lon qilinmoqda
        // x = 100, y = 200, z = 300
        // Barchasi stackda saqlanadi
        int x = 100, y = 200, z = 300;

        // int*[] — ko'rsatkichlar massivi
        // Har bir element — int* turidagi ko'rsatkich
        // Massiv heapda saqlanadi, lekin uning elementlari stackdagi manzillarni saqlaydi
        int*[] nums = new int*[3];

        // nums[0] = &x; — x o'zgaruvchining manzili nums[0] ga saqlanadi
        // nums[1] = &y; — y ning manzili
        // nums[2] = &z; — z ning manzili
        nums[0] = &x; nums[1] = &y; nums[2] = &z;

        // Ekranga qiymatlar chiqarilmoqda
        // nums[0][0] — nums[0] ko'rsatkich orqali x qiymatini o'qish
        // *nums[1] — nums[1] ko'rsatkich orqali y qiymatini o'qish
        // nums[2][0] — nums[2] ko'rsatkich orqali z qiymatini o'qish
        // Barchasi bir xil: qiymatni o'qish
        Console.WriteLine("Sonlar: {0}, {1}, {2}",
            nums[0][0], *nums[1], nums[2][0]);

        // char*[] — char* turidagi ko'rsatkichlar massivi
        // Har biri 2 baytlik belgiga ishora qiladi
        char*[] symbs = new char*[3];

        // &x, &y, &z manzillari char* ga o'tkazilmoqda
        // Bu — xotirani 2 baytlik bloklar sifatida ko'rish
        // Lekin: int 4 bayt, char 2 bayt → har bir int 2 ta char ga bo'linadi
        symbs[0] = (char*)&x;
        symbs[1] = (char*)&y;
        symbs[2] = (char*)&z;

        // Yordamchi o'zgaruvchi — belgi uchun
        char s = 'A';

        // Tashqi sikl: har bir ko'rsatkich uchun (x, y, z)
        for (int i = 0; i < symbs.Length; i++)
        {
            // Ichki sikl: har bir int ni 2 ta char ga bo'lish
            // sizeof(int) = 4, sizeof(char) = 2 → 4 / 2 = 2 marta
            for (int j = 0; j < sizeof(int) / sizeof(char); j++)
            {
                // symbs[i][j] = s;
                // i-indeksdagi ko'rsatkich orqali j-indeksdagi baytga s yozilmoqda
                symbs[i][j] = s;

                // s birga oshiriladi: 'A' → 'B' → 'C' → ...
                s++;

                // Har yozilgan belgi ekranga chiqarilmoqda
                Console.Write(symbs[i][j] + "  ");
            }
            // Har bir int uchun qator yakunlanadi
            Console.WriteLine();
        }
        // Natija: 
        // A  B  
        // C  D  
        // E  F  

        // x, y, z qiymatlari o'zgarganligi ekranga chiqarilmoqda
        // Chunki ularning xotirasiga to'g'ridan-to'g'ri yozildi
        Console.WriteLine("Sonlar: {0}, {1}, {2}",
           x, y, z);
        // Natija: 16961, 17153, 17345 (ya'ni 'B'<<8 | 'A', 'D'<<8 | 'C', ...)

        // Tekshiruv: yana hammasi bir xil qiymatni o'qiydi
        Console.WriteLine("Tekshiruv: {0}, {1}, {2}",
           nums[0][0], *nums[1], nums[2][0]);

        // Yana bir bor: char* ni int* ga o'tkazib, qiymatni o'qish
        // *(int*)symbs[0] — symbs[0] manzilini int* sifatida o'qish
        // Ya'ni: 2 ta char ni bitta int qilish
        Console.WriteLine("Yana bir bor: {0}, {1}, {2}",
           *(int*)symbs[0], *(int*)symbs[1], *(int*)symbs[2]);

        // Taqqoslov: faqat birinchi belgi o'qilmoqda
        // *symbs[0] — symbs[0][0] bilan bir xil
        Console.WriteLine("Taqqoslov: {0}, {1}, {2}",
           *symbs[0], *symbs[1], symbs[2][0]);
        // Natija: A, C, E
    }
}