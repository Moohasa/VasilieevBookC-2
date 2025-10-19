using System;

// Delegatni e'lon qilamiz:
// U hech qanday parametr olmaydi va natija qaytarmaydi
delegate void MyDelegate();

class MyClass
{
    public string name;

    // Konstruktor: name qiymatini tashqaridan qabul qiladi
    public MyClass(string txt)
    {
        name = txt;
    }

    // Obyekt haqida ma'lumot chiqaruvchi metod
    public void show()
    {
        Console.WriteLine(name);
    }

    // Delegat bilan ishlovchi sinf (ichki sinf)
    class MulticastDemo
    {
        // Statik metod: oddiy chiziq chizadi — ko‘rinishni ajratish uchun
        static void makeLine()
        {
            Console.WriteLine("-------------------");
        }

        static void Main()
        {
            // 1. Uchta MyClass obyekti yaratilmoqda
            MyClass A = new MyClass("A obyekti");
            MyClass B = new MyClass("B obyekti");
            MyClass C = new MyClass("C obyekti");

            // 2. Delegat yaratamiz va A.show() metodiga bog‘laymiz
            MyDelegate meth;
            meth = A.show;

            // 3. Delegatni chaqiramiz — faqat A.show ishlaydi
            meth(); // Natija: A obyekti

            // 4. Delegatni qaytadan `makeLine` metodiga bog‘laymiz
            //    va ketma-ket boshqa metodlarni ham ulaymiz
            meth = makeLine;   // 1-chi metod
            meth += A.show;    // 2-chi metod
            meth += B.show;    // 3-chi metod
            meth = meth + C.show; // 4-chi metod

            // 5. Delegatni chaqiramiz — 4 ta metod ketma-ket bajariladi
            meth();

            // EKRANDA CHIQADI:
            // -------------------
            // A obyekti
            // B obyekti
            // C obyekti

            // 6. B.show metodini delegatdan olib tashlaymiz
            meth -= B.show;

            // Endi faqat 3 ta metod ishlaydi: makeLine, A.show, C.show
            meth();

            // EKRANDA CHIQADI:
            // -------------------
            // A obyekti
            // C obyekti

            // 7. A.show metodini ham olib tashlaymiz
            meth = meth - A.show;

            // Endi faqat makeLine va C.show qoladi
            meth();

            // EKRANDA CHIQADI:
            // -------------------
            // C obyekti
        }
    }
}
