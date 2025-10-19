using System;

// Abstrakt bazaviy klass
abstract class Base
{
    protected char[] symbs;  // Himoyalangan belgilar massivi

    // Konstruktor: matndan massivga aylantiradi
    public Base(string t)
    {
        symbs = t.ToCharArray();
    }

    // Indeks bo‘yicha belgini olish metodi
    public char Symbs(int n)
    {
        return symbs[n];
    }

    // Ekranga chiqarish metodi (har bir subclassda bo‘lishi kerak)
    public abstract void show();

    // Belgini indeksga qo‘yish metodi
    public abstract void Add(int n, char c);
}

// Interfeys: yangi matn berish va indeksator bilan ishlash
interface MyInterface
{
    void Add(string t); // massivni yangilash
    char this[int k] { get; set; } // indeksator
}

// Klass: Base'dan meros olib, interfeysni bajaradi
class MyClass : Base, MyInterface
{
    public MyClass(string t) : base(t)
    {
    }

    // Abstrakt metodni bajarish — belgini indeksi bo‘yicha o‘zgartiradi
    public override void Add(int n, char c)
    {
        symbs[n] = c;
    }

    // Interfeysdagi metod — yangi matnni massivga aylantiradi
    public void Add(string text)
    {
        char[] t = text.ToCharArray();
        symbs = t;
    }

    // Belgilarni ekranga chiqarish
    public override void show()
    {
        for (int i = 0; i < symbs.Length; i++)
        {
            Console.Write(symbs[i]);
        }
        Console.WriteLine();
    }

    // Indeksator orqali belgini olish yoki qo‘yish
    public char this[int k]
    {
        get { return symbs[k]; }
        set { symbs[k] = value; }
    }
}

// Asosiy dastur
class Program
{
    static void Main()
    {
        MyClass A = new MyClass("Saoom Dunyo"); // yangi obyekt
        A.show();                               // chiqarish: Saoom Dunyo

        Console.WriteLine(A.Symbs(2));          // 2-pozitsiyadagi belgi

        A.Add(2, 'l');                          // 2-pozitsiyadagi belgini 'l' ga almashtir
        A.show();                               // chiqarish: Salom Dunyo

        A.Add("Heelo Word");                    // yangi matn berish
        A.show();                               // chiqarish: Heelo Word

        Console.WriteLine(A.Symbs(2));          // 2-pozitsiyadagi belgi

        A[2] = 'l';                             // indeksator orqali o‘zgartirish
        A.show();                               // chiqarish: Hello Word
    }
}
