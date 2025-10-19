using System;
struct MyStruct
{
    public int num;
    public string txt;
    public char symb;
    public MyStruct(int n, string t, char s)
    {
        num = n; txt = t; symb = s;
    }
    public MyStruct (int n, string t)  
    {
        num = n; txt = t;  symb = 'B';
    }
    public MyStruct(string t)
    {
        txt = t;
        num = 300;
        symb = 'C';
    }
    public void show()
    {
        Console.WriteLine(txt + "-->" + num + "-->" + symb);
    }

}
class Program
{
    static void Main()
    {
        MyStruct A = new MyStruct(100, "Birinchi Struktura", 'A');
        A.show();
        MyStruct B = new MyStruct(200, "Ikkinchi Struktura");
        B.show();
        MyStruct C = new MyStruct("Uchinchi Struktura");
        C.show();
    }
}