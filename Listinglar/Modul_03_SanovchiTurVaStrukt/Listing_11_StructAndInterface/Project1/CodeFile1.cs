using System;

// Interfeys e'lon qilinmoqda. Bu struktura yoki klass tomonidan amalga oshiriladi.
interface MyInterface
{
    void set(int n);    // Qiymat o'rnatish uchun metod
    void show();        // Qiymatni ekranga chiqarish uchun metod
}

// MyStruct struktura MyInterface interfeysini amalga oshiradi
struct MyStruct : MyInterface
{
    private int code;  // Qiymatni saqlash uchun maxfiy maydon

    // Interfeys talabi asosida qiymat o'rnatish
    public void set(int n)
    {
        code = n;
    }

    // Interfeys talabi asosida qiymatni ko'rsatish
    public void show()
    {
        Console.WriteLine("Butun sonli maydon  " + code);
    }
}

// Dastur asosiy klassi
class StructAndInterface
{
    static void Main()
    {
        // MyStruct turidagi A o'zgaruvchini yaratamiz
        MyStruct A = new MyStruct();

        // A ga 100 qiymatini o'rnatamiz
        A.set(100);

        // A ning holatini ko'rsatamiz
        Console.WriteLine("Ekzampler A:");
        A.show();  // Natija: Butun sonli maydon 100

        // Interfeys orqali ishlash uchun R o'zgaruvchisini e'lon qilamiz
        MyInterface R;

        // A ning nusxasi R ga nusxalanadi (chunki struct — value type)
        R = A;

        // R orqali qiymatni ko'rsatamiz
        Console.WriteLine("O'zgaruvchi R:");
        R.show();  // Natija: Butun sonli maydon 100 (A bilan bir xil)

        // R orqali qiymatni o'zgartiramiz
        R.set(200);

        // R ning yangi qiymatini ko'rsatamiz
        Console.WriteLine("O'zgaruvchi R:");
        R.show();  // Natija: Butun sonli maydon 200

        // Lekin A hali ham o'zgarmagan! Chunki struct nusxalanadi
        Console.WriteLine("Ekzampler A:");
        A.show();  // Natija: Butun sonli maydon 100 (o'zgarmagan!)
    }
}

/*
 * Ekzampler A:
Butun sonli maydon  100
O'zgaruvchi R:
Butun sonli maydon  100
O'zgaruvchi R:
Butun sonli maydon  200
Ekzampler A:
Butun sonli maydon  100
 */