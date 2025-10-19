// Kerakli nom fazoni ulash: Console, char[], string, int kabi asosiy turlar uchun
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
    // Yangi MyStruct yaratilganda, belgilar massivi va raqam beriladi
    public MyStruct(char[] s, int n)
    {
        name = s;  // kiruvchi massiv to'g'ridan-to'g'ri saqlanadi
        code = n;  // kiruvchi raqam saqlanadi
    }

    // Metod — struktura holatini ekranga chiqaradi
    public void show()
    {
        Console.Write("Massiv: ");
        // for sikli orqali massivning har bir belgisini chiqarish
        for (int i = 0; i < name.Length; i++)
        {
            // Har bir belgini | belgisi bilan chegaralab chiqarish
            Console.Write("|" + name[i]);
        }
        // Oxiriga | qo'shib, yangi qatorga o'tish
        Console.WriteLine("|\nButun sonli maydon:  " + code);
    }
}

// Asosiy klass — dastur shu klass ichida boshlanadi
class StructAsResultDemo
{
    // Yangi MyStruct yaratish uchun metod
    // Matn (string) va raqam qabul qiladi, MyStruct qaytaradi
    static MyStruct create(string t, int n)
    {
        // Matnni belgilar massiviga aylantirish
        char[] s = t.ToCharArray();
        // Yangi MyStruct yaratish: s (massiv) va n (raqam)
        MyStruct R = new MyStruct(s, n);
        // Yaratilgan struktura qaytariladi
        return R;
    }

    // Dasturning kirish nuqtasi
    static void Main()
    {
        // 'A' nomli MyStruct e'lon qilinmoqda (lekin hali qiymat yo'q)
        MyStruct A;

        // create metodi chaqirilmoqda: "Alpha", 100
        // Natijada yaratilgan MyStruct A ga o'tkaziladi
        A = create("Alpha", 100);

        // A ning holati ekranga chiqarilmoqda
        A.show();

        // create("Bravo", 200) — yangi MyStruct yaratiladi
        // .show() — darrov ekranga chiqariladi (vaqtincha o'zgaruvchi kerak emas)
        create("Bravo", 200).show();
    }
}
/*
Massiv: |A|l|p|h|a|
Butun sonli maydon:  100
Massiv: |B|r|a|v|o|
Butun sonli maydon:  200
 */