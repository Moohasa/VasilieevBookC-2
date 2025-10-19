using System;
using System.Runtime.InteropServices;
class MyClass<T>
{
    private T[] Data;
    public MyClass(T[] arr)
    {
        Data = arr;
    }
   
    public static MyClass<T>operator+(MyClass<T> a,  MyClass<T> b)
    {
        T[] res = new T[a.Data.Length + b.Data.Length];
        for(int i = 0;  i < a.Data.Length; i++)
        {
            res[i] = a.Data[i];
            res[a.Data.Length + i] = b.Data[i];
        }
        return new MyClass<T>(res);
    }
    public void print()
    {
        MyClass<T> a = new MyClass<T> (Data);
        for(int i = 0;i < a.Data.Length; i++)
        {
            Console.Write(a.Data[i]);
        }
    }
}
class Program
{
    static void Main()
    {
        MyClass<int> A = new MyClass<int>(new int[]{1,2,3,4,5,6,7 });
        MyClass<int> B = new MyClass<int>(new int[] { 1, 2, 3, 4, 5, 6, 7 });
        MyClass<int> C = A + B;
        C.print();
    }
}