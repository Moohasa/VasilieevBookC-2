// System nomlar fazosini ulash: Console, string, int, char kabi turlar uchun kerak
using System;

// UMUMIY DELEGAT: GenMeth<X, Y>
// X — qaytariladigan qiymat turi
// Y — qabul qilinadigan argument turi
// Shunday qilib: "Y" qabul qiladi, "X" qaytaradi
delegate X GenMeth<X, Y>(Y arg);

// Oddiy klass: getChar metodi orqali belgi o'tkazish
class MyClass
{
    // 'code' — butun son maydoni
    public int code;

    // Metod: boshlang'ich belgiga 'code' ni qo'shib yangi belgi hosil qiladi
    // Masalan: start = 'A', code = 5 → 'F'
    public char getChar(char start)
    {
        return (char)(start + code);
    }
}

// Asosiy dastur klassi
class GenDelegateDemo
{
    // Statik metod: int raqamni oladi, satr qaytaradi
    static string getStr(int num)
    {
        return num + "  raqami";
    }

    // Statik metod: satrni oladi, int ga aylantirib qaytaradi
    static int getInt(string txt)
    {
        return Int32.Parse(txt); // "100" → 100
    }

    // Dastur boshlanishi
    static void Main()
    {
        // MyClass obyektini yaratamiz
        MyClass obj = new MyClass();
        obj.code = 5; // obj.getChar('A') → 'F'

        // 1. Delegat: int → string
        // getStr(int): string qaytaradi → GenMeth<string, int> mos keladi
        GenMeth<string, int> A = getStr;
        // A(123) → getStr(123) → "123  raqami"

        // 2. Delegat: string → int
        // getInt(string): int qaytaradi → GenMeth<int, string> mos keladi
        GenMeth<int, string> B = new GenMeth<int, string>(getInt);
        // Eslatma: C# 2.0 dan keyin 'new' shart emas: B = getInt ham ishlaydi

        // 3. Obyekt metodi: char → char
        // obj.getChar(char): char qaytaradi → GenMeth<char, char> mos keladi
        GenMeth<char, char> C = obj.getChar;

        // Endi chaqiramiz:

        // A(123) → "123  raqami"
        Console.WriteLine(A(123));

        // B("100") → 100, + 200 → 300
        Console.WriteLine(B("100") + 200);

        // C('A') → 'A' + 5 = 'F'
        Console.WriteLine(C('A'));
    }
}