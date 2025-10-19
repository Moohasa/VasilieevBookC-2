// System nomlar fazosini ulash: Console, string kabi turlar uchun kerak
using System;

// Ota-klass: Alpha
class Alpha
{
    // 'code' — himoyalangan butun son maydoni
    protected int code;

    // Konstruktor: yangi obyekt yaratilganda qiymat belgilanadi
    public Alpha(int n)
    {
        code = n;
    }

    // Virtual metod: voris klassda bekor qilinishi mumkin
    public virtual void show()
    {
        Console.WriteLine("Alpha klassi:  " + code);
    }
}

// Voris klass: Betha → Alpha dan meros oladi
class Betha : Alpha
{
    // Konstruktor: ota-klass konstruktoriga qiymat uzatadi
    public Betha(int n) : base(n) { }

    // Metodni bekor qilish: o'z xatti-harakati
    public override void show()
    {
        Console.WriteLine("Betha klassi:  " + code);
    }
}

// Ikkinchi darajadagi voris: Charlie → Betha → Alpha
class Charlie : Betha
{
    // Konstruktor: ota-klass (Betha) konstruktoriga uzatadi
    public Charlie(int n) : base(n) { }

    // Yana bekor qilish: o'z xatti-harakati
    public override void show()
    {
        Console.WriteLine("Charlie klassi:  " + code);
    }
}

// UMUMIY KLAS: MyClass<T>
// Lekin: faqat Alpha yoki uning vorislari uchun!
class MyClass<T> where T : Alpha
{
    // Obyektni saqlash uchun maydon
    public Alpha obj;

    // Konstruktor: T turidagi obyekt qabul qiladi
    public MyClass(T t)
    {
        obj = t;           // Polimorfizm: T → Alpha sifatida saqlanadi
        obj.show();        // Haqiqiy klassning show() metodi chaqiriladi
    }
}
// ✅ CHEKLOV: where T : Alpha
// Bu degani:
// - T faqat Alpha klassi yoki uning vorisi (Betha, Charlie) bo'lishi mumkin
// - T = int, string, DateTime — ❌ XATO

// Asosiy dastur klassi
class GenRestDemo
{
    static void Main()
    {
        // Alpha klassidan obyekt
        Alpha A = new Alpha(100);

        // Betha klassidan obyekt
        Betha B = new Betha(200);

        // Charlie klassidan obyekt
        Charlie C = new Charlie(300);

        // --- Umumiy klasslarni yaratamiz ---

        // 1. T = Alpha
        MyClass<Alpha> objA = new MyClass<Alpha>(A);
        // Chiqish: Alpha klassi:  100

        // 2. T = Betha
        MyClass<Betha> objB = new MyClass<Betha>(B);
        // Chiqish: Betha klassi:  200

        // 3. T = Charlie
        MyClass<Charlie> objC = new MyClass<Charlie>(C);
        // Chiqish: Charlie klassi:  300

        // 4. Diqqat! T = Alpha, lekin argument Charlie obyekti
        MyClass<Alpha> objD = new MyClass<Alpha>(C);
        // Chiqish: Charlie klassi:  300
        // Nima uchun? Chunki obj Charlie, shu sababli uning show() chaqiriladi
    }
}
