using System;
class Program
{
    static void shift<T>(T[] arr)
    {
        if (arr == null)
            return;
        T oxirgiElmnt = arr[arr.Length - 1];

        for (int i = arr.Length - 1; i >0; i--)
        {
            arr[i] = arr[i-1];
           // Console.Write(arr[i] + "|");
        }
        // Console.WriteLine("|");
        arr[0] = oxirgiElmnt;
        
    }
    static void printArr<T>(T[] arr)
    {
        for (int i = 0;  i < arr.Length; i++)
        {
            Console.Write(arr[i]+"|");
        }
        Console.WriteLine();
    }
    static void Main()
    {
        string[] texts = { "Bir", "ikki", "uch", "To'rt" };
        char[] symbs = { 'A', 'B', 'C', 'D', 'F' };
        int[] nums = { 1, 2, 3, 4, 5, 6, 7 };

        printArr(texts);
        shift(texts);
        printArr(texts);
        printArr(symbs);
        shift(symbs);
        printArr(symbs);
        printArr(nums);
        shift(nums);
        printArr(nums);
    }
}