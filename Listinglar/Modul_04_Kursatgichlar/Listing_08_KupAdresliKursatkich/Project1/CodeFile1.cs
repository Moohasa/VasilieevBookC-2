// System nomlar fazosini ulash — Console.WriteLine() uchun kerak
using System;

// Asosiy klass
class PointToPointerDemo
{
    // Asosiy dastur metodi — unsafe (xavfsiz bo'lmagan) kontekstda
    // Chunki ko'rsatkichlar ishlatilmoqda
    unsafe static void Main()
    {
        // Ikki ta butun sonli o'zgaruvchi e'lon qilinmoqda
        // A va B — stackda saqlanadi
        // Har biri 4 bayt joy egallaydi
        int A, B;

        // int* turidagi ko'rsatkich e'lon qilinmoqda
        // p — int turidagi o'zgaruvchining manzilini saqlaydi
        int* p;

        // int** turidagi ko'rsatkich e'lon qilinmoqda
        // q — int* turidagi ko'rsatkich (p) ning manzilini saqlaydi
        // Ya'ni: q — "ko'rsatkichga ishora qiluvchi ko'rsatkich"
        int** q;

        // q = &p;
        // q ga p ko'rsatkichning manzili o'tkazilmoqda
        // Endi q — p ning manzilini saqlaydi
        q = &p;

        // p = &A;
        // p ga A o'zgaruvchining manzili o'tkazilmoqda
        // Endi p — A ning manzilini saqlaydi
        p = &A;

        // **q = 123;
        // Bu ifoda quyidagicha ishlaydi:
        // *q — q ko'rsatayotgan joydagi qiymat → p (chunki q = &p)
        // **q — *p → p ko'rsatayotgan joy → A
        // Shu sababli: **q = 123 → A = 123
        **q = 123;

        // A ning qiymati ekranga chiqarilmoqda
        // Natija: 123
        Console.WriteLine(A);

        // *q = &B;
        // *q — q ko'rsatayotgan joydagi qiymat → p
        // *q = &B → p = &B
        // Endi p — B ning manzilini saqlaydi
        *q = &B;

        // *p = 321;
        // p — B ning manzilini saqlaydi
        // *p — B ning o'zini anglatadi
        // *p = 321 → B = 321
        *p = 321;

        // B ning qiymati ekranga chiqarilmoqda
        // Natija: 321
        Console.WriteLine(B);

        // Eslatma:
        // q — int** → ko'rsatkichga ishora qiladi
        // p — int* → o'zgaruvchiga ishora qiladi
        // Ko'p manzilli adresatsiya — kamdan-kam hollarda ishlatiladi
        // Lekin tizim dasturlashda, tashqi kutubxonalarda kerak bo'ladi
    }
}