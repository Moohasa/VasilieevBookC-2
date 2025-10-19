using System;

// "Powers" nomli delegat e'lon qilinyapti.
// Bu delegat double tipidagi argument qabul qiladi va double qiymat qaytaradi.
delegate double Powers(double x);

class MoreLambdaAsResultDemo
{
    // Bu metod n sonini argument qilib oladi va double x → double natija bo‘lgan lambda funksiyani qaytaradi.
    static Powers maker(int n)
    {
        Powers meth;

        // Lambda ifoda e'lon qilinyapti: u x ni (n+1) marta o‘ziga ko‘paytiradi.
        // Ya'ni x^(n+1)
        meth = x =>
        {
            double s = 1;

            // 0 dan n gacha (ya'ni n+1 marta) x ni ko‘paytiramiz
            for (int i = 0; i <= n; i++)
            {
                s *= x;
            }

            // Natijani qaytaramiz
            return s;
        };

        // Hosil bo‘lgan lambda funksiyani qaytaramiz
        return meth;
    }

    // Dasturning kirish nuqtasi
    static void Main()
    {
        // maker(2) → x^3 bo‘lgan lambda funksiyani yaratadi
        Powers sqr = maker(2);

        // maker(3) → x^4 bo‘lgan lambda funksiyani yaratadi
        Powers cube = maker(3);

        // 1 dan 9 gacha bo‘lgan sonlar uchun ularning kvadrat, kub va 4-darajasi (x^5) ni chiqaramiz
        for (int i = 1; i <= 9; i++)
        {
            // Format: {0,2} — 2 katak joy; {1,5}, {2,5}, {3,5} — har biri 5 katak joy egallaydi
            Console.WriteLine("{0,2}:{1,5} {2,5}  {3,5}",
                i,             // {0} — sonning o‘zi
                sqr(i),        // {1} — i^3 (sqr funksiyasi orqali)
                cube(i),       // {2} — i^4 (cube funksiyasi orqali)
                maker(4)(i));  // {3} — i^5 (inline tarzda chaqirilgan)
        }
    }
}
