using System;
struct Matn
{
    public string text;
    public Matn (string t)
    {
        text = t ;
    }
    public Belgi get(int k)
    {
        if (k < 0 || k >= text.Length)
            throw new IndexOutOfRangeException();
        char symb = text[k];
        return new Belgi(symb);
    }

}
struct  Belgi
{
    public char symb;
    public Belgi(char s)
    {
        symb = s;
    }
  
}
class Program
{
    static void Main()
    {
        Matn m = new Matn("Salom");
        Belgi b = m.get(0);
        Console.WriteLine( b.symb);
    }
}
