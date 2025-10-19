// 1-INTERFACE
using System;

interface IFirst
{
    int Value { get; set; }         // Property
    char this[int index] { get; set; }  // Indexer
    void Show();                    // Method
}

// 2-INTERFACE
interface ISecond
{
    int Value { get; set; }
    char this[int index] { get; set; }
    void Show();
}

// ABSTRACT CLASS
abstract class Base
{
    protected char[] data;   // Ichki massiv

    public abstract int Value { get; set; }
    public abstract char this[int index] { get; set; }
    public abstract void Show();
}
class MyClass : Base, IFirst, ISecond
{
    private int value;

    public MyClass(string text)
    {
        data = text.ToCharArray();  // Matnni massivga aylantiramiz
    }

    // Umumiy (Base dan override)
    public override int Value
    {
        get { return value; }
        set { this.value = value; }
    }

    public override char this[int index]
    {
        get { return data[index]; }
        set { data[index] = value; }
    }

    public override void Show()
    {
        Console.WriteLine("Base class orqali: " + new string(data));
    }

    // IFirst.show
    void IFirst.Show()
    {
        Console.WriteLine("IFirst orqali: " + new string(data));
    }

    // ISecond.show
    void ISecond.Show()
    {
        Console.WriteLine("ISecond orqali: " + new string(data));
    }

    // IFirst.Value (agar kerak bo‘lsa alohida yozish mumkin)
    // ISecond.Value (agar kerak bo‘lsa alohida yozish mumkin)
}
class Program
{
    static void Main()
    {
        MyClass obj = new MyClass("Salom");

        IFirst A = obj;
        ISecond B = obj;

        obj.Show();     // Base orqali
        A.Show();       // IFirst orqali
        B.Show();       // ISecond orqali

        obj.Value = 10;
        Console.WriteLine(obj[1]);  // Indeks orqali
        obj[1] = 'E';
        obj.Show();     // O‘zgargan holatini ko‘rish
    }
}
