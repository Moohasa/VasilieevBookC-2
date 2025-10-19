/*
 Quyidagilardan iborat dastur yozing:
Struktura e'lon qiling
Unda belgi (char) va butun son (int) maydonlari bo'lsin
Shu strukturada metod bo'lsin, u chaqirilganda ikkala maydonning qiymatini ekranga chiqarsin
Struktura ekzemplyari (namunasi) yarating
Ko'rsatkich yarating, u shu ekzemplyarga ishora qilsin
Ko'rsatkich orqali maydonlarga qiymat beringsiz
Ko'rsatkich orqali metodni chaqiring
 */

using System;

struct MyStruct
{
    public char symbol;  // belgi maydoni
    public int number;   // butun son maydoni

    // Metod: maydonlarni ekranga chiqaradi
    public void Show()
    {
        Console.WriteLine($"Symbol: {symbol}, Number: {number}");
    }
}

class Program
{
    unsafe static void Main()
    {
        MyStruct myStruct = new MyStruct();

        MyStruct* point = &myStruct;
        point->symbol = 'A';
        point -> number = 123;
        
        point->Show();
    }
}