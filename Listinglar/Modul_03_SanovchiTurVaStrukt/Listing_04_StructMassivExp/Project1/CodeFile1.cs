using System;
struct MyStruct
{
    public int code;
}
class StructArrayDemo
{
    static void Main()
    {
        int size = 7;
        MyStruct[] A = new MyStruct[size];
        for (int i = 0; i < size; i++)
        {
            A[i].code = 2 * i + 1;
            Console.Write("|" + A[i].code);
        }
        Console.WriteLine("|");
    }
}