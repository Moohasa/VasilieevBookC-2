using System;
struct MyStruct
{
    private int a, b, c;

    public MyStruct(int a)
    {
        this.a = a;
        b = 20;
        c = 30;
    }
    public MyStruct(int a, int b)
    {
        this.a = a;
        this.b = b;
        c = 31;
    }
    public MyStruct(int a, int b, int c)
    {
        this.a = a; this.b= b; this.c = c;
    }
    public int Max
    {
        get
        {
            int max = a;
            if(b > max)
                max = b;
            if(c > max)
                max = c;
            return max;
        }
        set
        {
            if (a >= b && a >= c) a = value;
            else if (b >= a && b >= c) b = value;
            else c = value;
        }

    }
    public int Min
    {
        get
        {
           int min = a; 
            if (b < min)
                min = b;
            if(c < min) 
                min = c;
            return min;
        }
        set
        {
            if (a <= b && a <= c) a = value;
            else if (b <= a && b <= c) b = value;
            else c = value;
        }
    }
    public void show()
    {
        Console.WriteLine(a + " " + b + " " + c);
    }

}
class Program
{
    static void Main()
    {
        MyStruct A = new MyStruct(10);
        A.show();   
        Console.WriteLine("Max: " + A.Max); 
        Console.WriteLine("Min: " + A.Min); 
        A.Max = 40;
        A.Min = 0;
      //  A.show();
        Console.WriteLine("Max: " + A.Max); 
        Console.WriteLine("Min: " + A.Min); 
        MyStruct B = new MyStruct(11,21);
        B.show();
        Console.WriteLine("Max: " + B.Max); 
        Console.WriteLine("Min: " + B.Min);
        B.Max = 41; B.Min = 1;
        Console.WriteLine("Max: " + B.Max); 
        Console.WriteLine("Min: " + B.Min); 
        MyStruct C = new MyStruct(12,22, 32);
        C.show();
        Console.WriteLine("Max: " + C.Max); 
        Console.WriteLine("Min: " + C.Min);
        C.Max = 42; C.Min = 2;
        Console.WriteLine("Max: " + C.Max); 
        Console.WriteLine("Min: " + C.Min); 
    }
}