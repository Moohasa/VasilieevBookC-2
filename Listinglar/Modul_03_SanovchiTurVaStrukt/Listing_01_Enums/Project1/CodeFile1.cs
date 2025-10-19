// Kerakli nom fazoni ulash: Console, Array, Enum kabi klasslar uchun
using System;

// Hayvonlar nomli sanovchi tur (enum) e'lon qilinmoqda
// Bu turdagi o'zgaruvchi faqat ro'yxatdagi qiymatlardan birini qabul qiladi
enum Hayvonlar
{
    Mushuk,  // Avtomatik ravishda 0
    It,      // 1
    Tulki,   // 2
    Buri,    // 3
    Ayiq     // 4
};

// Tangalar nomli boshqa bir enum — bu yerda qiymatlar o'z qo'lingiz bilan berilgan
enum Tangalar
{
    Bir = 1,     // Qiymat: 1
    ikki,        // Qiymat: 2 (oldingisidan +1)
    besh = 5,    // Qiymat: 5
    un = 10,     // Qiymat: 10
    ellik = 50   // Qiymat: 50
};

// Asosiy klass — dastur shu klass ichida boshlanadi
class EnumDemo
{
    // Dasturning kirish nuqtasi
    static void Main()
    {
        // Ekranga sarlavha chiqarish
        Console.WriteLine("Jonzotlar dunyosi");

        // 'hayvon' nomli o'zgaruvchi e'lon qilinmoqda, turi — Hayvonlar (enum)
        // Boshlang'ich qiymat: Mushuk (qiymati 0)
        Hayvonlar hayvon = Hayvonlar.Mushuk;

        // Ekranga chiqarish:
        // {0,5} — hayvon nomini 5 belgi kenglikda, o'ngga tekislab chiqar
        // {1} — (int)hayvon — hayvonni butun songa aylantirish (0)
        Console.WriteLine("Hayvon: {0,5} yoki {1}", hayvon, (int)hayvon);

        // hayvon o'zgaruvchisiga yangi qiymat berilmoqda: It (qiymati 1)
        hayvon = Hayvonlar.It;

        // Yana chiqarish: It va 1
        Console.WriteLine("Hayvon: {0,5} yoki {1}", hayvon, (int)hayvon);

        // ENUMGA TO'G'RIDAN-TO'G'RI +1 QO'SHIB BO'LMAYDI!
        // Lekin biz int ga o'tkazib, keyin enumga qaytaramiz:
        hayvon = (Hayvonlar)((int)hayvon + 1); // It(1) + 1 = 2 → Tulki

        // Chiqarish: Tulki va 2
        Console.WriteLine("Hayvon: {0,5} yoki {1}", hayvon, (int)hayvon);

        // Yana bitta qadam oldinga: Tulki(2) + 1 = 3 → Buri
        hayvon = (Hayvonlar)((int)hayvon + 1);

        // Chiqarish: Buri va 3
        Console.WriteLine("Hayvon: {0,5} yoki {1}", hayvon, (int)hayvon);

        // Yangi bo'lim: Moliya dunyosi
        Console.WriteLine("Moliya dunyosi:");

        // 'tanga' nomli o'zgaruvchi e'lon qilinmoqda, turi — Tangalar
        Tangalar tanga;

        // Enum.GetValues() — barcha enum qiymatlarini massiv sifatida qaytaradi
        // typeof(Tangalar) — Tangalar turini oladi
        // Natija: [Bir, ikki, besh, un, ellik]
        Array nomlar = Enum.GetValues(typeof(Tangalar));

        // for sikli orqali barcha qiymatlar bo'ylab aylanamiz
        for (int i = 0; i < nomlar.Length; i++)
        {
            // nomlar.GetValue(i) — i-indeksdagi qiymatni oladi (masalan, Bir)
            // (Tangalar) — object dan Tangalar turiga o'tkazish (casting)
            tanga = (Tangalar)nomlar.GetValue(i);

            // Har bir tanga nomi va qiymatini chiqaramiz
            Console.WriteLine("Tanga: {0,5} yoki {1}", tanga, (int)tanga);
        }

        // Dastur tugadi
        // Natija:
        // Hayvon: Mushuk yoki 0
        // Hayvon:    It yoki 1
        // Hayvon: Tulki yoki 2
        // Hayvon:  Buri yoki 3
        // Moliya dunyosi:
        // Tanga:   Bir yoki 1
        // Tanga:  ikki yoki 2
        // Tanga:  besh yoki 5
        // Tanga:    un yoki 10
        // Tanga: ellik yoki 50
    }
}