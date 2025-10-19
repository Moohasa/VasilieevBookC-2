// System nomlar fazosini ulash: Console, string, int, char kabi turlar uchun kerak
using System;

// UMUMIY INTERFEYS: MyInterface<X, Y>
// Ikki xil turdagi ma'lumotni sozlash va ko'rsatish imkonini beradi
interface MyInterface<X, Y>
{
    // Ikkala turdagi qiymatlarni o'rnatish
    void set(X a, Y b);

    // Qiymatlarni konsolga chiqarish
    void show();
}

// UMUMIY KLAS: Alpha<X, Y> 
// Umumiy interfeysni amalga oshiradi, ikkala maydoni ham umumiy
class Alpha<X, Y> : MyInterface<X, Y>
{
    private X first;   // X turidagi maydon
    private Y second;  // Y turidagi maydon

    // Interfeys metodini amalga oshirish
    public void set(X a, Y b)
    {
        first = a;
        second = b;
    }

    public void show()
    {
        Console.WriteLine("{0} va {1} maydonlari", first, second);
    }
}

// ARALASH KLAS: Betha<Y>
// Faqat ikkinchi maydoni umumiy, birinchi doim 'int'
class Betha<Y> : MyInterface<int, Y>
{
    private int first;   // Doim int
    private Y second;    // Y turida

    public void set(int a, Y b)
    {
        first = a;
        second = b;
    }

    public void show()
    {
        Console.WriteLine("{0} va {1} maydonlari", first, second);
    }
}

// ODDIY KLAS: Charlie
// Hech qanday umumiylik yo'q, interfeysni aniq turlarda amalga oshiradi: int va char
class Charlie : MyInterface<int, char>
{
    private int first;
    private char second;

    public void set(int a, char b)
    {
        first = a;
        second = b;
    }

    public void show()
    {
        Console.WriteLine("{0} va {1} maydonlari", first, second);
    }
}

// Asosiy dastur klassi
class GenInterfaceDemo
{
    static void Main()
    {
        // --- BIRINCHI OBYEKT: Alpha<string, double> ---
        Console.WriteLine("Birinchi obyekt");

        // Alpha klassidan obyekt yaratamiz: Tiplar = string, double
        Alpha<string, double> A = new Alpha<string, double>();

        // Interfeys orqali murojaat qilish uchun
        MyInterface<string, double> Ra = A;

        // Set orqali qiymat beramiz
        A.set("Alpha", 100.0);  // first = "Alpha", second = 100.0
        Ra.show();              // Chiqish: Alpha va 100 maydonlari

        // Interfeys orqali yangilaymiz
        Ra.set("alpha", 150.0);
        A.show();               // Chiqish: alpha va 150 maydonlari

        // Xulosa: interfeys ham, klass ham bir xil obyektga murojaat qilmoqda

        // --- IKKINCHI OBYEKT: Betha<string> ---
        Console.WriteLine("\nIkkinchi obyekt");

        Betha<string> B = new Betha<string>();         // Y = string
        MyInterface<int, string> Rb = B;               // Interfeys sifatida

        B.set(200, "Betha");                           // first = 200, second = "Betha"
        Rb.show();                                     // Chiqish: 200 va Betha maydonlari

        Rb.set(250, "betha");
        B.show();                                      // Chiqish: 250 va betha maydonlari

        // --- UCHINCHI OBYEKT: Charlie ---
        Console.WriteLine("\nUchinchi obyekt");

        Charlie C = new Charlie();                     // Oddiy klass
        MyInterface<int, char> Rc = C;                 // Interfeys sifatida

        C.set(300, 'C');                               // first = 300, second = 'C'
        Rc.show();                                     // Chiqish: 300 va C maydonlari

        Rc.set(250, 'D');
        C.show();                                      // Chiqish: 250 va D maydonlari
    }
}