// System nomlar fazosini ulash: Console, string, int, char kabi turlar uchun kerak
using System;

// UMUMIY STRUKTURA: MyStruct<X, Y>
// Ikki xil turdagi ma'lumotni saqlash uchun
struct MyStruct<X, Y>
{
    // Birinchi maydon — X turida
    public X first;

    // Ikkinchi maydon — Y turida
    public Y second;

    // Konstruktor: ikkala turdagi qiymatni qabul qiladi
    public MyStruct(X a, Y b)
    {
        first = a;
        second = b;
    }

    // Metod: maydonlarni chop etadi
    public void show()
    {
        Console.WriteLine("Birinchi maydon: {0}", first);
        Console.WriteLine("Ikkinchi maydon: {0}", second);
    }
}

// Asosiy dastur klassi
class GenStructDemo
{
    static void Main()
    {
        // 1. Ob'ekt yaratish, lekin 'new' ishlatilmagan
        MyStruct<string, int> A;
        // Shunday qilib, A hali qiymat olmagan (uninitialized)

        // Maydonlarga alohida qiymat beramiz
        A.first = "MyStruct";
        A.second = 100;

        // Endi metodni chaqiramiz
        A.show();
        // Chiqish:
        // Birinchi maydon: MyStruct
        // Ikkinchi maydon: 100

        // 2. Boshqa obyekt — konstruktor orqali yaratildi
        MyStruct<char, int> B = new MyStruct<char, int>('B', 200);
        // B.first = 'B', B.second = 200

        // Ko'rsatamiz
        B.show();
        // Chiqish:
        // Birinchi maydon: B
        // Ikkinchi maydon: 200
    }
}