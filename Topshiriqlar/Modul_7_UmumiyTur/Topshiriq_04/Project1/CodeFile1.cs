using System;
class MyClass<T>
{
    private T[] arr;
    public MyClass(int a)
    {
        arr = new T[a];
    }
    public T this[int index]
    {
        get
        {
           
            if (index < 0 || index >= arr.Length)
                throw new IndexOutOfRangeException();

            return arr[index];
        }
        set
        {
            if (index < 0 || index >= arr.Length)
                throw new IndexOutOfRangeException();

            arr[index] = value;
        }
    }
}
class Program
{
    static void Main()
    {
        MyClass<int> Bson = new MyClass<int>(10);
        for (int i = 0; i < 10; i++)
        {
            Bson[i] = i + 1;
        }
        MyClass<char> Belgilar = new MyClass<char>(10);
        for(int i = 0;i < 10; i++)
        {
            Belgilar[i] = (char)('A' + i);
        }
        for(int i = 0; i<10; i++)
        {
            Console.WriteLine("index [{0}] Butun son = {1}, Belgilar = {2} ",
                i, Bson[i], Belgilar[i]);
        }
   
    }
}