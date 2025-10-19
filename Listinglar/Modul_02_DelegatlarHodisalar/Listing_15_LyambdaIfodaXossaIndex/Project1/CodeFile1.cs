using System;

// MyClass klassi — matn (string) bilan ishlash uchun yozilgan
class MyClass
{
    private string txt; // Matnni saqlovchi xususiy o'zgaruvchi

    // Konstruktor: MyClass obyektiga matn uzatilganda, u txt ga yoziladi
    public MyClass(string t)
    {
        txt = t;
    }

    // Indeksator: obyektga indeks orqali murojaat qilish imkonini beradi (obj[2] kabi)
    public char this[int k] => txt[k]; // expression-bodied property: qisqa yozuv shakli

    // Uzunlikni qaytaruvchi property: txt.Length ni qaytaradi
    public int length => txt.Length; // ham lambda-style, ya'ni qisqargan ko'rinish
}

// Asosiy sinf va Main() metod
class MoreLambdaDemo
{
    static void Main()
    {
        // "Alpha" so'zidan tashkil topgan MyClass obyektini yaratamiz
        MyClass obj = new MyClass("Alpha");

        // Har bir belgisini indeks orqali olish va ekranga chiqarish
        for (int i = 0; i < obj.length; i++) // obj.length => 5
        {
            Console.Write("|" + obj[i]); // obj[i] — bu indeksator orqali txt[i]
        }

        Console.WriteLine("|"); // Yakunida | belgisi bilan satrni yopadi
    }
}
