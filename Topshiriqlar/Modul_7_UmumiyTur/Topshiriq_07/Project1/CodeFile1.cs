using System;
class Program
{
    static void SortMinToMax<T>(T[] arr) where T : IComparable<T>
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            for (int j = 0; j < arr.Length - 1 - i; j++)
            {
                if (arr[j].CompareTo(arr[j + 1]) > 0)
                {
                    // Almashtirish
                    T temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
    }
    static void SortMaxToMin<T>(T[] arr) where T : IComparable<T>
    {
        for (int i = 0; i < arr.Length - 1; i++)
        {
            for (int j = 0; j < arr.Length - 1 - i; j++)
            {
                if (arr[j].CompareTo(arr[j + 1]) < 0)
                {
                    // Almashtirish
                    T temp = arr[j];
                    arr[j] = arr[j + 1];
                    arr[j + 1] = temp;
                }
            }
        }
    }
    static void Main()
    {
        int[] numbers = { 64, 34, 25, 12, 22, 11, 90 };
        SortMinToMax(numbers);
        Console.WriteLine(string.Join(", ", numbers)); 
        SortMaxToMin(numbers);    
        Console.WriteLine(string.Join(", ", numbers));


        string[] words = { "banana", "apple", "cherry" };
        SortMinToMax(words);
        Console.WriteLine(string.Join(", ", words)); 
        SortMaxToMin(words);
        Console.WriteLine(string.Join(", ", words));

        double[] values = { 3.14, 1.41, 2.71 };
        SortMinToMax(values);
        Console.WriteLine(string.Join(", ", values));
        SortMaxToMin(values);
        Console.WriteLine(string.Join(", ", values));
    }
}