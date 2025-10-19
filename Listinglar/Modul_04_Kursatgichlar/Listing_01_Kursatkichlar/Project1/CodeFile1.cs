// System nomlar fazosini ulash — Console.WriteLine() uchun kerak
using System;

// Asosiy klass
class PointersDemo
{
    // Asosiy dastur metodi — unsafe (xavfsiz bo'lmagan) kontekstda
    unsafe static void Main()
    {
        // Butun sonli o'zgaruvchi e'lon qilinmoqda (qiymati hali belgilanmagan)
        int n;

        // int* turidagi ko'rsatkich e'lon qilinmoqda
        int* p;

        // p ko'rsatkichga n o'zgaruvchining xotiradagi manzili o'tkazilmoqda
        p = &n;

        // p orqali ko'rsatilayotgan manzilga 123 qiymati yozilmoqda
        // Bu n = 123 deb yozish bilan bir xil ta'sir qiladi
        *p = 123;

        // n ning qiymati ekranga chiqarilmoqda
        Console.WriteLine("O'zgaruvchi qiymati:  n = {0}", n); // Natija: 123

        // p ko'rsatkich orqali qiymat o'qilmoqda — xuddi shu qiymat
        Console.WriteLine("O'zgaruvchi qiymati: *p = {0}", *p); // Natija: 123

        // p ning o'zi (ya'ni manzil) ekranga chiqarilmoqda
        // (uint)p — manzilni butun son sifatida ko'rsatish
        Console.WriteLine("O'zgaruvchi adresi: n:  {0}", (uint)p);

        Console.WriteLine(); // Bo'sh qator

        // byte* turidagi ko'rsatkich e'lon qilinmoqda
        byte* q;

        // char* turidagi ko'rsatkich e'lon qilinmoqda
        char* s;

        // p (int* manzil) ni byte* ga o'tkazish
        // Ko'rsatkich turi o'zgardi, lekin manzil bir xil
        q = (byte*)p;

        // Xuddi shunday, p ni char* ga o'tkazish
        s = (char*)p;

        // n ga katta qiymat berilmoqda — 65601
        n = 65601;

        // Barcha ko'rsatkichlarning manzillari bir xil — chunki ular bitta joyga ishora qiladi
        Console.WriteLine("Ko'rsatgichdagi adres p:  {0}", (uint)p);
        Console.WriteLine("Ko'rsatgichdagi adres q:  {0}", (uint)q);
        Console.WriteLine("Ko'rsatgichdagi adres s:  {0}", (uint)s);

        Console.WriteLine(); // Bo'sh qator

        // int* p orqali qiymat o'qilmoqda — 65601
        Console.WriteLine("int turidagi qiymat p:  {0}", *p);

        // byte* q orqali o'qilgan qiymat — faqat 1 bayt (8 bit) o'qiladi
        // int 4 bayt, lekin byte faqat birinchi baytni o'qiydi (kichik yoki katta endianlikka qarab)
        Console.WriteLine("byte turidagi qiymat p:  {0}", *q);

        // char* s orqali o'qilgan qiymat — 2 bayt (char = 16 bit)
        // 65601 ni 2 bayt sifatida o'qiydi — natija: 'A' (lekin aslida 65601 % 65536 = 65 → 'A')
        Console.WriteLine("char turidagi qiymat p:  \'{0}\'", *s);

        // n ning qiymati ham o'zgarmagan — 65601
        Console.WriteLine("O'zgaruvchi qiymati: n = {0}", n);

        Console.WriteLine(); // Bo'sh qator

        // char* s orqali qiymat o'zgartirilmoqda — 'F' (70) yozilmoqda
        // Faqat birinchi 2 baytga ta'sir qiladi
        *s = 'F';

        // *s = 'F' — n ning faqat pastki 2 baytini o'zgartiradi
        // 65601 (hex: 0x010041) → 70 (hex: 0x0046) → n endi 70 bo'ladi (agar kichik endian bo'lsa)

        // int* p orqali qiymat o'qilganda — yangi qiymat
        Console.WriteLine("int turidagi qiymat p:  {0}", *p);

        // byte* q — birinchi baytni o'qiydi (70)
        Console.WriteLine("byte turidagi qiymat p:  {0}", *q);

        // char* s — 'F' ni o'qiydi
        Console.WriteLine("char turidagi qiymat p:  \'{0}\'", *s);

        // n ning qiymati ham o'zgargan — endi 70 (yoki 70 + 65536 * k), chunki *s faqat 2 bayt o'zgartiradi
        Console.WriteLine("O'zgaruvchi qiymati: n = {0}", n);

        // Eslatma: Natija xotira tartibi (endianness) ga qarab farq qilishi mumkin
        // Ko'pincha x86/x64 — little-endian: pastki bayt birinchi joylashadi
    }
}