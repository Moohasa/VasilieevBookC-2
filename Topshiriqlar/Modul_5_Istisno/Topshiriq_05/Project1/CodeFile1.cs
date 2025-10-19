using System;


class Program
{
    static int findIndex(int[]arr, int value)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            if(arr[i] == value)
                return i;
        }
        throw new Exception($"Massivda {value} qiymati topilmadi");
    }
    static void Main()
    {
        char s = 's';

        int[] nums = { 1, 3, 5, 7, 9, 11 };

        while (s != 'y')
        {
            try
            {
                Console.WriteLine("Iltimos qidirilayotgan sonni kiriting");
                int searchNum = Int32.Parse(Console.ReadLine());
                int index =  findIndex(nums, searchNum);
                Console.WriteLine("Kiritgan son massivda {0} indexda mavjud ", index);
                
            }
            catch (FormatException)
            {
                Console.WriteLine("Iltimos butun son kiriting");
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
           

            Console.WriteLine("Dasturni tugatish uchun <<y>> harfini kiriting");
            s = Console.ReadKey().KeyChar; // Xavfsiz o'qish
            Console.WriteLine(); // Yangi qator
        }

        Console.WriteLine("Dastur tugadi.");
    }
}