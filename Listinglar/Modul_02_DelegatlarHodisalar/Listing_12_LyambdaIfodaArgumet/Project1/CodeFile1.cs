using System;

// 🔹 Delegat: int argument olib, char natija qaytaradi
delegate char MyDelegate(int n);

// 🔹 MyClass klassi — belgilar bilan ishlash uchun xizmat qiladi
class MyClass
{
    public char symbol;         // Belgini saqlovchi maydon (masalan, 'K')
    public MyDelegate get;      // Delegat turi: get() metodi aslida lambda/anonim metodni ushlab turadi

    // 🔹 Konstruktor — dastlabki belgi va metodni oladi
    public MyClass(char s, MyDelegate md)
    {
        symbol = s;
        get = md;
    }

    // 🔹 get delegatini keyinroq almashtirish uchun metod
    public void set(MyDelegate md)
    {
        get = md;
    }
}
// 🔹 Asosiy sinf (main)
class LambdaAsArgDemo
{
    static void Main()
    {
        // 🔸 1. MyClass obyektini yaratamiz: symbol = 'K', get metodiga esa lambda biriktiramiz
        //     n => (char)('A' + n) — bu lambda n argumentiga 'A' ni qo‘shib, natijani char sifatida qaytaradi
        //     Masalan, n = 3 bo‘lsa: 'A' + 3 = 'D'
        MyClass obj = new MyClass('K', n => (char)('A' + n));

        // 🔸 2. get(3) ni chaqiramiz: ('A' + 3) => 'D'
        Console.WriteLine("Belgi: \'{0}\'", obj.get(3));  // Natija: 'D'

        // 🔸 3. get delegatini yangilaymiz: endi yangi lambda metod
        //     n => (char)(obj.symbol + n)  // symbol = 'K' bo‘lsa, 'K' + 3 = 'N'
        obj.set(n => (char)(obj.symbol + n));

        // 🔸 4. Endi yangi get(3) chaqiriladi: 'K' + 3 = 'N'
        Console.WriteLine("Belgi: \'{0}\'", obj.get(3));  // Natija: 'N'
    }
}
