// System nomlar fazosini ulash: Console, string, int, char, bool kabi turlar uchun kerak
using System;

// UMUMIY KLAS: Alpha<X>
// Bitta umumiy maydon (code) saqlaydi, uning turi X bo'ladi
class Alpha<X>
{
    // 'code' — X turidagi umumiy maydon
    public X code;

    // Konstruktor: yangi obyekt yaratilganda X turidagi qiymat qabul qiladi
    public Alpha(X a)
    {
        code = a;
    }

    // Metod: maydonning turini hamda qiymatini chop etadi
    public void show()
    {
        // typeof(X).Name — X ning haqiqiy turini matn sifatida chiqaradi (masalan: "Int32", "String")
        Console.WriteLine("Tur maydoni {0} : {1}", typeof(X).Name, code);
    }
}

// UMUMIY KLAS: Betha<X, Y>
// Ikki xil turdagi maydonlarga ega: first (X), second (Y)
class Betha<X, Y>
{
    // Birinchi maydon — X turida
    public X first;

    // Ikkinchi maydon — Y turida
    public Y second;

    // Konstruktor: ikkala turdagi argumentni qabul qiladi
    public Betha(X a, Y b)
    {
        first = a;
        second = b;
    }

    // Metod: ikkala maydonni ham chop etadi
    public void show()
    {
        Console.WriteLine("Birinchi tur maydoni {0} : {1}", typeof(X).Name, first);
        Console.WriteLine("Ikkinchi tur maydoni {0} : {1}", typeof(Y).Name, second);
        Console.WriteLine(); // Bo'sh qator ajratish uchun
    }
}

// Asosiy dastur klassi
class GenClassDemo
{
    static void Main()
    {
        // Alpha<int> — int turidagi maydonga ega obyekt
        Alpha<int> A = new Alpha<int>(123);
        // A.code = 123

        // Alpha<string> — string turidagi maydonga ega obyekt
        Alpha<string> B = new Alpha<string>("B obyekti");
        // B.code = "B obyekti"

        // Alpha<char> — char turidagi maydonga ega obyekt
        Alpha<char> C = new Alpha<char>('C');
        // C.code = 'C'

        // Har birining holatini ko'rsatamiz
        A.show(); // Chiqish: Tur maydoni Int32 : 123
        B.show(); // Chiqish: Tur maydoni String : B obyekti
        C.show(); // Chiqish: Tur maydoni Char : C

        Console.WriteLine(); // Bo'sh qator

        // Betha<int, char> — birinchi int, ikkinchi char
        Betha<int, char> objA = new Betha<int, char>(123, 'A');
        // objA.first = 123, objA.second = 'A'

        // Betha<string, bool> — birinchi string, ikkinchi bool
        Betha<string, bool> objB = new Betha<string, bool>("objB", true);
        // objB.first = "objB", objB.second = true

        // Betha<char, char> — ikkalasi ham char
        Betha<char, char> objC = new Betha<char, char>('B', 'C');
        // objC.first = 'B', objC.second = 'C'

        // Natijalarni chiqaramiz
        objA.show();
        // Chiqish:
        // Birinchi tur maydoni Int32 : 123
        // Ikkinchi tur maydoni Char : A

        objB.show();
        // Chiqish:
        // Birinchi tur maydoni String : objB
        // Ikkinchi tur maydoni Boolean : True

        objC.show();
        // Chiqish:
        // Birinchi tur maydoni Char : B
        // Ikkinchi tur maydoni Char : C
    }
}