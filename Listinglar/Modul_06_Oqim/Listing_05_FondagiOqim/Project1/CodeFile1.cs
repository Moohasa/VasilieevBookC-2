using System;
using System.Threading;

// Fon oqimlari namoyishi
class BackgroundDemo
{
    // Yordamchi oqimda bajariladigan metod
    static void run()
    {
        Console.WriteLine("Yordamchi oqim boshlandi");

        int i = 1;
        // Cheksiz tsikl — bu oqim hech qachon o'zi to'xtamaydi
        while (true)
        {
            Console.WriteLine("Yordamchi oqim:  " + i);
            i++;
            Thread.Sleep(2100); // Har 2.1 soniyada yangi raqam
        }

        // E'tibor bering: bu satr hech qachon ishlamaydi
        Console.WriteLine("Yordamchi oqim yakunlandi");
    }

    // Asosiy dastur
    static void Main()
    {
        Console.WriteLine("Asosiy oqim boshlandi");

        // Yangi oqim yaratildi, unga 'run' metodi berildi
        Thread T = new Thread(run);

        // Oqim fon oqimi sifatida belgilandi
        T.IsBackground = true;

        // Oqim ishga tushirildi
        T.Start();

        // Asosiy oqim A dan F gacha harflarni chop etadi
        for (char s = 'A'; s <= 'F'; s++)
        {
            Console.WriteLine("Asosiy oqim:  " + s);
            Thread.Sleep(1000); // Har 1 soniyada
        }

        // Asosiy oqim tugadi
        Console.WriteLine("Asosiy oqim yakunlandi...");
    }
}