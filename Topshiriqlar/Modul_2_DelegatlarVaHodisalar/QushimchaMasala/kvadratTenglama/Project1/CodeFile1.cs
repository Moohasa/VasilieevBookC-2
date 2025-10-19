using System;
delegate void TenglamaYechimi(double[] ildiz);
delegate void YechimHabari(string Habar);
class KvadratYechim
{
    public double a;
    public double b;
    public double c;
    public KvadratYechim(double a, double b, double c)
    {
        this.a = a;this.b = b;this.c = c;
    }
    public event TenglamaYechimi YechimTopildi;
    public event YechimHabari IldizTopilmadi;
    public event YechimHabari YechimYuq;


   

     public void Yechim()
    {
        if (a == 0)
        {
            YechimYuq?.Invoke("a nol bo'lishi mumkin emas");
            return;
        }

        double D = b * b - 4 * a * c;

        if (D < 0)
        {
            IldizTopilmadi?.Invoke("Diskriminant manfiy, haqiqiy ildiz yo'q");
        }
        else if (D == 0)
        {
            double x = -b / (2 * a);
            YechimTopildi?.Invoke(new double[] { x });
        }
        else
        {
            double x1 = (-b + Math.Sqrt(D)) / (2 * a);
            double x2 = (-b - Math.Sqrt(D)) / (2 * a);
            YechimTopildi?.Invoke(new double[] { x1, x2 });
        }
    }

}
class Program
{
    static void Main()
    {
        KvadratYechim k = new KvadratYechim(1, -5, 6);
        k.YechimTopildi += ildizlar =>
        {
            if (ildizlar.Length == 1)
            {
                Console.WriteLine($"Bitta ildiz: {ildizlar[0]}");
            }
            else
            {
                Console.WriteLine($"Ikkita ildiz: " +
                    $"{ildizlar[0]},  {ildizlar[1]}");
            }
        };
        k.IldizTopilmadi += habar => Console.WriteLine("X " + habar);
        k.YechimYuq += habar => Console.WriteLine("! " + habar);

        k.Yechim();
    }
}
