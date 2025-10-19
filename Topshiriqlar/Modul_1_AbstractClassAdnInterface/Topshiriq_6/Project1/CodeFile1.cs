using System;

// 🔷 Belgilar uchun indeksator interfeysi: int tipidagi indeksga char qiymat qaytaradi
interface CharIndex
{
    char this[int k] { get; set; }
}

// 🔷 Sonlar uchun indeksator interfeysi: char tipidagi indeksga int qiymat qaytaradi
interface IntIndex
{
    int this[char c] { get; set; }
}

// 🔷 Universal qiymat o‘rnatish uchun interfeys
interface SetElement
{
    void setElement(int n);   // son o‘rnatish
    void setElement(char c);  // belgi o‘rnatish
}

// 🔷 Klass: uchta interfeysni amalga oshiradi
class MyClass : CharIndex, IntIndex, SetElement
{
    private int code;   // kiritilgan son
    private char symb;  // kiritilgan belgi

    // 🔹 Int qiymatni o‘rnatish
    public void setElement(int n)
    {
        code = n;
    }

    // 🔹 Char qiymatni o‘rnatish
    public void setElement(char c)
    {
        symb = c;
    }

    // 🔷 Char indeksli indeksator (masalan: obj['A'] → int kod)
    public int this[char c]
    {
        get
        {
            return (int)(c);  // belgining Unicode kodini qaytaradi
        }
        set
        {
            setElement(value); // agar qiymat o‘rnatilsa, setElement orqali saqlanadi
        }
    }

    // 🔷 Int indeksli indeksator (masalan: obj[65] → 'A')
    public char this[int k]
    {
        get
        {
            return (char)(k);  // sonni belgiga aylantirib qaytaradi
        }
        set
        {
            setElement(value); // agar qiymat o‘rnatilsa, setElement orqali saqlanadi
        }
    }
}

// 🔷 Asosiy dastur klassi
class Program
{
    static void Main()
    {
        Console.WriteLine("Belgi yoki son kiriting");

        MyClass A = new MyClass(); // obyekt yaratamiz
        string elem = Console.ReadLine(); // foydalanuvchi kiritmasini olamiz

        // 🔹 Son kiritsagina:
        if (int.TryParse(elem, out int n))
        {
            A.setElement(n); // element sifatida son saqlanadi
            Console.WriteLine("Siz kiritgan son elementi:  \'{0}\'", A[n]); // unicode belgisi ko‘rsatiladi
        }
        // 🔹 Aks holda, agar belgi kiritsa:
        else if (char.TryParse(elem, out char c))
        {
            A.setElement(c); // element sifatida belgi saqlanadi
            Console.WriteLine("Siz kiritgan belgining Unicode kodi: {0}", A[c]); // belgining kodi ko‘rsatiladi
        }
    }
}
