// System nomlar fazosini ulash — Console.WriteLine() uchun kerak
using System;

// MyClass — oddiy klass
class MyClass
{
    // number — butun sonli maydon
    public int number;

    // Konstruktor — yangi obyekt yaratilganda chaqiriladi
    public MyClass(int n)
    {
        number = n;  // number maydoniga qiymat o'tkaziladi
    }

    // ~MyClass() — destruktor (finalizer)
    // Bu metod — garbage collector (GC) tomonidan ob'ekt o'chirilganda chaqiriladi
    // Eslatma: destruktor nazoratsiz chaqiriladi, vaqti aniq emas
    ~MyClass()
    {
        // Bu xabar — ob'ekt o'chirilayotganini ko'rsatadi
        // Lekin: number maydoni hali xotirada, lekin ob'ekt "o'chirilmoqda"
        Console.WriteLine(number + "\tobyekt maydoni o'chirildi");
    }
    // Nega destruktor kerak?
    // - Resurslarni tozalash uchun (file, network, memory)
    // - Ogohlantirish berish uchun
    // - Faqat reference type (class) lar uchun
    // - struct da destruktor bo'lmaydi
}

// Asosiy klass
class FixedDemo
{
    // Asosiy dastur metodi — unsafe (xavfsiz bo'lmagan) kontekstda
    unsafe static void Main()
    {
        // fixed — GC ni to'xtatmaydi, lekin ob'ektning o'chirilishini bloklaydi
        // Bu yerda: new MyClass(123).number ning manziliga ko'rsatkich yaratilmoqda
        // new MyClass(123) — anonim obyekt (nomi yo'q)
        // .number — uning maydoni
        // &new MyClass(123).number — shu maydonning manzili
        // Lekin: bu ob'ektga hech qanday o'zgaruvchi havola qilmaydi
        // Shu sababli: fixed blok tugagach, GC darhol o'chirishi mumkin
        fixed (int* p = &new MyClass(123).number)
        {
            // p — number maydonining manzilini saqlaydi
            // *p — shu manzildagi qiymatni o'qiydi
            Console.WriteLine("number maydoni qiymati: " + *p);
            // Natija: 123

            // *p = 321;
            // Ko'rsatkich orqali qiymat o'zgartirilmoqda
            // Bu — new MyClass(123) ob'ektining number maydonini o'zgartiradi
            *p = 321;

            Console.WriteLine("fixed bloki yakunlandi");
            // Bu xabar chiqdi, lekin ob'ekt hali o'chirilmagan
        }
        // fixed blok tugadi
        // Endi GC: "Bu ob'ektga hech kim murojaat qilmaydi" — deydi
        // Va ob'ekt o'chiriladi → ~MyClass() chaqiriladi
        // Natija: "321	ob'ekt maydoni o'chirildi"
    }
}