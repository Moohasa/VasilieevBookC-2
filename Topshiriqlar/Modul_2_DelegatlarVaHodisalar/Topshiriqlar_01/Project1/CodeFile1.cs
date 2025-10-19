using System;
using System.Runtime.Remoting.Channels;
using System.Threading;
delegate int MyDelegate(char c, string t);
class Program
{
    static int BelgiHisoblash(char c, string t)
    {
        int count = 0;
        for(int i = 0; i < t.Length; i++)
        {
            
            if (c == t[i]) count++;
        }
        return count;
    }
    static int BirinchiLokatsiya(char s, string text) 
    {
       int nextnum = 0;
        int[] nums = new int[text.Length];
       for(int i = 0;i < text.Length;i++)
        {
            if (s == text[i])
            {
                nums[nextnum] = i;
                nextnum++;
              
            }
                        
       }
        return (nextnum > 0) ? nums[0] : -1; 
    }
    static void Main()
    {
        MyDelegate md;
        md = BelgiHisoblash;
        Console.WriteLine(md('o',"salom dunyo"));
        MyDelegate md2;
        md2 = BirinchiLokatsiya;
        Console.WriteLine(md('o', "salom dunyo")+" "+md2('o', "salom dunyo"));
        Console.WriteLine(md('o', "salom dunyo") +" " + md2('g', "salom dunyo"));
    }
}