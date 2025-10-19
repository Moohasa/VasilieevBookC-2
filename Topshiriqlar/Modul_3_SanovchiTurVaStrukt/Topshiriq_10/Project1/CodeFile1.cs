using System;
struct Alpha
{
    public int num;
    public Alpha(int n)
    {
        num = n;
    }
    public static Beta operator +(Alpha a, Alpha b)
    {
        return new Beta(a.num, b.num);
    }
    

}
struct Beta
{
    public int X;
    public int Y;

    public Beta(int a, int b)
    {
        X = a; Y = b;
    }
    public Alpha[] toBeta()
    {
        return new Alpha[]
        {
            new Alpha(X),
            new Alpha(Y)
        };
    }


}
class Program
{
    static void Main()
    {
        Alpha a = new Alpha(5);
        Alpha b = new Alpha(4);

        Beta c = a + b;
        Console.WriteLine("X = {0}, Y = {1}", c.X, c.Y);

        Alpha[] alphas = c.toBeta();
        Console.WriteLine("Alpha[0] = {0}", alphas[0].num);
        Console.WriteLine("Alpha[1] = {0}", alphas[1].num);
    }
}