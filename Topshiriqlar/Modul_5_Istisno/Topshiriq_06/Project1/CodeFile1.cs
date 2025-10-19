using System;

class Program
{
  
    static void ToqYokiJuft(int a)
    {
        if (a % 2 == 0)
            throw new ArithmeticException("Siz kiritgan son juft son");
        else
            throw new OverflowException("Siz toq son kiritdingiz");
    }

    static void Main()
    {
        char s = 's';

        while (s != 'y')
        {
            try
            {
                Console.WriteLine("Iltimos butun son kiriting:");
                int num = Int32.Parse(Console.ReadLine());
                ToqYokiJuft(num); // Bu yerda istisno tashlanadi
            }
          
            catch (Exception e)
            {
                if (e is FormatException)
                    Console.WriteLine("Siz butun son kiritmadiz! Iltimos butun son kiriting");
                Console.WriteLine(e.Message); // "juft son" xabari
            }
            
            Console.WriteLine("Dasturni tugatish uchun <<y>> harfini kiriting");
            s = Console.ReadKey().KeyChar;
            Console.WriteLine(); // yangi qator
        }

        Console.WriteLine("Dastur tugadi.");
    }
}