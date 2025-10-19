// System nomlar fazosini ulash: Console, string kabi klasslardan foydalanish uchun
using System;

// Yangi klass — ikkita tur parametrga ega umumiy metodni sinab ko'rish uchun
class MoreGenMethDemo
{
    // UMUMIY METOD: IKKI TUR PARAMETRI BOR — T va U
    // T — birinchi argumentning turi
    // U — ikkinchi argumentning turi
    // Ikkalasi ham har xil bo'lishi mumkin!
    static void show<T, U>(T a, U b)
    {
        Console.WriteLine("Birinchi argument: " + a);
        Console.WriteLine("Ikkinchi argument: " + b);
    }

    // Dastur boshlanishi
    static void Main()
    {
        // 1. AVTOMATIK ANIQLANISH (type inference)
        // Argumentlar: int (100) va char ('A')
        // Kompilyator avtomatik aniqlaydi: T = int, U = char
        show(100, 'A');
        // Natija:
        // Birinchi argument: 100
        // Ikkinchi argument: A

        // 2. Avtomatik: T = char, U = string
        show('B', "Bravo");
        // 'B' — char, "Bravo" — string
        // Kompilyator T = char, U = string deb qabul qiladi

        // 3. Avtomatik: T = char, U = char
        // Ikkala argument ham char
        show('C', 'D');

        // 4. DIQQAT! ANIQ KO'RSATILGAN TURLAR:
        // show<int, char>('C', 'D');
        // Bu yerda biz aytamizki:
        //   T = int
        //   U = char
        // Lekin argumentlar: 'C' va 'D' — ikkalasi ham char (belgi)!
        // Shunday qilsak ham, kompilyator 'C' ni avtomatik ravishda int ga aylantiradi!
        // Sababi: C# da char belgisi ichki tarzda Unicode raqami sifatida saqlanadi.
        // Masalan: 'C' → ASCII kodi 67, 'D' → 68
        // Shu sababli: char -> int konvertatsiyasi lekin int -> char emas!
        show<int, char>('C', 'D');
        // Natijada:
        // Birinchi argument: 67     (char 'C' -> int 67)
        // Ikkinchi argument: D      (U = char, shu sababli 'D' beozgarish)
    }
}