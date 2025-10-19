// Kerakli nom fazoni ulash: Console, string, int kabi asosiy turlar uchun
using System;

// MyStruct nomli struktura e'lon qilinmoqda
// Bu struktura ikkita maydonga ega: name (matn) va code (raqam)
struct MyStruct
{
    // Matnli maydon — ob'ekt nomi (masalan: "Alpha")
    public string name;

    // Butun sonli maydon — ob'ekt kodi (raqami)
    public int code;

    // Argumentli konstruktor
    // Yangi MyStruct yaratilganda, name va code maydonlariga qiymat beriladi
    public MyStruct(string t, int n)
    {
        name = t;  // kiruvchi t matni name maydoniga beriladi
        code = n;  // kiruvchi n raqami code maydoniga beriladi
    }

    // ToString() metodi qayta yozilmoqda
    // Bu metod ob'ekt matn sifatida qanday ko'rinishini belgilaydi
    public override string ToString()
    {
        // Matnli o'zgaruvchi yaratilmoqda
        string txt = "Ezemplyar \"" + name + "\"\n";  // "Ezemplyar "nom""
        txt += "Butun son maydoni " + code + "\n";     // "Butun son maydoni raqam"
        return txt; // Yakuniy matn qaytariladi
    }
}

// Asosiy klass — dastur shu klass ichida boshlanadi
class StructToString
{
    // Dasturning kirish nuqtasi
    // Barcha ishlar Main metodi ichida boshlanadi
    static void Main()
    {
        // 'A' nomli MyStruct yaratilmoqda
        // Konstruktor orqali: name="Alpha", code=100
        MyStruct A = new MyStruct("Alpha", 100);

        // 'B' nomli MyStruct yaratilmoqda
        // Konstruktor orqali: name="Bravo", code=200
        MyStruct B = new MyStruct("Bravo", 200);

        // 'C' nomli MyStruct yaratilmoqda
        // new MyStruct() — odatiy konstruktor (default constructor)
        // name = null, code = 0
        MyStruct C = new MyStruct();

        // A ni ekranga chiqarish
        // A.ToString() chaqiriladi
        Console.WriteLine(A);

        // Matnli o'zgaruvchi yaratilmoqda
        // B + "matn" + C — bu: B.ToString() + "matn" + C.ToString()
        // C# avtomatik ravishda B va C ni matnga aylantiradi (ToString() chaqiradi)
        string text = B + "Dastur bajarilishi yakunlandi  " + C;

        // Yakuniy matn ekranga chiqarilmoqda
        Console.WriteLine(text);

        // Dastur tugadi
        // Natija:
        // Ezemplyar "Alpha"
        // Butun son maydoni 100
        //
        // Ezemplyar "Bravo"
        // Butun son maydoni 200
        // Dastur bajarilishi yakunlandi  
        // Ezemplyar ""
        // Butun son maydoni 0
    }
}