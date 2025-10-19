using System;
using System.Threading;

// Ko'p oqimli dastur: asosiy oqim yordamchi oqimni yaratadi va ular bir vaqtda ishlaydi.
class ThreadDemo
{
    // Bu metod yordamchi oqim tomonidan bajariladi.
    static void run()
    {
        // Yordamchi oqim boshlandi, xabar chiqarilmoqda.
        Console.WriteLine("Yordamchi oqim ishga tushirildi");

        // A dan F gacha bo'lgan harflarni ketma-ket chop etadi (jami 6 marta)
        for (int i = 0; i <= 5; i++)
        {
            // Har bir iteratsiyada 'A' + i orqali belgi hosil qilinadi: A, B, C, D, E, F
            Console.WriteLine("Yordamchi oqim: {0}", (char)('A' + i));

            // Oqim 1 soniya davomida "to'xtatiladi" (ishlashi sekinlatiladi)
            Thread.Sleep(1000);
        }

        // Yordamchi oqim ishini tugatdi, yakunlovchi xabar
        Console.WriteLine("Yordamchi oqim yakunlandi");
    }

    // Asosiy dastur kirish nuqtasi
    static void Main()
    {
        // Asosiy oqim ishga tushayotgani haqida xabar
        Console.WriteLine("Asosiy oqim ishga tushirildi");

        // Yangi yordamchi oqim yaratilmoqda. U 'run' metodini bajaradi.
        Thread mt = new Thread(run);

        // Yordamchi oqim ishga tushirilmoqda (start berildi).
        mt.Start();

        // Asosiy oqim ham o'z ishini davom ettiradi: 1 dan 4 gacha bo'lgan sonlarni chop etadi
        for (int i = 1; i < 5; i++)
        {
            // Asosiy oqimning joriy holati
            Console.WriteLine("Asosiy oqim: " + i);

            // Asosiy oqim 2 soniya davomida kutadi (yordamchi oqimdan ikki marta sekinroq)
            Thread.Sleep(2000);
        }

        // Asosiy oqim ishini tugatdi, yakunlovchi xabar
        Console.WriteLine("Asosiy oqim yakunlandi");
    }
}