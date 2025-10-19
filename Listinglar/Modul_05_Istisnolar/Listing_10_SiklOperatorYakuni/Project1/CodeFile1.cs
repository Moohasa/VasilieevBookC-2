using System; // System nomlar fazosini ulash: Console, Exception kabi klasslardan foydalanish uchun kerak


// O'ZIMIZ YARATGAN KLASS
class MyClass
{
    private int[] nums; // Butun sonlar massivi (shaxsiy maydon)

    // Konstruktor: MyClass yaratilganda massiv hajmi aniqlanadi
    public MyClass(int size)
    {
        nums = new int[size]; // 'size' hajmli massiv yaratiladi
    }

    // INDEKSATOR: obyektni massivga o'xshatib ishlatish imkonini beradi
    // myClass[0], myClass[1] kabi chaqirsa bo'ladi
    public int this[int k]
    {
        get { return nums[k]; } // Qiymatni olish: myClass[i] → nums[i] qaytariladi
        set { nums[k] = value; } // Qiymatni o'rnatish: myClass[i] = 5 → nums[i] = 5
    }
} // MyClass tugadi

// ASOSIY DASTUR KLASI
class WhileAndExeptionDemo
{
    // show() metodi — MyClass obyektidagi barcha elementlarni ekranga chiqaradi
    static void show(MyClass obj)
    {
        int k = 0; // Indeksni boshlang'ich qiymati

        try
        {
            while (true) // Cheksiz sikl
            {
                // obj[k] — indeksator orqali qiymat olinadi
                // Agar k massiv chegarasidan chiqsa — IndexOutOfRangeException sodir bo'ladi
                Console.Write("|" + obj[k]);
                k++; // Keyingi indeksga o'tish
            }
        }
        catch (IndexOutOfRangeException) // Massiv chegarasidan chiqish xatosi ushlanadi
        {
            // Sikl to'xtagach, oxiriga "|" qo'yiladi
            Console.WriteLine("|");
        }
        // show() metodining oxiri
    }

    // Asosiy dastur
    static void Main()
    {
        // MyClass turidagi obyekt yaratilmoqda, hajmi 10
        MyClass myClass = new MyClass(10);

        int k = 0; // Indeks o'zgaruvchisi

        try
        {
            do
            {
                myClass[k] = 2 * k + 1; // Indeksator orqali qiymat o'rnatilmoqda
                                        // 2*k+1: 1, 3, 5, 7, ... (toq sonlar)
                k++; // Keyingi indeks
            }
            while (true); // Cheksiz sikl — doim davom etadi
        }
        catch (IndexOutOfRangeException) // k=10 bo'lganda — massiv chegarasidan chiqadi
        {
            // Xatolik sodir bo'lganda, barcha ma'lumotni chiqarish uchun show() chaqiriladi
            show(myClass);
        }
        // Dastur bu yerda yakunlanadi
    } // Main tugadi
} // Klass tugadi