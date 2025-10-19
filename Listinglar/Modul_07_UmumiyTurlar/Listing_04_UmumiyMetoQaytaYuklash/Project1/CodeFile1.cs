// System nomlar fazosini ulash: Console, string, int, char, Random emas, lekin kerak emas
using System;

// Klass nomi: Umumiy metodlarni overloading qilishni namoyish qiladi
class GenMethOverloadDemo
{
    // VERSIYA 1: Umumiy metod — istalgan tur uchun
    static void show<T>(T a)
    {
        Console.WriteLine("Versiya 1");
        Console.WriteLine("Argument:  " + a);
    }

    // VERSIYA 2: MAXSUS holat — faqat 'int' uchun
    static void show(int a)
    {
        Console.WriteLine("Versiya 2");
        Console.WriteLine("Argument:  " + a);
    }

    // VERSIYA 3: Ikki xil tur parametrga ega umumiy metod
    static void show<T, U>(T a, U b)
    {
        Console.WriteLine("Versiya 3");
        Console.WriteLine("Argument:  " + a);
        Console.WriteLine("Argument:  " + b);
    }

    // VERSIYA 4: Bitta umumiy va bitta aniq (int) parametrli metod
    static void show<T>(T a, int b)
    {
        Console.WriteLine("Versiya 4");
        Console.WriteLine("Argument:  " + a);
        Console.WriteLine("Argument:  " + b + " ( butun sonli)");
    }

    // DASTURNI BOSHLASH
    static void Main()
    {
        // 1. show('A') → char uzatildi
        // T = char → Versiya 1 ishlaydi (generic)
        show('A');
        Console.WriteLine();

        // 2. show(123) → int uzatildi
        // Ikkala metod ham mos keladi:
        //   - show<T>(T a) → T = int
        //   - show(int a) → aniq mos keladi
        // Lekin: ANIQ METOD (Versiya 2) ustunlik qiladi!
        show(123);
        Console.WriteLine();

        // 3. show<int>('A') → aniq ko'rsatildi: T = int, lekin argument 'A' (char)
        // 'A' char → int ga avtomatik o'tkaziladi (ASCII kodi: 65)
        // Shu sababli: T = int, a = 65
        // Faqat Versiya 1 ishlaydi, chunki boshqasi int emas
        show<int>('A');
        Console.WriteLine();

        // 4. show<int>(123) → aniq ko'rsatildi: T = int
        // Versiya 1 ishlaydi, chunki <> bilan chaqirilganda generic versiya majburiy ishlaydi
        // Lekin: argument int, shu sababli Versiya 2 emas, balki Versiya 1 ishlaydi!
        show<int>(123);
        Console.WriteLine();

        // 5. show('B', "Bravo") → char va string
        // Hech qaysi aniq (int) emas → Versiya 3 ishlaydi (T=char, U=string)
        show('B', "Bravo");
        Console.WriteLine();

        // 6. show('C', 321) → char va int
        // Ikkita variant mos:
        //   - Versiya 3: T=char, U=int
        //   - Versiya 4: T=char, b=int → aniq int bor!
        // NATIJA: Versiya 4 ishlaydi, chunki ikkinchi parametr aniq int → unda afzalik!
        show('C', 321);
        Console.WriteLine();

        // 7. show<char, int>('C', 321) → aniq ko'rsatildi: T=char, U=int
        // Bu yerda <> ichida ikkita tur: demak, faqat ikki parametrli generic metod ishlaydi
        // Lekin: Versiya 3 da <T,U>, Versiya 4 da <T> → shu sababli Versiya 3 tanlanadi
        show<char, int>('C', 321);
        // Agar show<T>(T a, int b) ni chaqirmoqchi bo'lsak, show<T,int>(...) deb yozish kerak
    }
}