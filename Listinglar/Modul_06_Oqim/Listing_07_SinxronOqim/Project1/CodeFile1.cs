using System;
using System.Threading;

// Umumiy resurs sifatida foydalaniladigan klass
class MyClass
{
    // Oqimlar o'rtasida ulashuvchi o'zgaruvchi
    public int state = 0;
}
class LockDemo
{
    // Oqimda bajariladigan metod
    static void run(bool type, MyClass obj)
    {
        int val;      // Vaqtinchalik qiymat saqlash uchun
        int i = 1;    // Takrorlanish sanagichi (5 marta takrorlaydi)
        Random rnd = new Random(); // Tasodifiy vaqtni yaratish uchun

        // 5 marta takrorlash
        while (i <= 5)
        {
            // Muhim: faqat bitta oqim bir vaqtda kirishi mumkin
            lock (obj) // 'obj' obyekti bloklandi
            {
                // 1. Joriy holatni o'qiymiz
                val = obj.state;
                Console.WriteLine("{0,4}: o'qilgan qiymat {1,2}",
                    Thread.CurrentThread.Name, val);

                // 2. Tasodifiy kutish (1–3 sekund) — jarayon "sekin" bo'lishi uchun
                Thread.Sleep(rnd.Next(1000, 3001));

                // 3. Qiymatni oshirish yoki kamaytirish
                if (type)
                    val++;   // Agar true bo'lsa: increment (+1)
                else
                    val--;   // Aks holda: decrement (-1)

                // 4. Yangi qiymatni chop etish
                Console.WriteLine("{0,4}: yangi qiymat {1,2}",
                    Thread.CurrentThread.Name, val);

                // ⚠️ MUHIM: E'tibor bering — obj.state hali yangilanmagan!
                // val o'zgargan, lekin obj.state = val; qilmagan!

                i++; // Sanagichni oshirish
            }
            // 'lock' blok tugadi → boshqa oqim kirishi mumkin
        }
    }    // Asosiy dastur
    static void Main()
    {
        // Umumiy obyekt yaratildi — ikkala oqim foydalanadi
        MyClass obj = new MyClass();

        // Birinchi oqim: qiymatni oshiradi (true uzatilgan)
        Thread up = new Thread(() => run(true, obj));
        up.Name = "Up"; // Oqimga nom berildi

        // Ikkinchi oqim: qiymatni kamaytiradi (false uzatilgan)
        Thread down = new Thread(() => run(false, obj));
        down.Name = "Down"; // Oqimga nom berildi

        // Ikkala oqim ishga tushirildi
        up.Start();
        down.Start();
    }
}