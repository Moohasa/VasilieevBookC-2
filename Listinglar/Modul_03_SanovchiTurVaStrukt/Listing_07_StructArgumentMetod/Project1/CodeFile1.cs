// Kerakli nom fazoni ulash: Console, string, char[] kabi asosiy turlar uchun
using System;

// MyStruct nomli struktura e'lon qilinmoqda
// Bu struktura belgilar massivini (char[]) va butun sonni saqlaydi
struct MyStruct
{
    // Belgilar massivi — matnning harflari saqlanadi
    public char[] name;

    // Butun sonli maydon — raqamli identifikator
    public int code;

    // Argumentli konstruktor
    // Yangi MyStruct yaratilganda, matn va raqam beriladi
    public MyStruct(string t, int n)
    {
        // Matn (string) belgilar massiviga aylantiriladi
        name = t.ToCharArray();
        // Raqam saqlanadi
        code = n;
    }
}

// Asosiy klass — dastur shu klass ichida boshlanadi
class StructAsArgDemo
{
    // Ajratuvchi chiziq chiqarish uchun metod
    // Ko'rinishni yaxshilash uchun ishlatiladi
    static void Ajratuvchi()
    {
        Console.WriteLine("________________________");
    }

    // MyStruct ob'ektini ekranga chiqarish uchun metod
    static void Show(MyStruct A)
    {
        // char[] ni qaytadan matnga (string) aylantirish
        string txt = new string(A.name);
        // Matn va raqamni chop etish
        Console.WriteLine("Belgili massiv  " + txt);
        Console.WriteLine("Butun sonle maydon  " + A.code);
    }

    // Asosiy metod — ikkita struktura bilan ishlaydi
    // A — qiymat sifatida uzatiladi (nusxalanadi)
    // B — havola orqali uzatiladi (ref)
    // k — o'zgartiriladigan belgi indeksi
    // s — yangi belgi
    static void Maker(MyStruct A, ref MyStruct B, int k, char s)
    {
        Console.WriteLine("Maker() metodi bajarilyapdi");
        Console.WriteLine("Birinchi argument:");
        Show(A);  // A ning dastlabki holati
        Ajratuvchi();

        Console.WriteLine("Ikkinchi argument:");
        Show(B);  // B ning dastlabki holati
        Ajratuvchi();

        // A ning k-indeksdagi belgisi o'zgartiriladi
        A.name[k] = s;
        // B ning k-indeksdagi belgisi o'zgartiriladi
        B.name[k] = s;

        // A ning raqami bittaga oshiriladi
        A.code++;
        // B ning raqami bittaga oshiriladi
        B.code++;

        Console.WriteLine("Birinchi argument:");
        Show(A);  // A ning yangi holati
        Ajratuvchi();

        Console.WriteLine("Ikkinchi argument:");
        Ajratuvchi();
        Show(B);  // B ning yangi holati

        Console.WriteLine("Metod Maker() ishi yakunlamdi...");
        Console.WriteLine();
        Ajratuvchi();
    }

    // Dasturning kirish nuqtasi
    static void Main()
    {
        // 'A' nomli MyStruct yaratilmoqda: name = "Alpha", code = 100
        MyStruct A = new MyStruct("Alpha", 100);

        // 'B' nomli MyStruct yaratilmoqda: name = "Bravo", code = 200
        MyStruct B = new MyStruct("Bravo", 200);

        // Maker metodi chaqirilmoqda
        // A — qiymat sifatida uzatiladi (nusxalanadi)
        // B — havola orqali uzatiladi (ref) → o'zgarishlar saqlanadi
        // 4-indeksdagi belgi 'R' ga o'zgartiriladi
        Maker(A, ref B, 4, 'R');

        // Metoddan keyin natijalarni ko'rish
        Console.WriteLine("Maker() metodi chaqirilgandan so'ng");
        Console.WriteLine("Ekzemplyer A:");
        Show(A);  // A o'zgarmagan (nusxasi ishlatilgan)
        Console.WriteLine("Ekzemplyar B:");
        Show(B);  // B o'zgargan (ref orqali uzatilgan)
    }
}

/*
 * Maker() metodi bajarilyapdi
Birinchi argument:
Belgili massiv  Alpha
Butun sonle maydon  100
________________________
Ikkinchi argument:
Belgili massiv  Bravo
Butun sonle maydon  200
________________________
Birinchi argument:
Belgili massiv  AlphR
Butun sonle maydon  101
________________________
Ikkinchi argument:
________________________
Belgili massiv  BravR
Butun sonle maydon  201
Metod Maker() ishi yakunlamdi...

________________________
Maker() metodi chaqirilgandan so'ng
Ekzemplyer A:
Belgili massiv  Alpha
Butun sonle maydon  100
Ekzemplyar B:
Belgili massiv  BravR
Butun sonle maydon  201
 * 
 */ 