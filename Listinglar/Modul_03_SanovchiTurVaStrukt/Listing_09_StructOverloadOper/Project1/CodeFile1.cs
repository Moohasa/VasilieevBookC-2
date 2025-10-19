// Kerakli nom fazoni ulash
using System;
// System.Runtime.CompilerServices; // Hozir ishlatilmaydi

// MyNum nomli struktura e'lon qilinmoqda
// Bu butun sonni o'zida saqlaydigan raqam turini namoyish qiladi
struct MyNum
{
    // Maxfiy maydon — haqiqiy raqam
    private int number;

    // Konstruktor — yangi MyNum yaratish uchun
    // Masalan: new MyNum(100)
    public MyNum(int n)
    {
        number = n; // kiruvchi n qiymati number maydoniga saqlanadi
    }

    // Operator +: int + MyNum
    // Masalan: 5 + A
    // Lekin bu funksiya xato: A + n — yana shu operatorni chaqiradi → cheksiz rekursiya
    // Natija: StackOverflowException
    public static int operator +(int n, MyNum A)
    {
        return A + n; // ❌ Xato! Bu o'zini o'zi chaqiradi
    }

    // Operator +: MyNum + int
    // Masalan: A + 10
    // Bu yerda !A operator! ni chaqiradi, u A.number ni qaytaradi
    // Natijada: A.number + n
    // Mantiqan to'g'ri, lekin ! belgisi noto'g'ri ma'noda ishlatilmoqda
    public static int operator +(MyNum A, int n)
    {
        return !A + n; // !A → A.number, keyin n qo'shiladi
    }

    // Operator +: MyNum + MyNum
    // Masalan: A + B
    // !A → A.number, !B → B.number
    // Natijada: A.number + B.number
    // Lekin yana ! belgisi noto'g'ri ishlatilmoqda
    public static int operator +(MyNum A, MyNum B)
    {
        return !A + !B; // A.number + B.number
    }

    // Operator !: MyNum uchun
    // Bu yerda ! belgisi MyNum ni int ga aylantirish uchun ishlatilmoqda
    // Lekin ! — odatda mantiqiy inkor (not) uchun ishlatiladi
    // Uni int qaytarish uchun ishlatish — semantik xato
    // Boshqalar tushunmaydi, if (!A) xato ishlaydi
    public static int operator !(MyNum A)
    {
        return A.number; // A ning raqamini qaytaradi
    }
}

// Asosiy klass — dastur shu klass ichida boshlanadi
class StructAndOperatorDemo
{
    // Dasturning kirish nuqtasi
    static void Main()
    {
        // 'A' nomli MyNum yaratilmoqda: number = 100
        MyNum A = new MyNum(100);

        // 'B' nomli MyNum yaratilmoqda: number = 200
        MyNum B = new MyNum(200);

        // !A → operator! chaqiriladi → 100
        Console.WriteLine("A:    {0}", !A);

        // !B → 200
        Console.WriteLine("B:    {0}", !B);

        // A + B → operator+ chaqiriladi → !A + !B → 100 + 200 = 300
        Console.WriteLine("A+B:  {0}", A + B);

        // A + 10 → operator+ (MyNum, int) → !A + 10 → 100 + 10 = 110
        Console.WriteLine("A+10  {0}", A + 10);

        // 20 + B → operator+ (int, MyNum) → B + 20 → A + n → yana shu → cheksiz rekursiya
        // ❌ Dastur to'xtaydi: StackOverflowException
        Console.WriteLine("20+B  {0}", 20 + B);
    }
}