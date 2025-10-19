using System;
using System.Diagnostics.Eventing.Reader;
class Istisno1 : Exception
{
    public Istisno1(string message) : base(message)
    {

    }
}
class Istisno2 : ApplicationException
{
    public Istisno2 (string message) : base(message)
    {

    }
}
class MyClass
{
    private char[] symbs;
    public MyClass(int size)
    {
        symbs = new char[size];
    }
    public char this[int k]
    {
        get
        {
            if(k < 0)
            {
                throw new Istisno1("Istisno1 klassi xatosi");
            }
            if(k >= symbs.Length)
            {
                throw new Istisno2("Istisno2 klassi xatosi");
            }
            return symbs[k];
        }
        set
        {
            if(k < 0)
                throw new Istisno1("Istisno1 klassi xatosi");
            if (k >= symbs.Length)
                throw new Istisno2("Istisno2 klassi xatosi");
            symbs[k] = value;
        }
    }
}
class Program
{
    static void Main()
    {
        MyClass symbs = new MyClass(30);
        try
        {
            symbs[0] = 'A';
            Console.WriteLine(symbs[0]);
            symbs[50] = 'B';
            Console.WriteLine(symbs[50]);
            symbs[-1] = 'C';
            Console.WriteLine(symbs[-1]);
        }
        
        catch(Istisno1 e)
        {
            Console.WriteLine(e.Message);
        }
        catch (Istisno2 e)
        {
            Console.WriteLine(e.Message);
        }
        catch(Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}