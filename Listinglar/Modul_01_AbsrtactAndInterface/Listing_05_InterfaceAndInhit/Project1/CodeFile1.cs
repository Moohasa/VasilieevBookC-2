using System;
interface First
{
    int number
    {
        get;
        set;
    }
    int this[int k]
    {
        get;
    }

}
interface Second
{
    void setNum(int n);
    int getNum();
}
interface MyInterface
{
    void show();
}
class MyClass : MyInterface
{
    private int num;
    public MyClass(int n)
    {
        num = n;
        show();
    }
    public void show()
    {
        Console.WriteLine("number xossasi = " +number);
    }
    public void setNum(int n)
    {
        num = n;
    }
    public int getNum()
    {
        return num;
    }
    public int number
    {
        get
        {
            return getNum();
        }
        set
        {
            setNum(value);
        }
    }
    public int this[int k]
    {
        get
        {
            int r = number;
            for (int i = 0; i < k; i++)
            {
                r /= 10;
            }
           return  r % 10;
        }
    }
}
class InterfaceDemo
{
    static void Main()
    {
        MyClass obj = new MyClass(12345);
        for (int i = 0;i <= 9;i++)
        {
            Console.Write("|"+obj[9-i]);
        }
        Console.WriteLine("|");
    }
}