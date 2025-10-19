using System;

// 🔹 Delegat: hech qanday argument olmaydi, natijada int qaytaradi
delegate int MyDelegate();

class LambdaAsResultDemo
{
    // 🔹 Metod: int n qabul qiladi, va natijada delegat (ya'ni lambda ifoda) qaytaradi
    static MyDelegate calc(int n)
    {
        int count = 0;  // Har bir chaqirilgan `calc` metodi uchun o‘zgaruvchi

        // 🔹 Lambda ifoda qaytarilmoqda: bu lambda count o‘zgaruvchisini yodda saqlaydi (closure)
        return () =>
        {
            count += n;
            return count;
        };
    }

    static void Main()
    {
        // 🔹 Birinchi chaqiruv: har safar 1 qo‘shib boradi
        MyDelegate next = calc(1);   // count = 0, n = 1, har chaqirilganda count += 1
        for (int i = 0; i <= 5; i++)
        {
            Console.Write(next() + " ");
        }

        Console.WriteLine(); // satrni almashtirish

        // 🔹 Ikkinchi chaqiruv: endi har safar 3 qo‘shib boradi
        next = calc(3);     // yangi calc(), yangi count = 0, n = 3
        for (int i = 0; i <= 5; i++)
        {
            Console.Write(next() + " ");
        }
    }
}
