// System nomlar fazosini ulaymiz — Console, string kabi klasslardan foydalanish uchun.
using System;

// MyClass — oddiy klass, bitta int maydonga ega.
class MyClass
{
    // 'code' — butun son saqlovchi maydon
    public int code;

    // Konstruktor: yangi obyekt yaratilganda code qiymatini o'rnatadi
    public MyClass(int n)
    {
        code = n;
    }

    // ToString() ni bekor qilamiz — obyektni string sifatida chiqarganda qanday ko'rinadi?
    public override string ToString()
    {
        return code + "   maydoni";
        // Masalan: new MyClass(10) -> "10   maydoni"
    }

    // IMPLICIT (nozik) konvertatsiya: MyClass -> int
    // Bu degani: MyClass obyektini to'g'ridan-to'g'ri int ga aylantirsa bo'ladi
    // Misol: int x = obj;  (obj MyClass turiga tegishli bo'lsa ham)
    public static implicit operator int(MyClass obj)
    {
        return obj.code; // faqat code qiymatini qaytaramiz
    }

    // YANA NOZIK KONVERTATSIYA: int -> MyClass
    // Endi int sonni to'g'ridan-to'g'ri MyClass obyektiga aylantirish mumkin
    // Misol: MyClass obj = 5; — bu ishlaydi!
    public static implicit operator MyClass(int n)
    {
        return new MyClass(n);
    }
}
// XULOSA: MyClass - int bilan to'la mos, ikki tomonlama avtomatik o'tish mavjud

// Boshqa klass — umumiy metodni sinab ko'rish uchun
class GenStaticMethDemo
{
    // UMUMIY (GENERIC) METOD: T — tur parametri
    // Har qanday tur uchun ishlaydi
    static void show<T>(T arg)
    {
        // typeof(T).Name — T ning haqiqiy turini matn sifatida chiqaradi
        Console.WriteLine("Umumiy parametr:  {0}", typeof(T).Name);

        // arg — argumentning o'zi. ToString() chaqriladi
        Console.WriteLine("Qiymat Argumentlar:  {0}", arg);

        // Ajratuvchi chiziq
        Console.WriteLine("__________________________");
    }

    // Dastur boshlanishi
    static void Main()
    {
        // 1. T = int (avtomatik aniqlanadi)
        show(100);

        // 2. T = int (aniq ko'rsatildi)
        show<int>(200);

        // 3. T = double (aniq ko'rsatildi)
        show<double>(300);

        // 4. T = MyClass (aniq ko'rsatildi)
        // Lekin! 400 — int, lekin MyClass ga aylantirish kerak
        // Biz MyClass da int -> MyClass uchun implicit operator bor
        // Shu sababli: 400 avtomatik ravishda MyClass(400) ga aylanadi
        show<MyClass>(400);

        // 5. char — belgi
        show('A'); // T = char (avtomatik aniqlanadi)

        // 6. yana char, lekin aniq ko'rsatildi
        show<char>('B');

        // 7. string — satr
        show("Alpha"); // T = string

        // 8. MyClass obyekti yaratamiz
        MyClass obj = new MyClass(500);

        // 9. obyektni to'g'ridan-to'g'ri uzatamiz
        // T = MyClass (avtomatik aniqlanadi)
        show(obj);

        // 10. DIQQAT! Bu qiziq joy:
        // show<int>(obj); 
        // Bu yerda: T = int, lekin argument — MyClass tipidagi obj
        // Lekin biz MyClass -> int uchun implicit operator yozdik!
        // Shu sababli: obj avtomatik ravishda int (obj.code) ga aylanadi
        // Natijada: show<int>(500) qilib chaqirilganiga teng
        show<int>(obj);
    }
}

/*Umumiy parametr:  Int32
Qiymat Argumentlar:  100
__________________________
Umumiy parametr:  Int32
Qiymat Argumentlar:  200
__________________________
Umumiy parametr:  Double
Qiymat Argumentlar:  300
__________________________
Umumiy parametr:  MyClass
Qiymat Argumentlar:  400   maydoni
__________________________
Umumiy parametr:  Char
Qiymat Argumentlar:  A
__________________________
Umumiy parametr:  Char
Qiymat Argumentlar:  B
__________________________
Umumiy parametr:  String
Qiymat Argumentlar:  Alpha
__________________________
Umumiy parametr:  MyClass
Qiymat Argumentlar:  500   maydoni
__________________________
Umumiy parametr:  Int32
Qiymat Argumentlar:  500
__________________________*/