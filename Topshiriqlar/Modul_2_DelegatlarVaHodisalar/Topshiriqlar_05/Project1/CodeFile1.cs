using System;
delegate int nexFib();
class Program
{
    
    static void Main()
    {
        int a = 1, b = 1;

        nexFib nextfib = () =>
        {
           
            int result = a;
          
            a = b;
            b = result + b;
            return result;
        };
        Console.WriteLine(nextfib());
        Console.WriteLine(nextfib());
        nextfib();
        nextfib();
        Console.WriteLine(nextfib());
        nextfib();
        Console.WriteLine(nextfib());
    }
}
