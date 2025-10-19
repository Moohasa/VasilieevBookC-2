using System;

// Abstrakt bazaviy klass
abstract class Base
{
    // Himoyalangan matnli maydon (faqat voris klasslar foydalanishi mumkin)
    protected string text;

    // Konstruktor: matn qiymatini tayinlaydi
    public Base(string t)
    {
        text = t;
    }

    // Matn uzunligini qaytaruvchi faqat o‘qiladigan abstrakt xossa
    public abstract int length { get; }

    // Belgilarni indeks orqali olish uchun faqat o‘qiladigan indeksator
    public abstract int this[int k] { get; }

    // Matnni o‘zgartiruvchi abstrakt metod
    public abstract void setText(string t);

    // Matnni ekranga chiqaruvchi abstrakt metod
    public abstract void show();
}

// Abstrakt klassdan meros oluvchi konkret klass
class MyClass : Base
{
    // Konstruktor: bazaviy klass konstruktoriga matn uzatadi
    public MyClass(string t) : base(t) { }

    // Matn uzunligini qaytaruvchi xossa
    public override int length
    {
        get { return text.Length; }
    }

    // Indeksator: matndagi belgining Unicode (int) kodini qaytaradi
    public override int this[int k]
    {
        get { return (int)text[k]; }
    }

    // Matnga yangi qiymat beruvchi metod
    public override void setText(string t)
    {
        text = t;
    }

    // Matnni ekranga chiqaruvchi metod
    public override void show()
    {
        Console.WriteLine(text);
    }
}

// Dastur boshlanishi
class Program
{
    static void Main()
    {
        // MyClass obyektiga matn beriladi
        MyClass obj = new MyClass("Mening Dasturim");

        // Dastlabki matn ko‘rsatiladi
        obj.show();

        // Matn uzunligi chiqariladi
        Console.WriteLine("Matn o'lchami: " + obj.length);

        // Belgining Unicode kodi chiqariladi
        Console.WriteLine("Matndagi {0}-belgining Unicode kodi: {1}", 3, obj[3]);

        // Matn o‘zgartiriladi
        obj.setText("Yangi matn");

        // Yangi matn va uning uzunligi, belgisi ko‘rsatiladi
        obj.show();
        Console.WriteLine("Matn o'lchami: " + obj.length);
        Console.WriteLine("Matndagi {0}-belgining Unicode kodi: {1}", 3, obj[3]);
    }
}
