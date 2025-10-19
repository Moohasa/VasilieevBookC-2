using System;

// Interfeys — bu faqat metodlar, xossalar (property) va indeksatorlarning imzalarini saqlovchi shablon
interface MyInterface
{
    void show();               // Ekranga chiqarish uchun metod
    void setNum(int n);        // Ichki qiymatni o‘rnatish
    int getNum();              // Ichki qiymatni olish
    int number                 // Property (xossa): qiymat o‘rnatish va olish
    {
        get; set;
    }
    int this[int k]            // Indeksator: sonning k-raqamining qiymatini olish
    {
        get;
    }
}

// MyClass interfeysni to‘liq amalga oshiryapti (implement qilmoqda)
class MyClass : MyInterface
{
    private int num; // Ichki maydon (field), number property orqali o‘zgartiriladi

    // Konstruktor: obyekt yaratilganda number xossasiga qiymat beriladi
    public MyClass(int n)
    {
        number = n;  // Bu orqali set accessor orqali `num` ga qiymat berilyapti
        show();      // Konstruktor ichida avtomatik ravishda ekranga chiqariladi
    }

    // Interfeysdagi show() metodini to‘liq amalga oshiramiz
    public void show()
    {
        Console.WriteLine("number xossasi =  " + number);
    }

    // Interfeysdagi setNum() metodini to‘liq amalga oshiramiz
    public void setNum(int n)
    {
        num = n;
    }

    // Interfeysdagi getNum() metodini to‘liq amalga oshiramiz
    public int getNum()
    {
        return num;
    }

    // number xossasini interfeys talabiga binoan yozamiz (get/set accessorlar)
    public int number
    {
        get
        {
            return getNum(); // ichki num maydonidan qiymat olib beradi
        }
        set
        {
            setNum(value);  // qiymatni num ga o‘rnatadi
        }
    }

    // Indeksator: berilgan `k` pozitsiyadagi raqamni qaytaradi
    public int this[int k]
    {
        get
        {
            int r = number; // butun son (masalan 12345)
            for (int i = 0; i < k; i++)
            {
                r /= 10; // o‘ngdan kta raqamni kesib tashlaydi
            }
            return r % 10; // hozirgi pozitsiyadagi bitta raqamni chiqaradi
        }
    }
}

// Dastur bajarilishi shu yerda boshlanadi
class InterfaceDemo
{
    static void Main()
    {
        int m = 9; // Biz 10 ta raqam chiqaramiz (indekslar: 9 dan 0 gacha)
        MyClass obj = new MyClass(12345); // Obyekt yaratildi, number = 12345

        // number ichidagi raqamlarni indeksator orqali chiqaramiz
        // m - i = 9, 8, ..., 0 bo‘lib — indeks orqali har bir raqam olinadi
        for (int i = 0; i <= m; i++)
        {
            Console.Write("|" + obj[m - i]); // Har bir raqam | belgisi bilan ajratiladi
        }

        Console.WriteLine("|"); // Oxiriga bitta yopuvchi chiziq
    }
}
