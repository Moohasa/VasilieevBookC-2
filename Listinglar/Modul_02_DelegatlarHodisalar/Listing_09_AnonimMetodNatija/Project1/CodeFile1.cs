using System;

// Delegat — parametrsiz int qaytaradi
delegate int MyDelegate();

class AnonymAsResultDemo
{
    // Bu metod int n qabul qiladi va MyDelegate qaytaradi
    static MyDelegate calculate(int n)
    {
        int count = 0;

        // Anonim metod qaytaryapti — u 'count' ni o‘zida eslab qoladi (closure!)
        return delegate ()
        {
            count += n;      // count ni n ga oshirib boradi
            return count;    // yangilangan qiymatni qaytaradi
        };
    }

    static void Main()
    {
        // 1-qism: n = 1 bilan chaqirilgan
        MyDelegate next = calculate(1); // endi 'next' bu anonim metod

        // 0 dan 5 gacha: count += 1
        for (int i = 0; i <= 5; i++)
        {
            Console.Write(next() + " "); // Har safar count + 1
        }
        Console.WriteLine();

        // 2-qism: yangi calculate(3) chaqirildi, count yangi bo'ladi
        next = calculate(3);  // Bu yangi "count = 0", har safar count += 3

        for (int i = 0; i <= 5; i++)
        {
            Console.Write(next() + " "); // Har safar count + 3
        }
        Console.WriteLine();
    }
}
