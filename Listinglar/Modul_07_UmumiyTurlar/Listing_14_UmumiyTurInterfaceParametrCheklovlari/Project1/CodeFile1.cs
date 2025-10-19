// System nomlar fazosini ulash: Console, string kabi turlar uchun kerak
using System;

// UMUMIY INTERFEYS: MyInterface<T>
// Faqat value typelar (struct) uchun!
interface MyInterface<T> where T : struct
{
    void show();
}
// ✅ CHEKLOV: T faqat qiymat turiga (value type) ega bo'lishi kerak
// ❌ T = string, object, User — ishlamaydi

// UMUMIY KLAS: MyClass<T> 
// Interfeysni amalga oshiradi, lekin shart — T struct bo'lishi kerak
class MyClass<T> : MyInterface<T> where T : struct
{
    // T turidagi maydon
    public T val;

    // Konstruktor: qiymat qabul qiladi
    public MyClass(T v)
    {
        val = v;
    }

    // Interfeys metodini amalga oshirish
    public void show()
    {
        Console.WriteLine("Tur {0}: qiymat {1}", typeof(T).Name, val);
    }
}
// Eslatma: where T : struct — ikki tomonlama talab

// Asosiy dastur klassi
class GenInterfaceRestDemo
{
    static void Main()
    {
        // 1. int — bu struct → ruxsat etilgan
        MyClass<int> A = new MyClass<int>(100);
        A.show(); // Chiqish: Tur Int32: qiymat 100

        // 2. char — bu ham struct → ruxsat etilgan
        MyClass<char> B = new MyClass<char>('B');
        B.show(); // Chiqish: Tur Char: qiymat B

        // 3. DIQQAT! Quyidagilar MUMKIN EMAS:
        // MyClass<string> C = new MyClass<string>("text");   // ❌ XATO: string class
        // MyClass<object> D = new MyClass<object>(null);     // ❌ XATO: object class
        // MyClass<User> E = new MyClass<User>(new User());   // ❌ XATO: User class
    }
}