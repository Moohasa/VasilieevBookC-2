// System nomlar fazosini ulash — Console.WriteLine() uchun kerak
using System;

// MyStruct strukturasi — qiymat turi (value type)
struct MyStruct
{
    // 'code' — butun sonli maydon
    // Bu maydon xotirada saqlanadi (stackda)
    public int code;

    // show() — struktura metodlari
    // Bu metod 'code' maydonini ekranga chiqaradi
    public void show()
    {
        Console.WriteLine("code maydoni:  " + code);
    }
    // Metodda 'this' ishlatilmagan, lekin u avtomatik ishlatiladi
    // Ya'ni: 'code' → 'this.code'
}

// Asosiy klass
class StructAndPointerDemo
{
    // Asosiy dastur metodi — unsafe (xavfsiz bo'lmagan) kontekstda
    // Chunki ko'rsatkichlar ishlatilmoqda
    unsafe static void Main()
    {
        // Ikki ta MyStruct o'zgaruvchi e'lon qilinmoqda
        // A va B — stackda saqlanadi
        // Har biri 4 bayt (int) joy egallaydi
        MyStruct A, B;

        // MyStruct* turidagi ko'rsatkich e'lon qilinmoqda
        // p — MyStruct turidagi obyektning manzilini saqlaydi
        MyStruct* p;

        // p ga A o'zgaruvchining manzili o'tkazilmoqda
        // &A — A ning xotiradagi boshlanish manzili
        p = &A;

        // p->code = 123;
        // -> operatori — ko'rsatkich orqali maydonga murojaat
        // p ko'rsatayotgan joydagi 'code' maydoniga 123 yozilmoqda
        // Bu A.code = 123 bilan bir xil ta'sir qiladi
        p->code = 123;

        // p->show();
        // Ko'rsatkich orqali metod chaqirilmoqda
        // p ko'rsatayotgan obyekt (A) ustida show() metodini chaqiradi
        // Natija: "code maydoni:  123"
        p->show();

        // A.show();
        // To'g'ridan-to'g'ri A obyekti orqali metod chaqirilmoqda
        // Natija: "code maydoni:  123"
        // p->show() va A.show() bir xil natija beradi
        A.show();

        // Ajratuvchi chiziq
        Console.WriteLine("----------------");

        // Endi p ko'rsatkich B o'zgaruvchiga ishora qiladi
        p = &B;

        // p->code = 321;
        // B ning 'code' maydoniga 321 yozilmoqda
        p->code = 321;

        // p->show();
        // B ning holati ekranga chiqarilmoqda
        // Natija: "code maydoni:  321"
        p->show();

        // B.show();
        // To'g'ridan-to'g'ri B orqali metod chaqirilmoqda
        // Natija: "code maydoni:  321"
        B.show();

        // Yana ajratuvchi chiziq
        Console.WriteLine("----------------");

        // (*p).code = 456;
        // Bu -> operatorining uzoq shakli
        // *p — p ko'rsatayotgan joydagi obyekt (B)
        // (*p).code — B.code
        // Shu sababli: B.code = 456
        (*p).code = 456;

        // (*p).show();
        // Ko'rsatkich orqali metod chaqirishning uzoq usuli
        // *p — B obyekti
        // (*p).show() → B.show()
        // Natija: "code maydoni:  456"
        (*p).show();

        // B.show();
        // To'g'ridan-to'g'ri B orqali chiqarish
        // Natija: "code maydoni:  456"
        // Hammasi to'g'ri ishlaydi
        B.show();

        // Eslatma: 
        // -> operatori — faqat ko'rsatkichlar uchun
        // . operatori — to'g'ridan-to'g'ri obyektlar uchun
        // (*p).field — -> bilan bir xil, lekin uzunroq
    }
}