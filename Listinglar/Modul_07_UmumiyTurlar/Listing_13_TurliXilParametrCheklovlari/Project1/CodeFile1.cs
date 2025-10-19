// System nomlar fazosini ulash: Console, string, int kabi turlar uchun kerak
using System;

// ODDIY KLAS: Alpha
class Alpha
{
    // 'code' — butun son maydoni
    public int code;

    // ToString() ni bekor qilamiz — obyekt chop etilganda qanday ko'rinadi?
    public override string ToString()
    {
        return "Alpha:  " + code;
    }
}
// Eslatma: default public konstruktor avtomatik mavjud → new Alpha() ishlaydi

// VORIS KLAS: Betha → Alpha dan meros oladi
class Betha : Alpha
{
    // Qo'shimcha maydon: satr
    public string text;

    // ToString() ni ham bekor qilamiz
    public override string ToString()
    {
        return "Betha:  " + code + " va " + text;
    }
}
// Eslatma: Betha ham new() bilan yaratilishi mumkin, chunki public Betha() mavjud

// UMUMIY KLAS: MyClass<X, Y> — ikkita tur parametri
// Lekin: har biri uchun alohida cheklov!
class MyClass<X, Y>
    where X : class, new()   // X faqat klass bo'lsin va new() konstruktoriga ega bo'lsin
    where Y : new()          // Y faqat new() konstruktoriga ega bo'lsin (struct ham bo'lishi mumkin)
{
    // Ikki xil maydon: X va Y turida
    public X first;
    public Y second;

    // Konstruktor: ikkala maydonni yangi obyektlar bilan to'ldiradi
    public MyClass()
    {
        first = new X();   // Faqat new() bo'lsa ishlaydi
        second = new Y();  // Faqat new() bo'lsa ishlaydi
    }

    // ToString() ni ham o'zgartiramiz
    public override string ToString()
    {
        return "MyClass->|" + first + "|" + second + "|";
    }
}
// ✅ CHEKLOVLAR:
// - X: faqat reference type (class) va new() bilan yaratiladigan
// - Y: faqat new() bilan yaratiladigan (value type ham bo'lishi mumkin)

// Asosiy dastur klassi
class MultiGenRestDemo
{
    static void Main()
    {
        // MyClass<Alpha, Betha> yaratamiz
        MyClass<Alpha, Betha> obj = new MyClass<Alpha, Betha>();
        // Konstruktor ichida:
        //   first = new Alpha();   → obj.first
        //   second = new Betha();  → obj.second

        // Endi maydonlarni to'ldiramiz
        obj.first.code = 100;         // Alpha ning code maydoni
        obj.second.code = 200;        // Betha ham Alpha dan meros olgan → code bor
        obj.second.text = "matn";     // Betha ning o'ziga xos maydoni

        // Ko'rsatamiz: ToString() chaqiriladi
        Console.WriteLine(obj);
    }
}