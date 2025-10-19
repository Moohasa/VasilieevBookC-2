using System;
using System.Threading;
class MyClass
{
    public int[] nums;
    public char[] symbs;
    public MyClass(int nSize, int sSize)
    {
        nums = new int[nSize];
        symbs = new char[sSize];
    }
}
class Program
{
    static Random rnd = new Random();
    static void print(int[] nums)
    {
        for (int i = 0; i < nums.Length; i++)
        {
            Console.Write(nums[i]+"  ");
        }
    }
    static void print(char[] symbs)
    {
        for (int i = 0; i < symbs.Length; i++)
        {
            Console.Write(symbs[i] + "  ");
        }
    }
    static void Main()
    {
        MyClass obj = new MyClass(15, 15);
        Thread symbThr = new Thread(() =>
        {
            for (int i = 0; i < obj.symbs.Length; i++)
            {
                char c = (char)('A' + rnd.Next(0, 26));
                obj.symbs[i] = c;
                Console.WriteLine("Belgilar massivi to'ldirilyapdi: {0} indeksga \'{1}\' qo'shildi",
                    i, c);
                Thread.Sleep(1000);
            }
        });
        Thread numThr = new Thread(() =>
        {
            for (int i = 0; i < obj.nums.Length; i++)
            {
                int n =rnd.Next(1,99);
                obj.nums[i] = n;
                Console.WriteLine("Butun sonlar massivi to'ldirilyapdi: {0} indeksga {1} qo'shildi",
                   i, n);
                Thread.Sleep(1500);
            }
        });
        symbThr.Start();  numThr.Start();
        symbThr.Join();  numThr.Join();
        Console.WriteLine("Massivlar To'ldirildi");
        print(obj.symbs);
        Console.WriteLine();
        print(obj.nums);

    }
}