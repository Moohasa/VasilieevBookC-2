using System;

// Abstract class Base — bu yerda umumiy interfeyslar va metodlar e’lon qilinadi.
abstract class Base
{
    // Abstract property — voris klassda majburiy aniqlanishi kerak
    public abstract char symbol { get; }

    // Abstract indeksator — har bir classda alohida aniqlanishi kerak
    public abstract int this[int k] { get; }

    // Abstract method — bu ham voris classda majburiy aniqlanishi shart
    public abstract void show();
}

// Birinchi interfeys — First
interface First
{
    // symbol property
    char symbol { get; }

    // indeksator
    int this[int k] { get; }

    // show metodi
    void show();
}

// Ikkinchi interfeys — Second
interface Second
{
    // U ham xuddi First interfeysidagidek metod va propertylarga ega
    char symbol { get; }
    int this[int k] { get; }
    void show();
}

// MyClass — abstract class Base va interfeyslar First va Second dan meros oladi
class MyClass : Base, First, Second
{
    private char symb; // ichki o‘zgaruvchi — asosiy belgi

    // Konstruktor — obyekt yaratilganda belgi belgilanadi
    public MyClass(char c)
    {
        symb = c;
    }

    // Base classdan kelgan symbol property — umumiy ko‘rinishda
    public override char symbol
    {
        get
        {
            return symb;
        }
    }

    // First interfeysining symbol property’si — explicit tarzda yozilgan
    // faqat First interfeysi orqali ko‘rish mumkin
    char First.symbol
    {
        get
        {
            return (char)(symb + 1); // masalan, 'A' bo‘lsa 'B' bo‘ladi
        }
    }

    // Base classdagi indeksator — oddiy usulda aniqlangan
    public override int this[int k]
    {
        get
        {
            return symb + k; // 'A' + 10 = 65 + 10 = 75 (char 'K')
        }
    }

    // Second interfeysidagi indeksator — explicit usulda
    int Second.this[int k]
    {
        get
        {
            return symb - k; // 'A' - 10 = 65 - 10 = 55
        }
    }

    // Base classdagi show metodi — oddiy usulda aniqlangan
    public override void show()
    {
        Console.WriteLine("Base klassi: \t\'{0}\'", symbol);
    }

    // First interfeysidagi show metodi — explicit tarzda
    void First.show()
    {
        Console.WriteLine("First Interfeysi :\t\'{0}\'", symbol);
    }

    // Second interfeysi uchun show() yozilmagan — optional
    // yozilmasa ham, u holda ishlamaydi, yoki chaqirib bo‘lmaydi
}

// Dastur kirish nuqtasi — Main metodi
class ExplInterfaceDemo
{
    static void Main()
    {
        // Obyekt yaratilmoqda, 'A' belgisi bilan
        MyClass obj = new MyClass('A');

        // Interfeys turlaridagi o‘zgaruvchilarga bog‘lash
        First A = obj;
        Second B = obj;

        // Har xil kontekstda chaqirilgan show() metodlar
        obj.show();  // Base klassdagi show
        A.show();    // First interfeysining show (explicit)
        B.show();    // Second interfeysi uchun show yozilmagan — chaqirib bo‘lmaydi, xatolik

        // symbol property’lari turli kontekstlarda
        Console.WriteLine("obj.symbol = \'{0}\'", obj.symbol); // A
        Console.WriteLine("  A.symbol = \'{0}\'", A.symbol);   // B (A + 1)
        Console.WriteLine("  B.symbol = \'{0}\'", B.symbol);   // A (Basedagi versiyasi)

        // indeksatorlar orqali 10 pozitsiyali qiymatlar
        Console.WriteLine("obj[10] = \'{0}\'", obj[10]); // A + 10 = 'K'
        Console.WriteLine("  A[10] = \'{0}\'", A[10]);   // A + 10 = 'K' (Base versiyasi ishlatilgan)
        Console.WriteLine("  B[10] = \'{0}\'", B[10]);   // A - 10 = 55 = char '7'
    }
}
