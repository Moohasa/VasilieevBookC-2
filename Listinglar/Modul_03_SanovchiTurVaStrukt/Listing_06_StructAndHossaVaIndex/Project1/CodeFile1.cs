// Kerakli nom fazoni ulash: Console, string, int kabi asosiy turlar uchun
using System;

// MyStruct nomli struktura e'lon qilinmoqda
// Bu struktura matn bilan ishlash uchun mo'ljallangan
// Ichida: xususiyat, indeksator, faqat o'qish uchun xususiyat
struct MyStruct
{
    // 'txt' — maxfiy (private) maydon
    // Tashqaridan bevosita murojaat qilish mumkin emas
    // Faqat xususiyat orqali o'zgartiriladi
    private string txt;

    // 'text' — ommaviy (public) xususiyat
    // U 'txt' maydonini boshqaradi
    // get — qiymatni olish
    // set — qiymatni o'zgartirish
    public string text
    {
        get { return txt; }           // qiymat so'ralganda qaytariladi
        set { txt = value; }          // yangi qiymat berilganda saqlanadi
    }

    // 'length' — faqat o'qiladigan xususiyat (read-only)
    // => — expression-bodied member
    // txt.Length qiymatini qaytaradi
    public int length => txt.Length;

    // this[int k] — indeksator
    // Bu orqali ob'ektga massivga o'xshab murojaat qilish mumkin: A[i]
    // get — k-indeksdagi belgini qaytaradi
    // set — k-indeksdagi belgini o'zgartiradi
    public char this[int k]
    {
        get
        {
            // k-indeksdagi belgini qaytaradi
            return txt[k];
        }
        set
        {
            // Matnni belgilar massiviga aylantirish
            char[] s = txt.ToCharArray();
            // k-indeksdagi belgini yangi qiymatga o'zgartirish
            s[k] = value;
            // Massivdan qaytadan matn yaratish
            txt = new string(s);
        }
    }
}

// Asosiy klass — dastur shu klass ichida boshlanadi
class StructAndIndPropDemo
{
    // Dasturning kirish nuqtasi
    static void Main()
    {
        // 'A' nomli MyStruct yaratilmoqda
        // new MyStruct() — odatiy konstruktor (barcha maydonlar boshlang'ich qiymatga ega)
        MyStruct A = new MyStruct();

        // A.text orqali 'txt' maydoniga qiymat berilmoqda
        A.text = "Alpha";

        // A.text ekranga chiqarilmoqda
        // Natija: "Alpha"
        Console.WriteLine(A.text);

        // for sikli orqali matnning har bir belgisi chiqarilmoqda
        for (int i = 0; i < A.length; i++)
        {
            // Har bir belgini | belgisi bilan chegaralab chiqarish
            Console.Write("|" + A[i]);
        }
        // Sikl tugagach, oxiriga | qo'shib yangi qatorga o'tish
        Console.WriteLine("|");

        // A[0] = 'a' — birinchi belgini 'a' ga o'zgartirish
        // Bu indeksatorning set qismi ishlaydi
        A[0] = 'a';

        // A ning oxirgi belgisi 'A' ga o'zgartirilmoqda
        A[A.length - 1] = 'A';

        // Yakuniy matn ekranga chiqarilmoqda
        // "Alpha" → "alphA"
        Console.WriteLine(A.text);

        // Dastur tugadi
        // Natija:
        // Alpha
        // |A|l|p|h|a|
        // alphA
    }
}