using System;
enum HaftaKunlar
{
    Dushanba = 0,
    Seshanba = 1,
    Chorshanba = 2,
    Payshanba = 3,
    Juma = 4,
    Shanba = 5,
    Yakshanba = 6
}
class Program
{
    static HaftaKunlar raqamdanKunga(int son)
    {
        int index = son % 7;
        if (index < 0)
            index += 7;
        return (HaftaKunlar)index;
    }
    static int minFarq(HaftaKunlar k1, HaftaKunlar k2)
    {
        int farq = Math.Abs((int)k1 - (int)k2);
        return Math.Min(farq, 7 - farq);
    }
    static void Main()
    {
        Console.WriteLine(raqamdanKunga(Convert.ToInt32(Console.ReadLine())));
        Console.WriteLine(raqamdanKunga(Convert.ToInt32(Console.ReadLine())));
        Console.WriteLine(raqamdanKunga(Convert.ToInt32(Console.ReadLine())));

        Console.WriteLine(minFarq(HaftaKunlar.Dushanba, HaftaKunlar.Juma));
        Console.WriteLine(minFarq(HaftaKunlar.Yakshanba, HaftaKunlar.Dushanba));
    }
}
