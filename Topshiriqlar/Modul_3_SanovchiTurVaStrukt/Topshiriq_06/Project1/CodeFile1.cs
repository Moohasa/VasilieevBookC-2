using System;
struct Nuqta
{
    public int X, Y;
    public Nuqta(int a, int b) {  X = a; Y = b; }

    public static Nuqta operator+(Nuqta a, Nuqta b)
    {
        return new Nuqta(a.X + b.X, a.Y + b.Y);
    }
    public static Nuqta operator-(Nuqta a, Nuqta b)
    {
        return new Nuqta(a.X-b.X, a.Y-b.Y);
    }
    public static Nuqta operator*(Nuqta a, Nuqta b)
    {
        return new Nuqta(a.X*b.X, a.Y*b.Y);
    }
    public static int operator +(Nuqta a)
    {
        return a.X > a.Y ? a.X : a.Y;
    }
    public static int operator-(Nuqta a)
    {
        return a.X < a.Y ? a.X : a.Y;
    }

    public void show()
    {
        Console.WriteLine("X =  "+X+" Y = "+Y);
    }
}
class Program
{
    static void Main()
    {
        Nuqta A = new Nuqta(5,8);
        A.show();
        Nuqta B = new Nuqta(2,3);
        B.show();
        Nuqta C = A + B;
        C.show();
        Nuqta D = A - B;
        D.show();
        Nuqta E = A * B;
        E.show();
        Console.WriteLine(+A + " " + +B + " " + +C + " " + +D + " " + +E);
        Console.WriteLine(-A + " " + -B + " " + -C + " " + -D + " " + -E);
    }
}