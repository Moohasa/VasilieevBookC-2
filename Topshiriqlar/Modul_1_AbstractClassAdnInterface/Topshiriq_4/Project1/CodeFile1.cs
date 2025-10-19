using System;

// Abstrakt sinf: ikki himoyalangan butun sonli maydon (juft, toq)
abstract class Base
{
    protected int juft;
    protected int toq;

    // Konstruktor: ikkita argument bilan maydonlarga qiymat beradi
    public Base(int n, int m)
    {
        juft = n;
        toq = m;
    }

    // Abstrakt indeksator: faqat get/set bo‘lishi kerak (faqat int indeksli)
    public abstract int this[int k]
    {
        get; set;
    }
}

// Interfeys: bitta butun argumentli metod va void turidagi chiqarish metodi
interface First
{
    int sum(int n);       // juft va toq sonlar yig‘indisini n ga ko‘paytiradi
    void show(int n);     // natijani konsolga chiqaradi
}

// MyClass: Base'dan meros oladi va First interfeysini implement qiladi
class MyClass : Base, First
{
    // Konstruktor: bazaviy konstruktor chaqiradi
    public MyClass(int n, int m) : base(n, m)
    {
    }

    // Indeksator: k juft bo‘lsa juft maydon, aks holda toq maydon bilan ishlaydi
    public override int this[int k]
    {
        get
        {
            if (k % 2 == 0)
                return juft;
            else
                return toq;
        }
        set
        {
            if (k % 2 == 0)
                juft = value;
            else
                toq = value;
        }
    }

    // sum metodi: juft va toq yig'indisini n ga ko‘paytiradi
    public int sum(int n)
    {
        return n * (juft + toq);
    }

    // show metodi: natijani ekranga chiqaradi
    public void show(int n)
    {
        Console.WriteLine("natija = " + n);
    }
}

// Program class: Main() metod orqali ishlovchi nuqta
class Program
{
    static void Main()
    {
        // MyClass obyektiga boshlang‘ich qiymatlar beriladi
        MyClass A = new MyClass(5, 10);

        // sum metodi natijalari chiqariladi
        A.show(A.sum(2));  // (5 + 10) * 2 = 30
        A.show(A.sum(3));  // (5 + 10) * 3 = 45

        // Indeksator orqali qiymatlar o‘qiladi
        A.show(A[0]);  // juft -> 5
        A.show(A[1]);  // toq -> 10
        A.show(A[2]);  // juft -> 5
        A.show(A[3]);  // toq -> 10
        A.show(A[4]);  // juft -> 5
        A.show(A[5]);  // toq -> 10
    }
}
