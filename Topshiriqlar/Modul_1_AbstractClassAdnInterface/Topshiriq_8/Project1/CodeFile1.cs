using System;
interface First
{
    string Text
    {
        get;
    }

}
interface Second
{
    string Text { get; }
}
class MyClass:First,Second
{
    public string text;
    public MyClass()
    {
        
    }
    public string Text
    {
        get
        {
            text = "Bu MyClass xossasi";
            return text;
        }
    }
    string First.Text
    {
        get
        {
            text = "Bu First interfaci xossasi";
            return text;
        }
    }
    string Second.Text
    {
        get
        {
            text = "Bu Second Interfaci xossasi";
            return text;
        }
    }
}
class Program
{
    static void Main()
    {
        MyClass A = new MyClass();
        First A1 = A;
        Second A2 = A;
        Console.WriteLine(A.Text);
        Console.WriteLine(A1.Text);
        Console.WriteLine(A2.Text);
    }
}