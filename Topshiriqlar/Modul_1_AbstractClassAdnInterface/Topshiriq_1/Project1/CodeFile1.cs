using System;

abstract class Base
{
    // Himoyalangan massiv, unga faqat shu klass va meros olgan klasslar kirish huquqiga ega
    protected int[] nums;

    // O'qish uchun mo'ljallangan xususiyat: massiv uzunligini qaytaradi
    public int length
    {
        get { return nums.Length; }
    }

    // Konstruktor: massiv o'lchamini qabul qilib, yangi massiv yaratadi
    public Base(int n)
    {
        nums = new int[n];
    }

    // Indeksator: massiv elementlariga o'qish va yozish uchun abstrakt metodlar
    public abstract int this[int k] { get; set; }

    // Abstrakt metod: massivni konsolga chiqarish uchun
    public abstract void show();
}

class MyClass : Base
{
    // Konstruktor: bazaviy klass konstruktorini chaqiradi va massivni yaratadi
    public MyClass(int n) : base(n) { }

    // Indeksatorni qayta yozish: massiv elementlariga o'qish va yozishni ta'minlaydi
    public override int this[int k]
    {
        get { return nums[k]; }
        set { nums[k] = value; }
    }

    // Massiv elementlarini konsolga chiqarish usuli
    public override void show()
    {
        Console.WriteLine("Num massivi elementlari:");
        for (int i = 0; i < nums.Length; i++)
        {
            Console.Write(" " + nums[i]);
        }
        Console.WriteLine();
    }
}

class Program
{
    static void Main()
    {
        Random rnd = new Random();

        // Foydalanuvchidan massiv o'lchamini so'rash
        Console.Write("Massiv o'lchamini kiriting: ");
        MyClass A = new MyClass(Convert.ToInt32(Console.ReadLine()));

        // Boshlang'ich holatda massivni ko'rsatish (elementlar hali 0)
        A.show();

        // Massiv elementlarini tasodifiy sonlar bilan to'ldirish
        for (int i = 0; i < A.length; i++)
        {
            A[i] = rnd.Next(1, 100);
        }

        // To'ldirilgan massivni ko'rsatish
        A.show();

        // Massivning 3-elementini konsolga chiqarish
        Console.WriteLine("A[3] = " + A[3]);

        // Massivning 4-elementiga qiymat berish
        A[4] = 5;

        // O'zgartirilgan massivni ko'rsatish
        A.show();
    }
}
