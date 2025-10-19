using System;
using System.Threading;

// Har bir oqimda ishlaydigan klass
class MyClass
{
    private int count;     // Necha marta takrorlanish kerakligi
    private int time;      // Har bir takrorlash orasidagi kutish vaqti (millisoniya)
    private string text;   // Oqimni aniqlash uchun matn (masalan: "A oqimi")

    // Bu metod oqim tomonidan bajariladi
    public void show()
    {
        Console.WriteLine(text + ": Boshlandi...");

        // 'count' marta takrorlash
        for (int i = 1; i <= count; i++)
        {
            Console.WriteLine(text + "--->>" + i);
            Thread.Sleep(time); // 'time' millisoniya davomida kutish
        }

        Console.WriteLine(text + ": Yakunlandi...");
    }

    // Konstruktor: obyekt yaratilganda qiymatlarni o'rnatish
    public MyClass(int n, int v, string t)
    {
        count = n;       // takrorlanishlar soni
        time = v;        // har bir qadamda necha ms kutish
        text = t;        // oqim nomi
    }
}

// Asosiy dastur
class ManyThreadsDemo
{
    static void Main()
    {
        Console.WriteLine("Bosh oqim: Boshlandi...");

        // Uchta turli sozlamaga ega MyClass obyektlari yaratildi
        MyClass A = new MyClass(5, 2000, "A oqimi");
        MyClass B = new MyClass(6, 1200, "B oqimi");
        MyClass C = new MyClass(8, 1000, "C oqimi");

        // Har bir obyekt uchun alohida oqim yaratildi
        Thread thrA = new Thread(A.show); // A.show metodi yangi oqimda ishlaydi
        Thread thrB = new Thread(B.show); // B.show metodi yangi oqimda ishlaydi
        Thread thrC = new Thread(C.show); // C.show metodi yangi oqimda ishlaydi

        // Oqimlarni ishga tushirish
        thrA.Start(); // A oqimi boshlandi
        thrB.Start(); // B oqimi boshlandi
        thrC.Start(); // C oqimi boshlandi

        // Asosiy oqim bu yerda davom etadi
        Console.WriteLine("Bosh oqim yakunlandi...");
    }
}
/*!!!!!!!!!!!
 * Har bir Run bosishda natija biroz farq qilishi mutlaqo normal. 
 * Chunki:

Operatsion tizim oqimlarga resurs (CPU vaqti) ni tasodifiy tarzda 
taqsimlaydi
Tarmoq, antivirus, fon jarayonlar ham ta'sir qiladi
Shuning uchun natija deterministik emas (oldindan aniq bashorat qilib 
bo'lmaydi)
*/