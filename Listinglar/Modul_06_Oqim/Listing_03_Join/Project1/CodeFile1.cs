using System;
using System.Threading;

// Ko'p oqimli dastur: asosiy oqim yordamchi oqim tugaguncha kutadi
class JoinDemo
{
    // Yordamchi oqimda bajariladigan metod
    static void run()
    {
        Console.WriteLine("Yordamchi oqim boshlandi");

        // 1 dan 5 gacha takrorlash
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine("Yordamchi oqim:  " + i);
            Thread.Sleep(2500); // Har qadamda 2.5 soniya kutish
        }

        Console.WriteLine("Yordamchi oqim yakunlandi");
    }

    // Asosiy dastur boshlanishi
    static void Main()
    {
        Console.WriteLine("Asosiy oqim boshlandi");

        // Yangi yordamchi oqim yaratildi, unga 'run' metodi berildi
        Thread t = new Thread(run);

        // Yordamchi oqim ishga tushirildi (boshlandi)
        t.Start();

        // Asosiy oqim ham o'z ishini davom ettiradi: A dan F gacha harflarni chop etadi
        for (char s = 'A'; s <= 'F'; s++)
        {
            Console.WriteLine("Asosiy oqim:  " + s);
            Thread.Sleep(1000); // Har qadamda 1 soniya kutish
        }

        // Endi tekshiramiz: yordamchi oqim hali tugamagan bo'lsa — kutamiz!
        if (t.IsAlive)
            t.Join(); // Agar yordamchi oqim hali ishlayotgan bo'lsa, uning tugashini kut

        // Faqat yordamchi oqim tugagandan keyin bu xabar chiqadi
        Console.WriteLine("Asosiy oqim yakunlandi...");
    }
}

//!!!!!!!!!Har bir Run bosishda natija biroz farq qilishi mutlaqo normal. 