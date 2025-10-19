// System nomlar fazosini ulash: Console, string, int kabi turlar uchun kerak
using System;

// UMUMIY DELEGAT: MD<T>
// T turidagi massiv qabul qiladi, T qiymat qaytaradi
// Lekin: faqat value type (struct) lar uchun!
delegate T MD<T>(T[] arg) where T : struct;
// ✅ CHEKLOV: T faqat qiymat turi (int, char, double, bool, DateTime) bo'lishi mumkin
// ❌ T = string, object, User — ishlamaydi

// Asosiy dastur klassi
class GenDelegateRestDemo
{
    // Generik metod: massivning BIRINCHI elementini qaytaradi
    // Cheklov: T faqat struct bo'lishi kerak
    static T First<T>(T[] t) where T : struct
    {
        return t[0];  // Birinchi element
    }

    // Generik metod: massivning OXIRGI elementini qaytaradi
    // Lekin: bu yerda where T : struct YO'Q — nega?
    // Javob: delegatda allaqachon cheklov bor → MD<T> faqat struct qabul qiladi
    static T Last<T>(T[] t)
    {
        return t[t.Length - 1];  // Oxirgi element
    }

    // Oddiy statik metod: faqat int[] uchun
    // Bu metod MD<int> ga mos keladi: int[] qabul qiladi, int qaytaradi
    static int MaxVal(int[] a)
    {
        int val = a[0];
        for (int i = 1; i < a.Length; i++)
        {
            if (val < a[i])
                val = a[i];
        }
        return val;  // Eng katta qiymat
    }

    // Dastur boshlanishi
    static void Main()
    {
        // 1. Delegat: MD<int> → int[] qabul qiladi, int qaytaradi
        // First<int> metodi MD<int> ga mos keladi
        MD<int> A = First<int>;

        // 2. MD<char> → char[] qabul qiladi, char qaytaradi
        // Last<T> metodi ham MD<T> ga mos keladi (chunki T : struct)
        MD<char> B = Last;

        // 3. MD<int> → int[] qabul qiladi, int qaytaradi
        // MaxVal ham shunday qiladi → mos keladi
        MD<int> C = MaxVal;

        // Endi chaqiramiz:

        // A(new int[]{10,7,3,1}) → First<int>(...) → 10
        int x = A(new int[] { 10, 7, 3, 1 });

        // B(new char[]{'A','C','F'}) → Last(...) → 'F'
        char y = B(new char[] { 'A', 'C', 'F' });

        // C(new int[]{1,7,2,5,11,9,3,6}) → MaxVal(...) → 11
        int z = C(new int[] { 1, 7, 2, 5, 11, 9, 3, 6 });

        // Natijani chop etamiz
        Console.WriteLine("Qiymatlar:  {0} {1} va {2}", x, y, z);
    }
}