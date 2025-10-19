using System;
using System.Threading;

class CurrentThreadingDemo
{
    // Umumiy o'zgaruvchi — ikkala oqim ham bu o'zgaruvchiga kiradi
    static int state = 0;

    // Bu metod ikkita oqimda ishlaydi: bittasi increment qiladi, boshqasi decrement
    static void run(bool type)
    {
        // Joriy oqim obyektini olish
        Thread t = Thread.CurrentThread;

        // Oqim nomi bilan xabar chiqarish
        Console.WriteLine("Oqim " + t.Name + " boshlandi..");

        // Cheksiz tsikl
        while (true)
        {
            if (type)
                state++;   // Agar true bo'lsa: state ni oshir
            else
                state--;   // Aks holda: kamaytir

            Thread.Sleep(1000); // Har sekundda bitta amal
        }
    }

    // Asosiy dastur
    static void Main()
    {
        // Joriy (asosiy) oqimni olish
        Thread t = Thread.CurrentThread;

        // Asosiy oqimga nom berish
        t.Name = "Base";

        // Xabar
        Console.WriteLine("Asosiy oqim {0} boshlandi..", t.Name);

        // Boshlang'ich holat
        Console.WriteLine("Boshlang'ich qiymat: {0}", state);

        // Oqim yaratish: 'true' uzatilgani uchun state++ qiladi
        Thread up = new Thread(() => run(true));

        // Oqim yaratish: 'false' uzatilgani uchun state-- qiladi
        Thread down = new Thread(() => run(false));

        // Har bir oqimga nom berish
        up.Name = "Alpha";
        down.Name = "Bravo";

        // Ularning ustuvorligini belgilash
        up.Priority = ThreadPriority.Highest;  // Eng yuqori ustuvorlik
        down.Priority = ThreadPriority.Lowest; // Eng past ustuvorlik

        // Ikkala oqimni ishga tushirish
        up.Start();
        down.Start();

        // 5 soniya kutish (barcha oqimlar ishlaydi)
        Thread.Sleep(5000);

        // Oqimlarni majburan to'xtatish
        up.Abort();
        down.Abort();

        // Yakuniy natija
        Console.WriteLine("Jami qiymatlar: {0}", state);

        // Asosiy oqim yakunlandi
        Console.WriteLine("Asosiy oqim yakunlandi...");
    }
}

/*!!!!!!!!!
 * state ba'zan 0 (agar teng sonli amallar bo'lsa)
Ba'zan -1, -2 (agar down oxirgi bo'lib yozgan bo'lsa)
Yoki 1 (agar up oxirgi bo'lib yozgan bo'lsa) */