using System;
class Program
{
    static void Main()
    {
        char s = 's';

        while (s != 'y')
        {
            Console.WriteLine("Tenglama  ma'lum (Ax = B)sonlarini kiritning:");

            try
            {
                int A = Int32.Parse(Console.ReadLine()),
                B = Int32.Parse(Console.ReadLine()), x;

                if (A == 0)
                {
                    if (B == 0)
                    {
                        Console.WriteLine("Yechim: Har qanday butun son yechim (cheksiz ko'p).");
                    }
                    else
                    {
                        Console.WriteLine("Yechim yo'q: 0*x = {0} — yechimga ega emas.", B);
                    }
                }
                else
                {
                    // Faqat qoldiqsiz bo'linganda yechim bor
                    if (B % A == 0)
                    {
                         x = B / A;
                        Console.WriteLine("Nomalum x = {0}", x);
                    }
                    else
                    {
                        Console.WriteLine("Yechim yo'q: {0} ni {1} ga qoldiqsiz bo'lib bo'lmaydi.", B, A);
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
            catch (DivideByZeroException)
            {
                Console.WriteLine("Tenglama cheksiz yechimga ega!");
            }

            Console.WriteLine("Dasturni tugatish uchun <<y>> harfini kiriting");
            s = Console.ReadKey().KeyChar; // Xavfsiz o'qish
            Console.WriteLine(); // Yangi qator
        }

        Console.WriteLine("Dastur tugadi.");
    }
}