using System;
using System.Runtime.InteropServices;
struct MyStruct
{
    public char[] matnBelgilar;
    public MyStruct(string matn)
    {
        matnBelgilar = matn.ToCharArray();
    }
    public MyStruct(int length, char s)
    {
       matnBelgilar = new char[length];
        for(int i = 0; i < length; i++)
        {
            matnBelgilar[i] = s;
        }

    }
    public char this[int k]
    {
        get { return matnBelgilar[k];}
        set {  matnBelgilar[k] = value; }

    }
    public void teskariMatn()
    {
        int length = matnBelgilar.Length;
        for (int i = 0; i < length / 2; i++)
        {
            char temp = matnBelgilar[i];
            matnBelgilar[i] = matnBelgilar[length - 1 - i];
            matnBelgilar[length - 1 - i] = temp;
        }
    }
    public override string ToString()
    {
        string result = "";

        foreach (char c in matnBelgilar)
        {
            result += $"{c}({(int) c})";

        }
        
       // teskariMatn();
        return result;
    }

}
class Program
{
    static void Main()
    {
        MyStruct A = new MyStruct("Salom");
        Console.WriteLine(A);
        A.teskariMatn();
        Console.WriteLine(A);

        Console.WriteLine("______________");

        MyStruct B = new MyStruct(7, ' ');
        B[0] = 'A'; B[1] = 's'; B[2] = B[1]; B[3] = 'a'; B[4] = 'l';
        B[5] = 'o'; B[6] = 'm';
        Console.WriteLine(B);
        B.teskariMatn();
        Console.WriteLine(B);
    }
}