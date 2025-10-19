using System;


// 1-interfeys: Belgidan (char) uning unicode kodini qaytaradi (int)
interface First
{
    int code(char c);
}

// 2-interfeys: Butun sondan (int) unga mos belgini (char) qaytaradi
interface Second
{
    char symbol(int n);
}

// 3-interfeys (shaxsiy): Obyektga qiymat berish uchun overloading metodlar
interface Setting
{
    void setElement(int n);
    void setElement(char c);
}




// Har uchala interfeysni implement qilgan sinf
class MyClass : First, Second, Setting
{
    private int num;   // sonli qiymat
    private char symb; // belgili qiymat

    // Bo'sh konstruktor
    public MyClass() { }

    // Sonli konstruktor
    public MyClass(int n)
    {
        num = n;
    }

    // Belgili konstruktor
    public MyClass(char c)
    {
        symb = c;
    }

    // Sonli qiymatni o'rnatish metodi
    public void setElement(int n)
    {
        num = n;
    }

    // Belgili qiymatni o'rnatish metodi
    public void setElement(char c)
    {
        symb = c;
    }

    // Belgini integer qiymatga o‘girish
    public int code(char c)
    {
        return (int)c;
    }

    // Belgini `symb` dan `n` qadam olgandagi belgi holatiga o‘zgartiradi
    public char symbol(int n)
    {
        return (char)(symb + n);
    }
}



class Program
{
    static void Main()
    {
        Console.Write("Element kiriting (son yoki belgi): ");
        string elem = Console.ReadLine();

        MyClass A = new MyClass();

        // Agar son bo‘lsa:
        if (int.TryParse(elem, out int n))
        {
            A.setElement(n); // int qiymatni o‘rnatish
            Console.WriteLine("Siz kiritgan raqam '{0}' ga teng belgiga mos keladi.",
                A.symbol(n)); // Belgini chiqarish
        }
        // Agar char bo‘lsa:
        else if (char.TryParse(elem, out char c))
        {
            A.setElement(c); // char qiymatni o‘rnatish
            Console.WriteLine("Siz kiritgan belgi unicode kodi: {0}",
                A.code(c)); // Kodni chiqarish
        }
        else
        {
            Console.WriteLine("Noto‘g‘ri kirish. Faqat bitta son yoki bitta belgi kiriting.");
        }
    }
}

