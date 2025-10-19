using System;

// Abstrakt bazaviy klass — undan obyekt yasab bo‘lmaydi
abstract class Base
{
    // Himoyalangan (protected) o‘zgaruvchi — faqat voris klasslar foydalanadi
    protected int num;

    // Konstruktor — obyekt yaratilganda ishga tushadi
    public Base(int n)
    {
        // Konstruktor ichida abstrakt metod chaqirilmoqda
        // Diqqat: bu juda ehtiyotkorlik bilan bajarilishi kerak
        set(n);
    }

    // Abstrakt metod — voris klassda to‘ldirilishi shart
    public abstract void set(int n);  // konstruktor bu metodni chaqiradi
    public abstract void show();      // ekranga chiqarish metodi
    public abstract int get();        // hisoblangan qiymatni qaytaradi
}

// Alpha klassi — Base klassidan meros oladi
class Alpha : Base
{
    // O‘ziga xos o‘zgaruvchi
    protected int val;

    // Konstruktor — bazaviy klassga qiymat uzatadi
    public Alpha(int n) : base(n)
    {
        // Konstruktor oxirida show() chaqiriladi
        show();
    }

    // show() — qiymatlarni chiqaradi
    public override void show()
    {
        Console.WriteLine("Alpha: {0}, {1} va {2} ", num, val, get());
    }

    // set() — num va val qiymatini hisoblab oladi
    public override void set(int n)
    {
        num = n;           // asosiy qiymatni o‘zlashtirish
        val = n % 10;      // oxirgi raqamni ajratib olish
    }

    // get() — num ni 10 ga bo‘lib, butun qismini qaytaradi
    public override int get()
    {
        return num / 10;
    }
}

// Beta klassi — yana bir voris klass
class Beta : Base
{
    protected int val;

    public Beta(int n) : base(n)
    {
        show(); // obyekt yaratilganda avtomatik chaqiriladi
    }

    public override void show()
    {
        Console.WriteLine("Beta klassi: {0}, {1} va {2} ", num, val, get());
    }

    public override void set(int n)
    {
        num = n;
        val = n % 100; // oxirgi 2 raqam ajratib olinadi
    }

    public override int get()
    {
        return num / 100; // 100 ga bo‘lingan butun qismi qaytadi
    }
}

// Asosiy sinf — dastur shu yerda boshlanadi
class AbstractDemo
{
    static void Main()
    {
        Base obj; // Abstrakt turdagi o‘zgaruvchi (polimorfizmga tayyor)

        // Alpha obyektini yaratish:
        // 1) Base konstruktori chaqiriladi -> set(123) -> num = 123, val = 3
        // 2) Alpha konstruktori show() chaqiradi: 123, 3, 12
        Alpha A = new Alpha(123); // chiqadi: Alpha: 123, 3 va 12

        // Beta obyektini yaratish:
        // 1) Base konstruktori chaqiriladi -> set(321) -> num = 321, val = 21
        // 2) Beta konstruktori show() chaqiradi: 321, 21, 3
        Beta B = new Beta(321);   // chiqadi: Beta klassi: 321, 21 va 3

        // obj Alpha obyektiga tenglashtirildi — polimorfizm
        obj = A;
        Console.WriteLine("obj = A ning bajarilishi keyin");

        // set(456): num = 456, val = 6 (val = 456 % 10)
        // get = 456 / 10 = 45
        obj.set(456);
        obj.show(); // chiqadi: Alpha: 456, 6 va 45

        // obj endi Beta obyektiga tenglashtirildi
        obj = B;
        Console.WriteLine("obj = B ning bajarilishidan so'ng");

        // set(654): num = 654, val = 54 (val = 654 % 100)
        // get = 654 / 100 = 6
        obj.set(654);
        obj.show(); // chiqadi: Beta klassi: 654, 54 va 6
    }
}
/*
 * Garchi abstrakt klass asosida obyekt yaratib bo‘lmasa ham,
 * unga konstruktor yozish mumkin.
Bu konstruktor, voris klassning obyekti yaratilganda chaqiriladi,
chunki bu holatda dastlab bazaviy klassning konstruktori ishga tushadi.

Bizning misolimizda, Base klassining konstruktorida set() nomli 
abstrakt metod chaqirilgan. Bu metodning o‘zi Base klassda hali 
yozilmagan (tanasi yo‘q).
Ammo bu hech qanday muammo tug‘dirmaydi, chunki bazaviy klass konstruktori 
ishlayotganda, bu obyekt aslida voris klassga tegishli bo‘ladi, va unda 
set() metodi allaqachon yozilgan bo‘ladi.

Oddiy qilib aytganda: set() metodi chaqirilayotgan paytda — u allaqachon
voris klassda mavjud bo‘ladi.
 
 */