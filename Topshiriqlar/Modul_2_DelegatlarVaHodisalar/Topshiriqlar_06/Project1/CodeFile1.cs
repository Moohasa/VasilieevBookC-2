using System;
delegate string NextDay();
class Program
{
    static void Main()
    {
        string[] days =
        {
            "Dushanba",
            "Seshanba",
            "Chorshanba",
            "Payshanba",
            "juma",
            "Shanba",
            "Yakshanba"
        };
        int a = 0;
        NextDay nextday = () =>
        {
            string today = days[a];
            a = (a + 1) % 7;
            return today;

        };
        Console.WriteLine(nextday());
        Console.WriteLine(nextday());
        Console.WriteLine(nextday());
        nextday();
        nextday();
        nextday();
        Console.WriteLine(nextday());
        Console.WriteLine(nextday());
    }
}