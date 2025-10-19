using System;
class Program
{
    static T Max<T>(T[] arr)where T : IComparable<T>
    {
        T max = arr[0];
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i].CompareTo(max) > 0)
                max = arr[i];
        }
        return max;
    }
    static T Min<T>(T[] arr) where T : IComparable<T>
    {
        T min = arr[0];
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i].CompareTo(min) < 0)
                min = arr[i];
        }
        return min;
    }
    static void Main()
    {
        int[] nums = { 33, 44, 55, 66, 7778, 8, 654 };
        string[] texts = { "Matnlar", "so'zlar", "hamma" };
        double[] values = { 3.14, 2.13, 6.14, 33.0 };

        Console.WriteLine("Masssivlar ichidagi kattalari\n" +
            "nums:  katta = {0}, kichik = {1}\n"
            +"texts: katta = {2}, kichik = {3}\n"
            +"values: katta = {4}, kichik = {5}",
            Max(nums), Min(nums), Max(texts),Min(texts), Max(values), Min(values));
    }
}