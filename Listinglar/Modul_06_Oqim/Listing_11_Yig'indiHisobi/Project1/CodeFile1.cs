using System;
using System.Threading;

class SumCalcDemo
{
    static void Main()
    {
        double s = 0; // Yig'indi saqlash uchun o'zgaruvchi

        Console.WriteLine("Hisoblangan Yig'indi");
        Console.WriteLine("Tekshiruv qiymat: {0}", 2 * Math.E); // Taxminiy natija: ~5.436...

        // Yangi oqim yaratildi: cheksiz qatorni hisoblaydi
        Thread Calc = new Thread(() =>
        {
            int n = 1;
            double q = 1;

            do
            {
                s += q;           // Joriy hadni yig'indiga qo'shish
                n++;              // Had raqamini oshirish
                q = n * n;        // q = n²
                for (int i = 1; i <= n; i++)
                {
                    q /= i;       // q ni 1 dan n gacha bo'lgan sonlarga ketma-ket bo'lish
                }
                Thread.Sleep(100); // 100ms kutish
            } while (true); // Cheksiz davom etadi
        });

        Calc.Start();           // Oqim ishga tushirildi
        Thread.Sleep(1000);     // Asosiy oqim 1 soniya kutadi
        Calc.Abort();           // Hisoblashni majburan to'xtatish
        Console.WriteLine("Hisoblangan qiymat: {0}", s); // Natijani chiqarish
    }
}