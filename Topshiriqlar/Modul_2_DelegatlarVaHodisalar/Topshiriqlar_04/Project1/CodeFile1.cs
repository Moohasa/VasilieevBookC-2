using System;
delegate int DelegatDaraja(int x);
class MyClass
{
    public DelegatDaraja md;
    //public MyClass(DelegatDaraja m)
    //{
    //    md = m;
    //}
    public DelegatDaraja this[int k]
    {
      get
        {
            // k son darajasi uchun delegatni qaytarish
            return (int x) =>
            {
                int result = 1;
                for (int i = 0; i < k; i++)
                    result *= x;
                return result;
            };
        }
    }
}
class Program
{
    static void Main()
    {
        DelegatDaraja md;
        MyClass obj = new MyClass();

        Console.WriteLine(obj[2]);

        for (int i = 1; i < 9; i++)
        {
            Console.Write("{0}  =   {1}   {2}\n", i, obj[i](2), obj[i](3));
        }
        Console.WriteLine();
    }
}