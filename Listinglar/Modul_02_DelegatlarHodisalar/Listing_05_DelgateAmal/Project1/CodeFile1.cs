using System;

// Delegat e'lon qilinmoqda — 1 ta int parametr oladi, int qaytaradi
delegate int Method(int n);

// Asosiy klass — ichida private metodlar bor va ularga indexer orqali kiriladi
class MyClass
{
    private int num;

    // Konstruktor — `num` ni o‘rnatadi
    public MyClass(int n)
    {
        num = n;
    }

    // 1️⃣ Birinchi metod — n + num
    private int first(int n)
    {
        return n + num;
    }

    // 2️⃣ Ikkinchi metod — n - num
    private int second(int n)
    {
        return n - num;
    }

    // 3️⃣ Uchinchi metod — n * num
    private int third(int n)
    {
        return n * num;
    }

    // 🔁 Indexer — k ga qarab tegishli metodni qaytaradi
    // Ya'ni: obj[0] —> first, obj[1] —> second, obj[2] yoki boshqa —> third
    public Method this[int k]
    {
        get
        {
            switch (k)
            {
                case 0:
                    return first;
                case 1:
                    return second;
                default:
                    return third;
            }
        }
    }
}
// Asosiy dastur
class DelegateAsResDemo
{
    static void Main()
    {
        int x = 12;

        // 4 ni argument sifatida uzatamiz → num = 4
        MyClass obj = new MyClass(4);

        // i = 0 → first → 12 + 4 = 16
        // i = 1 → second → 12 - 4 = 8
        // i = 2 → third → 12 * 4 = 48

        for (int i = 0; i <= 2; i++)
        {
            // obj[i] (x) — bu yerda `obj[i]` bu delegat (metod), va unga `x` uzatilmoqda
            Console.WriteLine("obj[{0}]({1}) = {2}", i, x, obj[i](x));
        }
    }
}
/*
 * Siz metodlarni "obyektdagi massiv elementlari" kabi ishlatishingiz
 * mumkin.

Klass o‘zidagi funksiyalarni tashqariga delegate orqali chiqaradi, 
lekin qaysi funksiyani — bu indexer orqali boshqariladi.

Bu usul Strategy Pattern'ga o‘xshaydi, ya’ni: foydalanuvchi turli 
strategiyalarni (funksiyalarni) tanlaydi.


 */