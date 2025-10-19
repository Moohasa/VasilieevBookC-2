using System;
using System.Text;
class MyClass<T>
{
    private T Qiymat;
    public T qiymat
    {
        get
        {
            return Qiymat;
        }
        set
        {
            Qiymat = value;
        }

    }
    public MyClass(T ut)
    {
        qiymat = ut;
    }
}
class Program
{
    static void Main()
    {
        MyClass<int> BSon = new MyClass<int>(25);
        Console.WriteLine("obyekt = "+BSon.qiymat);
        BSon.qiymat = 100;
        Console.WriteLine("obyekt = " + BSon.qiymat);
        MyClass<string> Matn = new MyClass<string>("Salom");
        Console.WriteLine(Matn.qiymat);
        Matn.qiymat += " Dunyo!";
        Console.WriteLine(Matn.qiymat);

    }
}