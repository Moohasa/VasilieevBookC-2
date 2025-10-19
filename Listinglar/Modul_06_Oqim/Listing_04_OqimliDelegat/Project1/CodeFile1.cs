using System;
using System.Threading;

// Har bir obyekt alohida matn va vaqtga ega
class MyClass
{
    private string text;  // Oqim nomi (masalan: "A obyekti")
    private int time;     // Har bir takrorlash orasidagi kutish vaqti (ms)

    // Konstruktor: qiymatlarni o'rnatish
    public MyClass(string t, int n)
    {
        text = t;
        time = n;
    }

    // Bu metod oqimda bajariladi
    public void show()
    {
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine(text + "\t" + i);
            Thread.Sleep(time); // 'time' millisoniya davomida kutish
        }
    }
}

// Asosiy dastur klassi
class ThreadStartDemo
{
    // Mustaqil statik metod (parametr sifatida matn va vaqt oladi)
    static void run(string txt, int time)
    {
        for (int i = 1; i <= 5; i++)
        {
            Console.WriteLine(txt + "\t" + i);
            Thread.Sleep(time);
        }
    }

    // Dasturning kirish nuqtasi
    static void Main()
    {
        Console.WriteLine("Asosiy oqim boshlandi");

        // Ikki ta MyClass obyekti yaratildi
        MyClass A = new MyClass("A obyekti", 1000); // Har 1 sekunda
        MyClass B = new MyClass("B obyekti", 1500); // Har 1.5 sekunda

        // 1. ThreadStart delegati yaratildi, unga A.show berildi
        ThreadStart ts = A.show;

        // 2. B.show ham shu delegatga qo'shildi
        ts += B.show;

        // Endi 'ts' A.show va B.show ni ketma-ket bajaradi
        Thread first = new Thread(ts);

        // 3. Lambda orqali yangi oqim yaratildi
        Thread second = new Thread(() =>
        {
            run("Metod Alpha", 1200); // 1.2 sekund
            run("Metod Bravo", 800);  // 0.8 sekund
        });

        // Ikkala oqim ishga tushirildi
        first.Start();
        second.Start();

        // Asosiy oqim ularning ikkalasi tugaguncha kutadi
        if (first.IsAlive)
            first.Join();
        if (second.IsAlive)
            second.Join();

        // Faqat barcha ish tugagach bu xabar chiqadi
        Console.WriteLine("Asosiy oqim yakunlandi...");
    }
}