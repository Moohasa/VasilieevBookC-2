// System nomlar fazosini ulash: Random, Console, string, massivlar uchun kerak
using System;

// Klass nomi: "Yana ko'proq umumiy metodlar"
class MuchMoreMethDemo
{
    // UMUMIY METOD: TURDAGI MASSIVNI EKRANGA CHIQARISH
    // Barcha elementlarni | belgisi orqali ajratib chiqaradi
    static void show<T>(T[] arr)
    {
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write("|" + arr[i]);  // Har bir element oldiga "|"
        }
        Console.WriteLine("|"); // Oxiriga "|" va yangi qator
    }

    // UMUMIY METOD: n uzunlikdagi T turidagi massiv yaratish
    // Lekin: massiv elementlari hali qiymat olmagan (default qiymatda)
    static T[] create<T>(int n)
    {
        T[] arr = new T[n];   // Yangi massiv, lekin barcha elementlar 'default(T)'
        return arr;           // default(int) = 0, default(string) = null, default(char) = '\0'
    }

    // UMUMIY METOD: Massivni bitta qiymat bilan to'ldirish
    // Barcha elementlarga 'b' qiymati beriladi
    static void fill<T>(T[] a, T b)
    {
        for (int i = 0; i < a.Length; i++)
        {
            a[i] = b;  // Har bir elementga 'b' qiymati
        }
    }

    // UMUMIY METOD: Massivdan tasodifiy element olish
    // Random obyekti orqali indeks tanlanadi
    static T getRand<T>(T[] a, Random rnd)
    {
        return a[rnd.Next(a.Length)];
        // rnd.Next(a.Length) -> 0 dan (length-1) gacha tasodifiy son
        // a[...] -> shu indeksdagi element
    }

    // DASTURNI BOSHLASH
    static void Main()
    {
        // Tasodifiy son generatori
        Random rnd = new Random();

        // Turli turlardagi tayyor massivlar
        string[] A = { "Bir", "Ikki", "uch" };
        int[] B = { 2, 3, 5, 8, 13, 21 };         // Fibonachchi sonlari
        char[] C = { 'c', 'h', 'a', 'r', 'l', 'i' };

        // show<T> metodi orqali massivlarni chiqaramiz
        show(A);  // T = string
        show(B);  // T = int

        // Matn
        Console.WriteLine("Tasodifiy sonlar");

        // 11 marta: B massividan tasodifiy element olib, ekranga chiqaramiz
        for (int i = 0; i <= 10; i++)  // i=0 dan 10 gacha — jami 11 marta
        {
            Console.Write(getRand(B, rnd) + " ");
        }
        Console.WriteLine(); // Yangi qator

        // YANGI: char massiv yaratamiz — 6 ta elementli
        char[] symbs = create<char>(6);

        // Barcha elementlarni 'W' harfi bilan to'ldiramiz
        fill(symbs, 'W');

        // Natijani ko'ramiz
        show(symbs);  // |W|W|W|W|W|W|

        // YANA: 7 ta elementli int massiv yaratamiz
        int[] nums = create<int>(7);

        // Barcha elementlarni 3 raqami bilan to'ldiramiz
        fill(nums, 3);

        // Ko'rsatamiz
        show(nums);   // |3|3|3|3|3|3|3|
    }
}

/*|Bir|Ikki|uch|
|2|3|5|8|13|21|
Tasodifiy sonlar
13 3 21 8 2 13 5 21 8 3 13 
|W|W|W|W|W|W|
|3|3|3|3|3|3|3|*/