using System;
class MyClass<T>
{
    public T Data;
    public MyClass<T> Next;
    public MyClass(T d)
    {
       Data = d;
        Next = null;
    }
    public MyClass(T d, MyClass<T> n= null)
    {
        Data = d;
        Next = n;
    }
    public void Print()
    {
        MyClass<T> current = this;
        while(current != null)
        {
            Console.Write(current.Data+"--->>>");
            current = current.Next;
        }
        Console.WriteLine("null");
    }
    public int length()
    {
        int count = 0;
        MyClass<T> current = this;
        while(current != null)
        {
            count++;
            current = current.Next;
        }
        return count;
    }
    public void AddLast(T value)
    {
        MyClass<T> newMyClass = new MyClass<T>(value);
        MyClass<T> current = this;
        while(current.Next != null)
        {
            current = current.Next;
        }
        current.Next = newMyClass;
    }
}
class Program
{
    static void Main()
    {
        MyClass<string> birinchi = new MyClass<string>("Bir");
        birinchi.Next = new MyClass<string>("ikki");
        birinchi.Next.Next = new MyClass<string>("uch");
        birinchi.Print();
        Console.WriteLine("Uzuznlik  " + birinchi.length());
        birinchi.AddLast("to'rt");
        birinchi.Print();
        birinchi.AddLast("besh");
        birinchi.Print();
    }
}