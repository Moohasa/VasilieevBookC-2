// Kerakli nom fazoni ulash
// System: Console, int, string kabi asosiy turlar uchun
// System.Diagnostics.Contracts: hozir ishlatilmaydi, lekin kelajakda shartlar uchun qo'shilgan bo'lishi mumkin
using System;
using System.Diagnostics.Contracts;

// MyStruct nomli struktura e'lon qilinmoqda
// Bu struktura ikkita maydonni o'z ichiga oladi: code (raqam) va name (nom)
// Struktura - bu qiymatli tur (value type), klassga o'xshaydi, lekin tezroq ishlaydi
struct MyStruct
{
    // Butun sonli maydon - ob'ekt kodi (raqami)
    public int code;

    // Matnli maydon - ob'ekt nomi
    public string name;

    // Argumentli konstruktor
    // Bu konstruktor yordamida yangi MyStruct yaratilganda,
    // code va name maydonlariga boshlang'ich qiymat beriladi
    // Masalan: new MyStruct(100, "Test")
    public MyStruct(int n, string t)
    {
        code = n;      // kiruvchi n qiymati code maydoniga beriladi
        name = t;      // kiruvchi t qiymati name maydoniga beriladi
    }

    // Metod - struktura holatini ekranga chiqaradi
    // Masalan: "Maydon: "Nom" va 123"
    public void show()
    {
        // Ekranga chiqarish formati:
        // "Maydon: "{0}" va {1}"
        // {0} - name (matn), {1} - code (raqam)
        Console.WriteLine("Maydon: \"{0}\" va {1}", name, code);
    }
}

// Asosiy klass - dastur shu klass ichida boshlanadi
class StructDemo
{
    // Dasturning kirish nuqtasi
    // Barcha ishlar Main metodi ichida boshlanadi
    static void Main()
    {
        // 'A' nomli MyStruct turdagi o'zgaruvchi e'lon qilinmoqda
        // Hali hech qanday qiymat olinmagan - lekin struktura uchun bu ruxsat etilgan
        MyStruct A;

        // A ning maydonlariga boshlang'ich qiymatlar berilmoqda
        A.code = 100;
        A.name = "A ekzemplyari";

        // A ning holati ekranga chiqarilmoqda
        // Natija: Maydon: "A ekzemplyari" va 100
        A.show();

        // 'B' nomli MyStruct o'zgaruvchi yaratilmoqda
        // new operatori orqali konstruktor chaqirilmoqda
        // Konstruktor yordamida code=200, name="B ekzamplyari" qilingan
        MyStruct B = new MyStruct(200, "B ekzamplyari");

        // B ning holati ekranga chiqarilmoqda
        // Natija: Maydon: "B ekzamplyari" va 200
        B.show();

        // A = B; - A ga B ning barcha maydonlari nusxalanadi (pobit kopiya)
        // Endi A ham xuddi B ga o'xshaydi: code=200, name="B ekzamplyari"
        // Lekin ular alohida xotirada saqlanadi - A o'zgartirish B ga ta'sir qilmaydi
        A = B;

        // B ning code maydoni o'zgartirilmoqda
        // B.code = 300
        // Lekin A.code hali ham 200
        B.code = 300;

        // A ning holati ekranga chiqarilmoqda
        // Natija: Maydon: "B ekzamplyari" va 200
        // Chunki A = B qilinganda nusxa olgan, lekin keyin B o'zgargan
        A.show();

        // B ning holati ekranga chiqarilmoqda
        // Natija: Maydon: "B ekzamplyari" va 300
        // B o'z o'zgarishini saqlaydi
        B.show();

        // Dastur tugadi
        // Natija:
        // Maydon: "A ekzemplyari" va 100
        // Maydon: "B ekzamplyari" va 200
        // Maydon: "B ekzamplyari" va 200
        // Maydon: "B ekzamplyari" va 300
    }
}