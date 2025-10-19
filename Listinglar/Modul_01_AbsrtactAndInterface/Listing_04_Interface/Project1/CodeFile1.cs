
using System;

// Abstract baza klass
abstract class Base
{
    // Abstract property, yani faqat imzosi berilgan
    // Meros olgan klass uni majburiy amalga oshirishi kerak
    public abstract int number
    {
        get;
        set;
    }

    // Konstruktor, Base klassi yaratilganda chaqiriladi
    public Base(int n)
    {
        number = n;   // abstract property orqali qiymat berilyapti
        show();       // show metodi chaqiriladi (Base klassidagi)
    }

    // Oddiy method, number qiymatini konsolga chiqaradi
    public void show()
    {
        Console.WriteLine("number xossasi = " + number);
    }
}

// Birinchi interfeys e'lon qilinmoqda
interface First
{
    void setNum(int n);  // raqamni o'rnatish metodi
    int getNum();        // raqamni olish metodi
}

// Ikkinchi interfeys — indeksator (massivdek kirish imkoniyati)
interface Second
{
    int this[int k]     // indeks bo'yicha o'qish
    {
        get;
    }
}

// MyClass — Base abstrakt klassidan va ikki interfeysdan meros olmoqda
class MyClass : Base, First, Second
{
    private int num;  // maxfiy (private) xususiyat — raqam saqlash uchun

    // Konstruktor — bazadagi konstruktorni chaqiradi va num ga qiymat beradi
    public MyClass(int n) : base(n)
    {
        num = n;
    }

    // Interfeys First dan metodlarni implementatsiya qilmoqda
    public void setNum(int n)
    {
        num = n;
    }
    public int getNum()
    {
        return num;
    }

    // Abstract property number ni majburiy override qilib implementatsiya qilyapmiz
    public override int number
    {
        get
        {
            return getNum();  // get metod orqali qiymat olish
        }
        set
        {
            setNum(value);    // set metod orqali qiymat o'rnatish
        }
    }

    // Indeksator implementatsiyasi — k-chi raqamni olish uchun
    public int this[int k]
    {
        get
        {
            int r = number;  // number dan boshlaymiz
            for (int i = 0; i < k; i++)  // k marta 10 ga bo'lamiz
            {
                r /= 10;
            }
            return r % 10;   // oxirgi raqamni qaytaradi
        }
    }
}

// Dastur kirish nuqtasi
class MoreInterfaceDemo
{
    static void Main()
    {
        int m = 9;                // indeksning yuqori chegarasi
        MyClass obj = new MyClass(12345);  // obyekt yaratish

        // Konsolga raqamning raqamlarini aksincha tartibda chiqarish
        for (int i = 0; i <= m; i++)
        {
            Console.Write("|" + obj[m - i]);
        }
        Console.WriteLine("|");   // oxirida satrni tugatish
    }
}
