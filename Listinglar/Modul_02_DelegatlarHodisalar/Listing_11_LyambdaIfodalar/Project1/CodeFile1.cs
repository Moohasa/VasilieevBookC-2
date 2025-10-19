using System;

// 🔹 Delegat: bitta int argument olib, int qiymat qaytaradi
delegate int Alpha(int n);

// 🔹 Delegat: string argument olib, hech narsa qaytarmaydi
delegate void Bravo(string t);

// 🔹 MyClass — har bir obyekt uchun number saqlaydi va method delegatini o'z ichiga oladi
class MyClass
{
    public int number;

    public MyClass(int n)
    {
        number = n;
    }

    // Bu delegat uchun joy: unga lambda yoki anonim metod biriktirish mumkin
    public Alpha method;
}

class LambdaDemo
{
    static void Main()
    {
        // 🔹 Ikkita MyClass obyekti yaratamiz
        MyClass A = new MyClass(100);
        MyClass B = new MyClass(200);

        // 🔹 A obyektining method delegatiga lambda ifoda biriktiramiz
        //     Bu lambda: berilgan n soniga A.number ni qo‘shadi
        A.method = n => A.number + n;

        // 🔹 B uchun esa to‘liq lambda sintaksisida yozilgan ifoda:
        //     B.number dan n ni ayradi
        B.method = (int n) =>
        {
            return B.number - n;
        };

        int x = 80;

        // 🔹 A.method(80) = 100 + 80 = 180
        Console.WriteLine("A.method({0}) = {1}", x, A.method(x));

        // 🔹 A.number o‘zgartirildi => endi 300 + 80 = 380 bo‘ladi
        A.number = 300;
        Console.WriteLine("A.method({0}) = {1}", x, A.method(x));

        // 🔹 B.method(80) = 200 - 80 = 120
        Console.WriteLine("B.method({0}) = {1}", x, B.method(x));

        // 🔹 Bravo delegat turi: string qabul qiladi, natija qaytarmaydi
        Bravo show;

        // 🔹 Lambda orqali berilgan stringdagi har bir harfni | bilan ajratib chiqaradi
        show = (string t) =>
        {
            for (int i = 0; i < t.Length; i++)
            {
                Console.Write("|" + t[i]);
            }
            Console.WriteLine("|");
        };

        // 🔹 Natija: |B|r|a|v|o|
        show("Bravo");
    }
}
