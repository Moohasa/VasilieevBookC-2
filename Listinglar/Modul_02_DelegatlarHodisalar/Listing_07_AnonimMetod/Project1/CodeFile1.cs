using System;

// Delegate tipi: bir int qabul qilib, int qaytaradi
delegate int Alpha(int n);

// Delegate tipi: string qabul qilib, hech narsa qaytarmaydi (void)
delegate void Bravo(string t);

// Oddiy klass
class MyClass
{
    public int number;  // oddiy ochiq maydon (field)

    public MyClass(int n)
    {
        number = n;  // konstruktor orqali qiymat beriladi
    }

    public Alpha method;  // delegate tipidagi maydon — metodni saqlaydi
}

class AnonymousMethodDemo
{
    static void Main()
    {
        MyClass A = new MyClass(100);  // number = 100 bo‘lgan obyekt
        MyClass B = new MyClass(200);  // number = 200 bo‘lgan obyekt

        // Anonim metodlarni delegatlarga tayinlash:
        // A.method — int ni qabul qilib, A.number + n ni qaytaradi
        A.method = delegate (int n) { return A.number + n; };

        // B.method — int ni qabul qilib, B.number - n ni qaytaradi
        B.method = delegate (int n) { return B.number - n; };

        int x = 80;

        // A.method(80) chaqirilganda: 100 + 80 = 180 natija chiqadi
        Console.WriteLine("A.method({0}) = {1}", x, A.method(x));

        // A.number ni 300 ga o‘zgartiramiz
        A.number = 300;

        // Yana A.method(80) chaqirilganda: 300 + 80 = 380 chiqadi
        Console.WriteLine("A.method({0}) = {1}", x, A.method(80));

        // B.method(80) chaqirilganda: 200 - 80 = 120 chiqadi
        Console.WriteLine("B.method({0}) = {1}", x, B.method(80));

        // Bravo delegate'ga misol:
        Bravo show;

        // 1-chi anonim metod — qabul qilingan stringni oddiy konsolga chiqaradi
        show = delegate (string t)
        {
            Console.WriteLine("Matn: \"{0}\"", t);
        };

        show("Bravo");  // Matn: "Bravo"

        // 2-chi anonim metod — har bir belgini |belgi tarzida konsolga chiqaradi
        show = delegate (string t)
        {
            for (int i = 0; i < t.Length; i++)
            {
                Console.Write("|" + t[i]);
            }
            Console.WriteLine("|");
        };

        show("Bravo");  // |B|r|a|v|o|
    }
}
