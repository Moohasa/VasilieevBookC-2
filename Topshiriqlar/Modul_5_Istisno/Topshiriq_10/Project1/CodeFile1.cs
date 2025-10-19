using System;

class MyClass
{
    private byte[] bayt;
    public MyClass (int size)
    {
        bayt = new byte[size];
    }
    public int this[int i]
    {
        get
        {
            if(i > bayt.Length)
                throw new IndexOutOfRangeException("Siz massiv hajmidan katta" +
                    "sonni kiritdingiz");
            return bayt[i];
        }
        set
        {

            if (i > bayt.Length)
                throw new IndexOutOfRangeException("Siz massiv hajmidan katta" +
                    "sonni kiritdingiz");
            try
            {
                checked
                {
                    bayt[i] = (byte)value;
                }
            }
            catch (OverflowException)
            {
                bayt[i] = 255;
            }
        }
    }
}
class Program
{
    static void Main()
    {
        MyClass myClass = new MyClass(60);

        // To'g'ri qiymatlarni yozish
        for (int i = 0; i < 60; i++)
        {
            myClass[i] = i * 5;
            Console.Write(myClass[i] + " ");
        }
        Console.WriteLine();

        // Xavfli indeks — try-catch bilan
        try
        {
            myClass[100] = 5 * 100;
            Console.WriteLine("myClass[100] = " + myClass[100]);

        }
        catch (IndexOutOfRangeException e)
        {
            Console.WriteLine("Xato: " + e.Message);
        }
    }
}