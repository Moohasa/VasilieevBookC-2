using System;
 struct Belgi
{
    public char Symb;
    public Belgi(char s)
    {
        Symb = s;
    }
    public static Belgi[] MatndanMassiv(string text)
    {
        Belgi[] massiv = new Belgi[text.Length];
        for (int i = 0; i < massiv.Length; i++)
        {
            massiv[i] = new Belgi(text[i]);
        }
        return massiv;
    }
    public static string MassivdanMatn(Belgi[] massiv)
    {
        if (massiv == null) return "";
        string result = "";
        foreach (Belgi b in massiv)
        {
            result += b.Symb;
        }
        return result;
    }
}
class Program
{
   
    static void Main()
    {
        string txt = "Salom";
        Belgi[] massiv = Belgi.MatndanMassiv(txt);
        string inTxt = Belgi.MassivdanMatn(massiv);
        Console.WriteLine(txt);
        Console.WriteLine(inTxt);

        Console.WriteLine(txt == inTxt);
    
    }
}