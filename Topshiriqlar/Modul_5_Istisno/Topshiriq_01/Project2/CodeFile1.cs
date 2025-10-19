using System;
class Program
{
    static void Main()
    {
        char s = 's';
        while (s != 'y')
        {
            Console.WriteLine("Massiv elementlar sonini kiriting, butun son bo'lsin");
            try
            {
                int size = Int32.Parse(Console.ReadLine());
                int[] arr = new int[size];
                for (int i = 0; i < size; i++)
                {
                    arr[i] = i + 1;
                    Console.Write("|" + arr[i]);
                }
                Console.WriteLine("|");
            }
            catch (FormatException)
            {
                Console.WriteLine("Siz kiritgan qiymat butun son emas!");
            }
            catch(OverflowException)
            {
                Console.WriteLine("manfiy son kiritdingiz, musbat son kiritilin");
            }
            Console.WriteLine("Dastur qayta ishlasinmi? to'xtatish uchun" +
                " <<y>> harfini kiriting");
            s = Char.Parse(Console.ReadLine());

        }
       
    }
}