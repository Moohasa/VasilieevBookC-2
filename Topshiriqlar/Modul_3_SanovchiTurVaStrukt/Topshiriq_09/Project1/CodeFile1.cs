using System;
struct MyStruct
{
    private int value;
    private int index;
     public MyStruct(int n, int m)
    {
        value = n; index = m;
    }
    public static MyStruct maxNum(int[] arg)
    {
        if (arg == null)
            throw new ArgumentException("Massiv bo'sh");

        int maxNum = 0;
        int indexNum = 0;
        for (int i =0; i < arg.Length; i++)
        {
            if(arg[i] > maxNum)
            {
                maxNum = arg[i];
                indexNum = i;
            }

        }
        return new MyStruct(maxNum, indexNum);
    }
    public static MyStruct minNum(int[] arg)
    {
        if (arg == null)
            throw new ArgumentException("Massiv bo'sh");

        int minNum = arg[0];
        int indexNum = 0;
        for (int i = 0; i < arg.Length; i++)
        {
            if (arg[i] < minNum)
            {
                minNum = arg[i];
                indexNum = i;
            }

        }
        return new MyStruct(minNum, indexNum);
    }
    public void show()
    {
        Console.WriteLine("Maksimal(yoki minimal) qiymat: {0}, uning indeksi:  {1} ",
            value, index);
    }

}
class Program
{
    static void Main()
    {
        int[] nums = { 45, 61, 55, 34, 21, 99, 1, 53, 23, 41 };

        MyStruct max = MyStruct.maxNum(nums);
        max.show();

        MyStruct min = MyStruct.minNum(nums);
        min.show();
        
    }
}