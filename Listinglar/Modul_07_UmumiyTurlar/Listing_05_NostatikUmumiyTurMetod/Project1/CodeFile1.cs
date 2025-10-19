// System nomlar fazosini ulash: Console, string kabi klasslardan foydalanish uchun
using System;

// Oddiy klass: MyClass
class MyClass
{
    // 'text' — satr maydoni, har bir obyekt uchun alohida
    public string text;

    // Konstruktor: yangi obyekt yaratilganda 'text' qiymatini belgilaydi
    public MyClass(string t)
    {
        text = t; // Masalan: "Alpha" yoki "Beta"
    }

    // UMUMIY (GENERIC) METOD: BIR DONA TUR PARAMETRI X
    // Bu metod instance (obyekt) tegishli, shu sababli unga faqat obyekt orqali murojaat mumkin
    public void show<X>(X arg)
    {
        // 'text' — obyektni o'ziga xos maydoni
        // 'arg' — generik parametr, istalgan tur bo'lishi mumkin
        Console.WriteLine(text + ": " + arg);
    }
}

// Asosiy dastur klassi
class MyClassWithGenMethDemo
{
    static void Main()
    {
        // Ikki ta MyClass obyekti yaratamiz
        MyClass A = new MyClass("Alpha"); // A.text = "Alpha"
        MyClass B = new MyClass("Beta");  // B.text = "Beta"

        // 1. A obyekti orqali generik metod chaqirilmoqda
        // X = int (avtomatik aniqlanadi)
        A.show(100);
        // Chiqish: Alpha: 100

        // 2. B obyekti orqali
        // X = int
        B.show(200);
        // Chiqish: Beta: 200

        // 3. A obyekti, lekin char argument
        // X = char
        A.show('A');
        // Chiqish: Alpha: A

        // 4. B obyekti, char turini aniq ko'rsatdik
        // X = char
        B.show<char>('B');
        // Xuddi shu natija: Beta: B
        // Lekin bu yerda tur aniq: <char>

        // 5. DIQQAT! B.show<int>('B');
        // Bu yerda:
        //   - X = int (aniq ko'rsatildi)
        //   - Argument: 'B' (char)
        // Lekin: char → int konvertatsiyasi avtomatik ishlaydi!
        // 'B' ning ASCII kodi = 66
        B.show<int>('B');
        // Chiqish: Beta: 66
    }
}