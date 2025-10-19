using System;

// 1. Delegat: int qabul qiladi, char qaytaradi
delegate char MyDelegate(int n);

class MyClass
{
    public char symbol;           // Belgini saqlovchi maydon
    public MyDelegate get;        // Delegat — metod saqlash uchun

    // Konstruktor — belgini va delegate metodni qabul qiladi
    public MyClass(char c, MyDelegate md)
    {
        symbol = c;
        get = md;
    }

    // get delegatini keyin o‘zgartirish uchun metod
    public void set(MyDelegate md)
    {
        get = md;
    }

    // Ichki klass (shunchaki main bu yerga yozilgan)
    class AnonymMethAsArgDemo
    {
        static void Main()
        {
            // 1-chi obyekt yaratildi. 
            // Belgisi — 'K', funksiyasi esa: 'A' + n ni qaytaradi
            MyClass obj = new MyClass('K',
                delegate (int n)
                {
                    return (char)('A' + n);  // Masalan: n = 3 => 'D'
                }
            );

            // chaqiriladi: obj.get(3) => (char)('A' + 3) = 'D'
            Console.WriteLine("Belgi: \'{0}\'", obj.get(3));
            // Natija: Belgi: 'D'

            // Endi `get` delegati almashtiriladi:
            obj.set(
                delegate (int n)
                {
                    return (char)(obj.symbol + n);  // 'K' + 3 = 'N'
                });

            // obj.get(3) => (char)('K' + 3) = 'N'
            Console.WriteLine("Blegi:  \'{0}\'", obj.get(3));
            // Natija: Blegi: 'N'
        }
    }
}
