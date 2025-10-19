using System;
using System.Threading;
class Program
{
    static int[] nums = new int[10];
    static object obj = new object();
    static int daraja(int n, int m)
    {
        if (m == 0)
            return 1;

        int res = 1;
        for (int i = 0; i < m; i++)
        {
            res *= n;
        }
        return res;
    }
    static void Main()
    {
        Thread IkkiDarajasi = new Thread(() =>
        {
            for (int i = 0; i < nums.Length; i++)
            {
                int value = daraja(2, i);
                lock (obj)
                {
                    nums[i] = value;
                    Console.WriteLine("Num{0} ga {1} ning {2} darajasi {3}ni yoziga harakat",
                        i, 2, i, value );
                }
                Thread.Sleep(1000);
            }
        });
        Thread UchDarajasi = new Thread(() =>
        {
            for (int i = 0; i < nums.Length; i++)
            {
                int index = nums.Length - 1 - i; 
                int value = daraja(3, i);
                lock (obj)
                {
                    nums[index] = value;
                    Console.WriteLine("Num{0} ga {1} ning {2} darajasi {3}ni yoziga harakat",
                            index, 3, i, value);
                }
                Thread.Sleep(1000);
            }
        });
        IkkiDarajasi.Start();
        UchDarajasi.Start();

        IkkiDarajasi.Join();
        UchDarajasi.Join();
        Console.WriteLine();
        Console.WriteLine("Massiv to'ldirildi. Qiymatlar olindi.  Yakuniy natija:  ");
        for(int i = 0;i < nums.Length;i++)
        {
            Console.Write(nums[i] + "  ");
        }
        Console.WriteLine();

    }
}
// 0 - 4 gacha  bo'lgan indeksga birinchi ikki darajasi yoziladi,
// shunga 3 darajalari qoladi
//4 -9 gavha indeksda esa aksi, 