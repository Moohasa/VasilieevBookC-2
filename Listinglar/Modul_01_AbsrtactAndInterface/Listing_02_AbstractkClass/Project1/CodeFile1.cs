using System;
using System.Diagnostics;

// Bu abstrakt klass - undan obyekt yaratib bo‘lmaydi, lekin undan meros olish mumkin
abstract class Base
{
    // Abstrakt property: matn ko‘rinishidagi qiymatni olish va o‘rnatish uchun
    public abstract string text { get; set; }

    // Abstrakt indeksator: bu obyektni massiv yoki string kabi indeks bilan chaqirishga imkon beradi
    public abstract char this[int i] { get; }

    // Abstrakt property: matn uzunligini qaytaradi
    public abstract int length { get; }
}
class Alpha : Base
{
    private char[] symbs; // Matn alohida belgilar (char) massivida saqlanadi

    // Konstruktor: matnni o‘rnatadi (property orqali)
    public Alpha(string t) : base()
    {
        text = t; // bu `set` bajariladi
    }

    // Property `text`: getter va setter
    public override string text
    {
        get
        {
            // Char[] dan string yasab, qaytaradi
            return new string(symbs);
        }
        set
        {
            // Kiritilgan matnni char[] ga ajratadi
            symbs = value.ToCharArray();
        }
    }

    // Property `length`: belgilar sonini qaytaradi
    public override int length
    {
        get
        {
            return symbs.Length;
        }
    }

    // Indeksator: belgilarning har birini indeks orqali olish
    public override char this[int i]
    {
        get
        {
            return symbs[i];
        }
    }
}
class Beta : Base
{
    private string txt; // Matn string sifatida saqlanadi

    // Konstruktor: matnni bevosita beriladi
    public Beta(string t) : base()
    {
        txt = t;
    }

    // Property `text`: getter va setter
    public override string text
    {
        get
        {
            return txt;
        }
        set
        {
            txt = value;
        }
    }

    // Property `length`: string uzunligi
    public override int length
    {
        get
        {
            return txt.Length;
        }
    }

    // Indeksator: stringdagi belgilarni olish
    public override char this[int i]
    {
        get
        {
            return txt[i];
        }
    }
}
class AbstractPropAndInexDemo
{
    static void Main()
    {
        // Polimorfizm: `Base` turidagi o‘zgaruvchi `Alpha` obyektini ushlab turadi
        Base obj1 = new Alpha("Alpha");

        // Alpha ichidagi `text` qiymati konsolga chiqariladi
        Console.WriteLine(obj1.text); // chiqadi: Alpha

        // `text` property orqali qiymat o‘zgartiriladi
        obj1.text = "Base";

        // Belgilarni indeksator yordamida birma-bir chiqarish
        for (int i = 0; i < obj1.length; i++)
        {
            Console.Write("|" + obj1[i]);
        }
        Console.WriteLine(""); // yangi qator

        // Endi `obj` Beta turidagi obyektga almashtiriladi
        Base obj = new Beta("Beta");

        // Yana indeksator orqali belgilar chiqariladi
        for (int i = 0; i < obj.length; i++)
        {
            Console.Write("|" + obj[i]);
        }
        Console.WriteLine("|");

        // Oxirida text qiymati chiqariladi
        Console.WriteLine(obj.text); // chiqadi: Beta
    }
}
