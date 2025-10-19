using System;

// 🎯 Interfeys: umumiy shablon sifatida, ikkita klass foydalanadi
interface Calc
{
    int sum();      // Natija sifatida butun son qaytaruvchi metod
    void show();    // Qo‘shimcha: natijani konsolga chiqaruvchi metod (o‘zingiz qo‘shgansiz — yaxshi fikr)
}

// 🧮 Juft sonlar yig‘indisini hisoblaydigan klass
class JuftSonSum : Calc
{
    private int num; // necha ta juft son hisoblanishi kerakligini saqlaydi

    public JuftSonSum(int n)
    {
        num = n;
    }

    // Juft sonlar yig‘indisi formulasi: n*(n+1)
    public int sum()
    {
        int sum = num * (num + 1);
        return sum;
    }

    // Yig‘indini ekranga chiqaradi
    public void show()
    {
        Console.WriteLine("Juft son yig'indisi: " + sum());
    }
}

// 🧮 Toq sonlar yig‘indisini hisoblaydigan klass
class ToqSonSum : Calc
{
    private int num;

    public ToqSonSum(int n)
    {
        num = n;
    }

    // Toq sonlar yig‘indisi formulasi: n*n
    public int sum()
    {
        return num * num;
    }

    public void show()
    {
        Console.WriteLine("Toq son yig'indisi: " + sum());
    }
}

// 🚀 Dasturning ishga tushish nuqtasi
class Program
{
    static void Main()
    {
        // Interfeys tipidagi o‘zgaruvchiga JuftSonSum obyektini beramiz
        Calc A = new JuftSonSum(5);
        A.show(); // → Juft son yig'indisi: 30

        // Interfeys tipidagi o‘zgaruvchiga ToqSonSum obyektini beramiz
        Calc B = new ToqSonSum(5);
        B.show(); // → Toq son yig'indisi: 25
    }
}
