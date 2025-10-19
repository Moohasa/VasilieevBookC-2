using System;

// Delegate e’lon qilinmoqda: string parametr qabul qiladi, hech narsa qaytarmaydi
delegate void MyDelegate(string txt);

// MyClass ichida delegate tipidagi field mavjud
class MyClass
{
    public MyDelegate apply;

    // Konstruktor orqali delegate fieldga dastlabki qiymat beriladi
    public MyClass(MyDelegate md)
    {
        apply = md;
    }
}

// Alpha klassida bir nechta obyektlar uchun "name" saqlanadi
class Alpha
{
    private string name;

    // "name" qiymatini o‘zgartiruvchi metod
    public void set(string t)
    {
        name = t;
    }

    // obyektni string sifatida konsolga chiqarishda, "name" ni ko‘rsatadi
    public override string ToString()
    {
        return name;
    }
}

class DelegateAsFieldDemo
{
    static void Main()
    {
        Alpha A = new Alpha(); // 1️⃣ Alpha turidagi A obyekti

        // MyClass obyektini yaratamiz va unga A.set metodini delegate sifatida bog‘laymiz
        MyClass obj = new MyClass(A.set);

        // apply delegatini chaqiramiz → A.set("Obyekt A") bajariladi
        obj.apply("Obyekt A");

        // A obyekti konsolga chiqariladi → ToString() orqali "Obyekt A"
        Console.WriteLine(A);

        Alpha B = new Alpha(); // 2️⃣ Yangi B obyekti

        // apply delegatini B.set metodiga bog‘laymiz (eski A.set o‘chirilib ketadi)
        obj.apply = B.set;
        obj.apply("Obyekt B");

        Console.WriteLine(B); // Natija: "Obyekt B"

        // apply delegatiga A.set ni qo‘shamiz (endi: B.set va A.set ikkalasi ishlaydi)
        obj.apply += A.set;

        // apply("Obyekt X") → avval B.set("Obyekt X"), keyin A.set("Obyekt X")
        obj.apply("Obyekt X");

        // Demak, ikkala obyektning `name` qiymati "Obyekt X" bo‘ladi
        Console.WriteLine(A + " " + B); // Natija: Obyekt X Obyekt X

        // B.set ni olib tashlaymiz → faqat A.set qoladi
        obj.apply -= B.set;

        // apply("Obyekt A") → faqat A.set ishlaydi
        obj.apply("Obyekt A");

        // Endi A = "Obyekt A", B = "Obyekt X"
        Console.WriteLine(A + " " + B); // Natija: Obyekt A Obyekt X
    }
}
