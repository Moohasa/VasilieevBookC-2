using System;

// Delegat: argument yo'q, char qaytaradi
delegate char MyDelegate();

class MyClass
{
    private string text;      // Matn maydoni
    private MyDelegate dlg;   // Delegat maydoni

    // Read-only property (delegat havolasini olish)
    public MyDelegate SymbolGetter => dlg;

    // Konstruktor
    public MyClass(string txt, bool getFirst)
    {
        text = txt;

        if (getFirst)
        {
            // Birinchi belgini qaytaradigan lambda
            dlg = () => text[0];
        }
        else
        {
            // Oxirgi belgini qaytaradigan lambda
            dlg = () => text[text.Length - 1];
        }
    }
}

class Program
{
    static void Main()
    {
        // Obyektlar yaratish
        MyClass obj1 = new MyClass("Salom", true);   // Birinchi harf
        MyClass obj2 = new MyClass("Dunyo", false);  // Oxirgi harf

        // Delegatni metod sifatida chaqirish
        Console.WriteLine(obj1.SymbolGetter()); // S
        Console.WriteLine(obj2.SymbolGetter()); // o
    }
}
