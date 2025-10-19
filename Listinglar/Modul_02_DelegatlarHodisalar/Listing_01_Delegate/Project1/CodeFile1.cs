using System;

// Delegat e'lon qilinyapti:
// U 2 ta parametr oladi (int k, string txt), va char (belgi) qaytaradi.
delegate char MyDelegate(int k, string txt);

// Oddiy klass e'lon qilinyapti
class MyClass
{
    public int code;

    // Konstruktor: code qiymatini boshlang'ich qiymat bilan o'rnatadi
    public MyClass(int n)
    {
        code = n;
    }

    // Oddiy metod: txt matnidagi k-indeksdagi belgiga 'code' qiymatini qo‘shadi va belgi qaytaradi
    public char getChar(int k, string txt)
    {
        return (char)(txt[k] + code);
    }

    // Static metod: matnning k-indeksidagi belgini to‘g‘ridan-to‘g‘ri qaytaradi
    public static char getFirst(int k, string txt)
    {
        return txt[k];
    }
}

// Delegatlar bilan ishlovchi sinf
class DelegateDemo
{
    // Boshqa static metod: matnning oxiridan k-indeksli belgini qaytaradi
    static char getLast(int k, string txt)
    {
        return txt[txt.Length - k - 1]; // Masalan: k=1 bo‘lsa, oxirgi belgini qaytaradi
    }

    static void Main()
    {
        // 1. MyClass dan obyekt yaratamiz, code = 5 bo‘ladi
        MyClass obj = new MyClass(5);

        // 2. Delegatga getChar metodini bog‘laymiz (obyekt metod)
        MyDelegate meth = new MyDelegate(obj.getChar);

        // 3. Delegat orqali metod chaqiramiz: "Alpha" matnida 4-indeksdagi belgi — 'a'
        // 'a' ning ASCII kodi 97, + 5 = 102 → 'f'
        Console.WriteLine("Simvol '{0}'", meth(4, "Alpha")); // chiqadi: 'f'

        // 4. obj.code ni 1 ga o‘zgartiramiz
        obj.code = 1;

        // Endi 'a' + 1 = 98 → 'b'
        Console.WriteLine("Simvol '{0}'", meth(4, "Alpha")); // chiqadi: 'b'

        // 5. Delegatga static metod bog‘lanadi — getFirst
        // Bu faqat txt[k] ni qaytaradi
        meth = MyClass.getFirst;

        Console.WriteLine("Simvol '{0}'", meth(2, "Alpha")); // 'p' (2-indeksdagi harf)

        // 6. Delegatga getLast metod bog‘lanadi
        // txt.Length - k - 1 => 5 - 1 - 1 = 3 => txt[3] = 'h'
        meth = getLast;

        Console.WriteLine("Simvol '{0}'", meth(1, "Alpha")); // chiqadi: 'h'
    }
}
