using System;
// MyStruct nomli struktura e'lon qilinmoqda
// Bu struktura bitta maydonga ega: char[] symbs — belgilar massivi
// Shuningdek, ekranga chiqarish uchun metod ham bor
struct MyStruct
{
    // Belgi massivi — struktura ichida saqlanadi
    // Lekin massiv o'zi heapda saqlanadi, struktura faqat havolasini saqlaydi
    public char[] symbs;

    // Metod — massivdagi barcha belgilarni ekranga chiqaradi
    public void show()
    {
        // for sikli orqali massivning har bir elementini o'qiydi
        for (int i = 0; i < symbs.Length; i++)
        {
            // Har bir belgini | belgisi bilan chegaralab chiqaradi
            Console.Write("|" + symbs[i]);
        }
        // Sikl tugagach, yangi qatorga o'tish
        Console.WriteLine("|");
    }
}
// Asosiy klass — dastur shu klass ichida boshlanadi
class ArrayInStructDemo
{
    // Dasturning kirish nuqtasi
    static void Main()
    {        // 'A' va 'B' nomli ikkita MyStruct o'zgaruvchisi e'lon qilinmoqda
        // Hali hech qanday qiymat olinmagan
        MyStruct A, B;        // for sikli orqali A.symbs massiviga belgilar joylashtirilmoqda
                              // A.symbs uchun yangi char massiv yaratilmoqda, uzunligi 7
        A.symbs = new char[7];
        for (int i = 0; i < A.symbs.Length; i++)
        {
            // 'A' + i → 'A', 'B', 'C', ..., 'G'
            // (char) — natijani char ga o'tkazish
            A.symbs[i] = (char)('A' + i);
        }        // Ekranga sarlavha chiqarilmoqda
        Console.WriteLine("A; ekzamplyari:");        // A ning holati ekranga chiqarilmoqda
        A.show();        // B = A; — A ning barcha maydonlari B ga nusxalanadi
        // B.symbs ham A.symbs bilan bir xil massivga havola qilinadi
        B = A;        // Sarlavha
        Console.WriteLine("B ekzemplyari");
        // B ning holati chiqarilmoqda
        B.show();        // A ning birinchi elementi o'zgartirilmoqda
        A.symbs[0] = 'X';        // B ning oxirgi elementi o'zgartirilmoqda
        B.symbs[B.symbs.Length - 1] = 'Y';        // A ning yangi holati
        Console.WriteLine("A ekzemplyari:");
        A.show();        // B ning yangi holati
        Console.WriteLine("B ekzemplyari:");
        B.show();
    } // Main() tugadi
} // ArrayInStructDemo klassi tugadi

/*
 * A; ekzamplyari:
|A|B|C|D|E|F|G|
B ekzemplyari
|A|B|C|D|E|F|G|
A ekzemplyari:
|X|B|C|D|E|F|Y|
B ekzemplyari:
|X|B|C|D|E|F|Y|
 */