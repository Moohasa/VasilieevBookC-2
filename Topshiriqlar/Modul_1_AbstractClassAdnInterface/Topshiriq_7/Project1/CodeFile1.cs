using System;

// Birinchi interfeys – butun sonli xossaga ega
interface First
{
    int Num { get; set; }
    void show(); // Num qiymatini chiqarish uchun metod
}

// Ikkinchi interfeys – matnli (string) xossaga ega
interface Second
{
    string Text { get; set; }
    void show(); // Text qiymatini chiqarish uchun metod
}

// Ikkala interfeysni implement qiluvchi sinf
class MyClass : First, Second
{
    // Yashirin (private) maydonlar
    private int num;
    private string text;

    // First interfeysidagi xossa (Num)
    public int Num
    {
        get { return num; }
        set { num = value; }
    }

    // Second interfeysidagi xossa (Text)
    public string Text
    {
        get { return text; }
        set { text = value; }
    }

    // Explicit implementatsiya: First interfeysning show metodi
    void First.show()
    {
        Console.WriteLine("Num qiymati uchun birinchi First Interface: " + num);
    }

    // Explicit implementatsiya: Second interfeysning show metodi
    void Second.show()
    {
        Console.WriteLine("Text qiymati uchun ikkinchi Second interface: " + text);
    }
}

class Program
{
    static void Main()
    {
        MyClass A = new MyClass(); // MyClass obyekti

        // Interfeys tipidagi o‘zgaruvchilar orqali foydalanish
        First A1 = A;
        Second A2 = A;

        // Xossalarga qiymat berish
        A.Num = 15;
        A.Text = "Hello";

        // Har bir interfeys uchun alohida show metodi chaqirilyapti
        A1.show(); // First interfeysdagi show
        A2.show(); // Second interfeysdagi show
    }
}
