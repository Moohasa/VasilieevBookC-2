using System;
class MyClass
{
    private int[] arr;
    public MyClass (int size)
    {
        arr = new int[size];
    }
    public int this[int k]
    {
        get
        {
            return arr[k];
        }
        set
        {
            arr[k] = value;
        }
    }
}
class Program
{
    static int length(MyClass obj)
    {
        int i = 0; 
        try
        {
            while (true)
            {
                obj[i] = obj[i];
                i++;
            }
        }
        catch (IndexOutOfRangeException)
        {
            return i;
        }
    }
    static void Main()
    {
        MyClass myClass = new MyClass(10);
        int l = length(myClass);

        Console.WriteLine("Massiv elementlari soni = "+l);
        for (int i = 0; i < l; i++)
        {
            myClass[i] = i + 10;
            Console.Write("|" + myClass[i]);
        } 
        Console.WriteLine("|");
    }
}