// System nomlar fazosini ulash: Console, string, int kabi turlar uchun kerak
using System;

// ODDIY KLAS: Alpha
class Alpha
{
    // 'code' — butun son maydoni
    public int code;

    // ToString() ni bekor qilamiz — obyektni satr sifatida chiqarganda qanday ko'rinadi?
    public override string ToString()
    {
        return "Alpha: " + code;
    }
}
// Eslatma: public Alpha() {} — default konstruktor avtomatik mavjud

// YANA BIR ODDIY KLAS: Betha
class Betha
{
    // 'text' — satr maydoni
    public string text;

    // toString() ni ham o'zgartiramiz
    public override string ToString()
    {
        return "Betha: " + text;
    }
}
// Eslatma: public Betha() {} — default konstruktor avtomatik mavjud

// UMUMIY KLAS: MyClass<T>
// Lekin: T da bo'sh konstruktor (public T()) mavjud bo'lishi kerak!
class MyClass<T> where T : new()
{
    // T turidagi obyekt saqlash uchun maydon
    public T obj;

    // Konstruktor: yangi T obyekti yaratiladi
    public MyClass()
    {
        obj = new T();  // Faqat new() cheklovi bo'lsa ishlaydi!
    }

    // Metod: obyektni chop etish
    public void show()
    {
        Console.WriteLine(obj);
    }
}
// ✅ CHEKLOV: where T : new()
// Bu degani:
// - T da public bo'sh konstruktor (public T()) mavjud bo'lishi kerak
// - Shunda new T() xavfsiz bajariladi
// - Masalan: new Alpha(), new Betha()

// Asosiy dastur klassi
class MoreGenResDemo
{
    static void Main()
    {
        // 1. MyClass<Alpha> yaratamiz
        MyClass<Alpha> objA = new MyClass<Alpha>();
        // MyClass<T>.ctor() ichida: obj = new Alpha();
        // Shunday qilib: objA.obj — yangi, bo'sh Alpha obyekti

        // Uni maydonini to'ldiramiz
        objA.obj.code = 123;

        // Ko'rsatamiz
        objA.show();  // Chiqish: Alpha: 123

        // 2. MyClass<Betha> yaratamiz
        MyClass<Betha> objB = new MyClass<Betha>();
        // MyClass<T>.ctor() ichida: obj = new Betha();

        // Maydonni to'ldiramiz
        objB.obj.text = "Matn";

        // Ko'rsatamiz
        objB.show();  // Chiqish: Betha: Matn
    }
}