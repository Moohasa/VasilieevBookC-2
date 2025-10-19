using System;
using System.Runtime.InteropServices;

// Interfeys e'lon qilinmoqda, faqat 2 ta abstrakt element bor:
// 1. getChar() metodi
// 2. Indexator (int k orqali belgini olish)
interface MyInterface
{
    char getChar(int n);
    char this[int k] { get; } // faqat getter
}

// Alpha klassi MyInterface'dan implement oladi
class Alpha : MyInterface
{
    private char symb; // asosiy belgi (masalan: 'F')

    // Konstruktor orqali belgini o'zlashtiramiz
    public Alpha(char c)
    {
        symb = c;
    }

    // Belgidan n qadam keyingi belgini hisoblab beradi
    public char getChar(int n)
    {
        return (char)(symb + n); // 'F' + 1 => 'G', 'F' - 2 => 'D'
    }

    // Indexator: R[i] deb chaqirilganda getChar(i) ni qaytaradi
    public char this[int k]
    {
        get
        {
            return getChar(k);
        }
    }
}

// Beta klassi ham interfeysni amalga oshiradi
class Beta : MyInterface
{
    private string text; // matn (masalan: "beta")

    public Beta(string t)
    {
        text = t;
    }

    // Index bo‘yicha belgini beradi. Agar index chegaradan chiqsa, uni aylantiradi.
    public char getChar(int n)
    {
        return text[n % text.Length]; // modulo orqali aylanadi
    }

    public char this[int k]
    {
        get
        {
            return getChar(k);
        }
    }
}

class InterfaceVariableDemo
{
    static void Main()
    {
        int m = 5;

        // SAVOLINGIZ: "Nega MyInterface R ga class obyekt olinmoqda?"

        // ✅ JAVOB:
        // Bu polimorfizm! MyInterface — bu **maqsadga ko‘ra** tip:
        // biz bu yerda R ni interfeys turida belgilaymiz, ammo unga
        // Alpha yoki Beta klassining obyektini biriktira olamiz.
        //
        // Bu orqali biz **bir xil interfeysga ega bo‘lgan, lekin turlicha ishlaydigan** classlar ustida ishlay olamiz.

        MyInterface R;

        // Alpha turidagi obyekt R o'zgaruvchisiga biriktirilmoqda
        R = new Alpha('F');

        // Belgilarni -m dan +m oralig‘ida chiqaradi ('F' - 5 dan 'F' + 5 gacha)
        Console.WriteLine("'{0}' dan '{1}' gacha bo'lgan belgilar",
            R.getChar(-m), R.getChar(m));

        for (int i = -m; i <= m; i++)
        {
            Console.Write("|" + R[i]); // indexator chaqirilyapti
        }
        Console.WriteLine("|");

        // Endi R o'zgaruvchiga Beta turidagi obyekt biriktirildi
        R = new Beta("beta");

        // Belgilarni 0 dan 2*m+1 gacha chiqaradi, "beta" so‘zidan aylana-aylana belgilar
        Console.WriteLine("'{0}' dan '{1}' gacha bo'lgan belgilar",
            R.getChar(0), R.getChar(2 * m + 1));

        for (int i = 0; i <= 2 * m + 1; i++)
        {
            Console.Write("|" + R[i]);
        }
        Console.WriteLine("|");
    }
}
