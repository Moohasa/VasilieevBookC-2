using System;
using System.Diagnostics.Eventing.Reader;

class MyClass<K, Q>
{
    private K kalit;
    private Q qiymat;

    private K[] kalitlar;
    private Q[] qiymatlar;
    private int count;

    public MyClass()
    {
        kalitlar = new K[2];
        qiymatlar = new Q[2];
    }

    private void nusxalash(K[] arr1, K[] arr2)
    {
        for(int i = 0; i < arr1.Length; i++)
        {
            arr2 [i] = arr1[i];
        }
    }
    private void nusxalash(Q[] arr1, Q[] arr2)
    {
        for (int i = 0; i < arr1.Length; i++)
        {
            arr2[i] = arr1[i];
        }
    }
    private void kengaytirish()
    {
        int newSize = kalitlar.Length*2;
        K[] newKalitlar = new K[newSize];
        Q[] newQiymatlar = new Q[newSize];

        nusxalash(kalitlar, newKalitlar);
        nusxalash(qiymatlar, newQiymatlar);

        kalitlar = newKalitlar;
        qiymatlar = newQiymatlar;
    }
    public void add(K kal, Q qiy)
    {
        if (count >= kalitlar.Length)
            kengaytirish();

        kalitlar[count] = kal;
        qiymatlar[count] = qiy;
        count++;
    }
    public bool clear(K k)
    {
        for (int i = 0;i< count; i++)
            if (Equals(kalitlar[i], k))
            {
                {
                    for (int j = i; j < count - 1; j++)
                    {
                        kalitlar[j] = kalitlar[j + 1];
                        qiymatlar[j] = qiymatlar[j + 1];
                    }
                    count--;
                    return true;
                }
        }
        return false;
    }
    public Q this[K kal]
    {
        get
        {
            for(int i = 0; i<count; i++)
            {
                if (Equals(kalitlar[i], kal))
                    return qiymatlar[i];
            }
           throw new Exception();
           
        }
        set
        {
            for (int i = 0; i < count; i++)
            {
                if (Equals(kalitlar[i], kal)) // Faqat mos kalitda o'zgartirish
                {
                    qiymatlar[i] = value;
                    return;
                }
            }
            // Agar topilmasa — yangi qo'shilsin
            add(kal, value);
        }
    }
}

class Program
{
    static void Main()
    {
        MyClass<int, string> vil = new MyClass<int, string>();
        vil.add(01, "Toshkent");
        vil.add(10, "Toshkent");
        vil.add(50, "Namangan");

        Console.WriteLine(vil[50]);
        vil.clear(10);
        Console.WriteLine(vil[10]);
    }
}