using System;
class MyException : Exception
{
    private char[] alphabit;

    public MyException(int size = 26) : base("Foydalanuvchi tomonidan yaratilgan xato")
    {
     
        if (size <= 0) size = 1;
        if (size > 26) size = 26;

        alphabit = new char[size];
        for (int i = 0; i < alphabit.Length; i++)
        {
            alphabit[i] = (char)('A' + i);
        }
    }

    public override string ToString()
    {
        string txt = Message + $", Xato kodi: {alphabit.Length}\n";
        txt += "Massiv: ";
        for (int i = 0; i < alphabit.Length; i++)
        {
            txt += "|" + alphabit[i];
        }
        txt += "|";
        return txt;
    }
}
class Program
{
    static void Main()
    {
        try
        {
            throw new MyException(7);           
        }
        catch(Exception e)
        {
            Console.WriteLine(e);
        }
    }
}