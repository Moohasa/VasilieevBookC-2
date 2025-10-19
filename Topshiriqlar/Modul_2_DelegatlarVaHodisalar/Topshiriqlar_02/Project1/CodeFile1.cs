using System;

delegate void SymbsDelegate(char c);

class MyClass
{
    private char symb;

    public void SetSymbol(char c)
    {
        symb = c;
    }

    public void ShowSymbol()
    {
        Console.Write(symb + " ");
    }
}

class Program
{
    static void Main()
    {
        int length = 5;
        MyClass[] symbolsArray = new MyClass[length];

        for (int i = 0; i < length; i++)
        {
            symbolsArray[i] = new MyClass();
        }

        SymbsDelegate sym = null;

        for (int i = 0; i < length; i++)
        {
            sym += symbolsArray[i].SetSymbol;
        }

        sym('A'); // Barcha obyektlarga 'A' qiymati berildi

        for (int i = 0; i < length; i++)
        {
            symbolsArray[i].ShowSymbol();
        }

        Console.WriteLine();
    }
}
