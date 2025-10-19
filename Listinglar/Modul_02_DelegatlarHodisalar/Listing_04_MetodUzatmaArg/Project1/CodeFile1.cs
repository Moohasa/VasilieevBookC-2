using System;

// Delegat e'lon qilinmoqda: int qabul qiladi, int qaytaradi
delegate int MyDelegate(int n);

class DelegateAsArgDemo
{
    // 1️⃣ Toq son formulasi: F(n) = 2n + 1
    static int func(int n)
    {
        return 2 * n + 1;
    }

    // 2️⃣ Juft son formulasi: F(n) = 2n
    static int g(int n)
    {
        return 2 * n;
    }

    // 3️⃣ Kvadrat hisoblash: F(n) = n^2
    static int h(int n)
    {
        return n * n;
    }

    // 🔁 Delegatni parametr sifatida qabul qiluvchi metod
    // F — delegat (metod), a va b — oraliq chegaralari
    static void display(MyDelegate F, int a, int b)
    {
        // Jadval ustunlari sarlavhasi: x va F(x)
        Console.WriteLine("{0, -4}|{1, 4}", "x", "F(x)");
        Console.WriteLine("------------");

        // a dan b gacha bo‘lgan barcha sonlar uchun F(i) ni hisoblaymiz
        for (int i = a; i <= b; i++)
        {
            Console.WriteLine("{0, -4}|{1, 4}", i, F(i));
        }

        Console.WriteLine(); // Bo'sh qator
    }

    static void Main()
    {
        int a = 0, b = 5; // a va b oraliq chegaralar

        // 1️⃣ Toq sonlar formulasi uchun jadval
        Console.WriteLine("Toq sonlar:");
        display(func, a, b); // func delegat sifatida uzatilmoqda

        // 2️⃣ Juft sonlar formulasi uchun jadval
        Console.WriteLine("Juft sonlar:");
        display(g, a, b); // g delegat sifatida uzatilmoqda

        // 3️⃣ Sonlar kvadratlari uchun jadval
        Console.WriteLine("Sonlar kvadratlari:");
        display(h, a, b); // h delegat sifatida uzatilmoqda
    }
}
