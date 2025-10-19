using System;

// Delegat — bitta int argument qabul qiladi, hech nima qaytarmaydi
delegate void MyDelegate(int n);

class MyClass
{
    private int number;

    // Konstruktor orqali 'number' maydonini o‘rnatamiz
    public MyClass(int n)
    {
        number = n;
    }

    // Delegatga bog‘lanadigan metod — number ni yangilaydi
    public void set(int n)
    {
        number = n;
    }

    // Konsolga chiqarish uchun
    public override string ToString()
    {
        return "number maydonu: " + number;
    }
}
class MethAndObjRefDemo
{
    static void Main()
    {
        // A degan obyekt yaratiladi, number = 100
        MyClass A = new MyClass(100);

        // B — bu A ning nusxasi emas, balki **xuddi shu ob'ektga ishora qiluvchi ikkinchi o‘zgaruvchi**
        MyClass B = A;

        // Delegat A.set metodiga bog‘lanadi — bu vaqtda A hali 100 bo‘lgan obyektga ishora qilmoqda
        MyDelegate apply = A.set;

        // Endi A yangitdan 200 bilan yaratiladi — eski obyektdan uziladi
        A = new MyClass(200);

        // B esa hanuzgacha eski obyektga bog‘langan
        Console.WriteLine(A); // number = 200
        Console.WriteLine(B); // number = 100

        // Delegat chaqirilmoqda: 'apply(300)' — bu hanuzgacha **eski obyektga bog‘langan A.set**
        apply(300);

        Console.WriteLine();

        // A yangi obyektga bog‘liq edi, u o‘zgarmagan
        Console.WriteLine(A); // number = 200

        // B esa eski obyektga ishora qilmoqda, unga 300 o‘rnatilgan edi
        Console.WriteLine(B); // number = 300
    }
}
