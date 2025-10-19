using System;

// Delegat turi: bir dona double qabul qiladi, double natija qaytaradi
delegate double Powers(double x);

class MoreAnonymAsResultDemo
{
    // Metod: int qabul qiladi (daraja n) va Powers turidagi delegatni qaytaradi
    static Powers maker(int n)
    {
        Powers meth;

        // Anonim metod: double x qabul qiladi va x^n (x ning n-darajasi) ni hisoblaydi
        meth = delegate (double x)
        {
            double s = 1;
            for (int i = 1; i <= n; i++)
            {
                s *= x; // x * x * x * ... (n marta)
            }
            return s;
        };

        return meth; // Anonim metodni delegat orqali qaytaradi
    }

    static void Main()
    {
        // 1. Kvadrat hisoblovchi delegat (n=2)
        Powers sqr = maker(2);

        // 2. Kub hisoblovchi delegat (n=3)
        Powers cube = maker(3);

        // 3. Har bir i uchun: i^2, i^3, va i^4 ni chiqaradi
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine(
                "{0,2}:{1,5}{2,5}{3,5}",
                i,           // son
                sqr(i),      // i^2
                cube(i),     // i^3
                maker(4)(i)  // i^4 — to‘g‘ridan-to‘g‘ri qaytgan delegatni chaqiryapti
            );
        }
    }
}
