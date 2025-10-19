using System;
delegate double kvadratUchHad(double x);
class Program
{
   

    static kvadratUchHad uchHad(double a, double b, double c)
    {
        return x => a * x * x + b * x + c;
    }
    static void Main()
    {
        var x = uchHad(2,3,4);
        
        Console.WriteLine(x(1));
    }
   
} 
