// kvadrat tenglamani yechish
using System;


class Program
{
    static double pow(double num)
    {
        return num * num;
    }
    static void Main()
    {
        char s = 's';

        while (s != 'y')
        {
            Console.WriteLine("Kvadrat tenglama: Ax² + Bx + C = 0 ni malum xadlarini kiritinhg ");

            try
            {
                double A = Double.Parse(Console.ReadLine()),
                B = Double.Parse(Console.ReadLine()),
                C = Double.Parse(Console.ReadLine()), x1, x2;

                if (A == 0)
                {
                    if (B == 0)
                    {
                        if (C == 0)
                        {
                            Console.WriteLine("Har qanday son yechim");
                        }
                        else
                        {
                            Console.WriteLine("Yechimga ega emas");
                        }
                    }
                    else
                    {
                        x1 = -C / B;
                        Console.WriteLine("Chiziqli tenglama ychimi: x = {0}",
                            x1);
                    }
                }
                else
                {

                    double D = pow(B) - 4 * A * C;
                    if (D < 0)
                    {
                        Console.WriteLine("Haqiqiy ildizga ega emas");
                    }
                    else if (D == 0)
                    {
                        x1 = -B / (2 * A);
                        Console.WriteLine("Tenglama bitta yechimga ega, x = {0}",
                            x1);
                    }
                    else
                    {
                        double sqrtD = Math.Sqrt(D);
                        x1 = (-B + sqrtD) / (2 * A);
                        x2 = (-B - sqrtD) / (2 * A);
                        Console.WriteLine("Ikki ildiz: " +
                            "\nx1 = {0};" +
                            "\nx2 = {1}", x1, x2);
                    }
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Xato: Butun son kiriting!");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Xato: Juda katta son kiritdingiz!");
            }
          
            Console.WriteLine("Dasturni tugatish uchun <<y>> harfini kiriting");
            s = Console.ReadKey().KeyChar; // Xavfsiz o'qish
            Console.WriteLine(); // Yangi qator
        }

        Console.WriteLine("Dastur tugadi.");
    }
}