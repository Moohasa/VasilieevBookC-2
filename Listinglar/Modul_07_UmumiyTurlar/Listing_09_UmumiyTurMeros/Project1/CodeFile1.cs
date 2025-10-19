// Kerakli nomlar fazosi: Console, List<T> uchun
using System;
using System.Collections.Generic;


// UMUMIY ABSTRAKT KLAS: MyClass<X, Y>
// Ikki turdagi ma'lumotni saqlash uchun asos, lekin hech qanday amal bajarilmaydi
abstract class MyClass<X, Y>
{
    // Voris klasslarda foydalanish uchun himoyalangan maydonlar
    protected X first;
    protected Y second;

    // Abstrakt metodlar — voris klassda majburiy amalga oshirilishi kerak
    abstract public void set(X a, Y b);
    abstract public void show();
}

// TO'LIQ UMUMIY VORIS KLAS: Alpha<X, Y>
// Umumiy abstrakt klassdan meros olib, metodlarni amalga oshiradi
class Alpha<X, Y> : MyClass<X, Y>
{
    // Abstrakt metodlarni bekor qilamiz
    public override void set(X a, Y b)
    {
        first = a;
        second = b;
    }

    public override void show()
    {
        Console.WriteLine("{0} va {1} maydonlari", first, second);
    }
}

// ARALASH VORIS KLAS: Betha<Y>
// Faqat ikkinchi maydoni umumiy, birinchi doim 'int'
class Betha<Y> : MyClass<int, Y>
{
    // first -> int (X = int), second -> Y
    public override void set(int a, Y b)
    {
        first = a;
        second = b;
    }

    public override void show()
    {
        Console.WriteLine("{0} va {1} maydonlari", first, second);
    }
}

// ANIQ TURDAGI VORIS KLAS: Charlie
// Hech qanday umumiylik yo'q, aniq turlar bilan ishlaydi
class Charlie : MyClass<int, char>
{
    // first -> int, second -> char
    public override void set(int a, char b)
    {
        first = a;
        second = b;
    }

    public override void show()
    {
        Console.WriteLine("{0} va {1} maydonlari", first, second);
    }
}

// Asosiy dastur klassi
class GenInterhaceDemo
{
    static void Main()
    {
        // --- BIRINCHI OBYEKT: Alpha<string, double> ---
        Console.WriteLine("Birinchi obyekt:");

        // Alpha klassidan obyekt yaratamiz
        Alpha<string, double> A = new Alpha<string, double>();

        // Abstrakt klass orqali murojaat qilish
        MyClass<string, double> Ra = A;

        A.set("Alpha", 100.0);           // first = "Alpha", second = 100.0
        Ra.show();                       // Chiqish: Alpha va 100 maydonlari

        Ra.set("alpha", 150.0);          // Qiymatni o'zgartiramiz
        A.show();                        // Chiqish: alpha va 150 maydonlari

        // Xulosa: abstrakt klass ham, oddiy chaqiruv ham bir xil obyektga ta'sir qiladi

        // --- IKKINCHI OBYEKT: Betha<string> ---
        Console.WriteLine("\nIkkinchi obyekt:");

        Betha<string> B = new Betha<string>();            // Y = string
        MyClass<int, string> Rb = B;                      // Abstrakt klass sifatida

        B.set(200, "Betha");                              // first = 200, second = "Betha"
        Rb.show();                                        // Chiqish: 200 va Betha maydonlari

        Rb.set(250, "betha");
        B.show();                                         // Chiqish: 250 va betha maydonlari

        // --- UCHINCHI OBYEKT: Charlie ---
        Console.WriteLine("\nUchinchi obyekt:");

        Charlie C = new Charlie();                        // Oddiy klass
        MyClass<int, char> Rc = C;                        // Abstrakt klass sifatida

        C.set(300, 'C');                                  // first = 300, second = 'C'
        Rc.show();                                        // Chiqish: 300 va C maydonlari

        Rc.set(350, 'D');
        C.show();                                         // Chiqish: 350 va D maydonlari
    }
}