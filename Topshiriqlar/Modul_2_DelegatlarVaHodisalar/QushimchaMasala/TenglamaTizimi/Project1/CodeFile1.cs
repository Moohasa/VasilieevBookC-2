using System;
using System.Diagnostics.SymbolStore;

delegate void YechimTopildi(double x, double y);
delegate void yechimHabar(string t);

class TenglamaTizimi
{
    public double a1, b1, c1;
    public double a2, b2, c2;
    public TenglamaTizimi(double a1, double b1, double c1,
                        double a2, double b2, double c2)
    {
        this.a1 = a1;
        this.b1 = b1;
        this.c1 = c1;
        this.a2 = a2;
        this.b2 = b2;
        this.c2 = c2;
    }
    public event YechimTopildi XY;
    public event yechimHabar yechimTopilmadi;
    public event yechimHabar tizimXato;

    public void Yechim()
    {
        double D = a1 * b2 - a2 * b1;

        if (Math.Abs(D) < 1e-10) // D ≈ 0
        {
            // Qo'shimcha tekshirish: nisbatlar tengmi?
            bool nisbatA = Math.Abs(a2) > 1e-10 && Math.Abs(a1 / a2 - b1 / b2) < 1e-10;
            bool nisbatB = Math.Abs(b2) > 1e-10 && Math.Abs(b1 / b2 - c1 / c2) < 1e-10;

            if (nisbatA && nisbatB)
            {
                yechimTopilmadi?.Invoke("Cheksiz ko'p yechim");
            }
            else
            {
                yechimTopilmadi?.Invoke("Yechim yo'q (parallel to'g'ri chiziqlar)");
            }
        }
        else
        {
            double Dx = c1 * b2 - c2 * b1;
            double Dy = a1 * c2 - a2 * c1;
            double x = Dx / D;
            double y = Dy / D;
            XY?.Invoke(x, y);
        }
    }


}
class Program
{
    static void Main()
    {
        TenglamaTizimi Tt = new TenglamaTizimi(3, 1, 10, 4, 1, 12);
        Tt.XY += (x, y) =>
        {
            Console.WriteLine($"Yechim topildi {x},  {y}");
        };
        Tt.yechimTopilmadi += habar =>
        {
            Console.WriteLine("X  " + habar);
        };
        Tt.tizimXato += habar =>
        {
            Console.WriteLine("!  " + habar);
        };
        Tt.Yechim();
    }
}