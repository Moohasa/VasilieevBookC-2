using System;
using System.Threading;
class Program
{
    static int[] nums = new int[20];
    static void makeArr(int[] arr)
    {
        Random rnd = new Random();
        for (int i = 0; i < arr.Length; i++)
        {
            arr[i] = rnd.Next(1, 99);
        }
    }
    static void printArr(int[] arr)
    {
        for (int i = 0;i < arr.Length;i++)
        {
            Console.Write(arr[i]+ "  ");
        }
        Console.WriteLine();
    }
    static int Max(int[] arr)
    {
        int max = 0;
        for(int i = 0;i<arr.Length; i++)
        {
            if (arr[i] > max)
                max = arr[i];
        }
        return max;
    }
    static int Min(int[]arr)
    {
        int min = arr[0];
        for(int i = 0; i<arr.Length; i++)
        {
            if (arr[i] < min) 
                min = arr[i];
        }
        return min;
    }
    static void Ajratuvchi()
    {
        Console.WriteLine("---------------------------------------");
    }
    static void run(int[]arr)
    {
        
        Console.WriteLine("Yordamchi oqim massivdagi eng kichik sonni aniqlayapdi");
        int min =  Min(arr);
        Thread.Sleep(1500);
        Console.WriteLine("Yrodamchi oqim eng kichik sonni aniqladi\n" +
            "eng kichik son teng = {0} ga", min);
        Ajratuvchi();
    }
    static void run2(int[] arr)
    {

        Console.WriteLine("Yordamchi oqim massivdagi eng katta sonni aniqlayapdi");
        int max = Max(arr);
        Thread.Sleep(2500);
        Console.WriteLine("Yorodamchi oqim eng katta sonni aniqladi\n" +
            "eng katta son teng = {0} ga", max);
        Ajratuvchi();
    }
    static void Main()
    {
        makeArr(nums);
        
        Thread yorOqim1 = new Thread(() =>
        {
            run(nums);
        });
        Thread yorOqim2 = new Thread(() =>
        {
            run2(nums);
        });
        yorOqim1.Start();
        yorOqim2.Start();

        yorOqim1.Join();
        yorOqim2.Join();
     
        Console.WriteLine("Tekshiruv uchun massiv tarkibi");
        printArr(nums);
    }
    
}