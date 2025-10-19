using System;
using System.Diagnostics.Eventing.Reader;

class Program
{
    static void Main()
    {
        char s = 's';

        while (s != 'y')
        {
            int max, min, res, rem;
            Console.WriteLine("Sonlarni kiritish");

            try
            {
                int num1 = Int32.Parse(Console.ReadLine());
                int num2 = Int32.Parse(Console.ReadLine());
                if (num1 > num2)
                { max = num1; min = num2; }
                else
                   { max = num2; min = num1; }
                res = (max / min);
                rem = (max % min);
                Console.WriteLine("Natija: bo'linma {0} ga, qoldiq {1} ga teng",
                    res, rem);
                Console.WriteLine("Dasturni tugatish uchun <<y>> nin kiriting");

                s = Char.Parse(Console.ReadLine());
            }
            catch (FormatException)
            {
                Console.WriteLine("Siz butun son kiritmadiz");
            }
            catch(OverflowException)
            {
                Console.WriteLine("Siz juda katta son kiritdiz");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("No'lga bo'linish xatosi");
            }
           
        }

        Console.WriteLine("Dastur tugadi.");
    }
}