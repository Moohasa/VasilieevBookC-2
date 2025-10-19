using System; // System nomlar fazosini ulash: Console, Exception kabi klasslardan foydalanish uchun kerak

class EquationDemo // Dastur klassi, nomi "Tenglama yechimi" demostratsiyasi
{
    // solve() metodi — Ax = B chiziqli tenglamani yechadi
    // a va b koeffitsiyentlar qabul qilinadi, natija x = b/a qaytariladi
    static double solve(double a, double b)
    {
        if (a != 0)
            return b / a; // Agar a noldan farqli bo'lsa, oddiy bo'lish: x = b/a

        // Agar a == 0 bo'lsa (ya'ni 0*x = b), u holda:
        string msg; // Xabar saqlash uchun o'zgaruvchi
        if (b == 0)
            msg = "Xar qanday son yechimga ega"; // 0*x = 0 → cheksiz ko'p yechim (barcha x)
        else
            msg = "Yechimga ega emas"; // 0*x = b (b≠0) → yechim yo'q

        // Yechim mavjud emasligi haqida istisno tashlanadi
        throw new ArithmeticException(msg);
    }

    // Asosiy dastur boshi
    static void Main()
    {
        double A, B, x; // Koeffitsiyentlar (A, B) va natija (x)

        Console.WriteLine("Tenglama yechimi Ax=B"); // Foydalanuvchiga ma'lumot

        try // Xatolik sodir bo'lishi ehtimoli bo'lgan kod bloki
        {
            Console.Write("Parametr A="); // Foydalanuvchidan A ni so'rash
            A = Double.Parse(Console.ReadLine()); // Kiritilgan satrni double ga aylantirish

            Console.Write("Parametr B="); // Foydalanuvchidan B ni so'rash
            B = Double.Parse(Console.ReadLine()); // Kiritilgan satrni double ga aylantirish

            x = solve(A, B); // Tenglama yechimi hisoblanadi

            Console.WriteLine("Yechim:  X = {0}", x); // Natija ekranga chiqariladi
        }
        catch (Exception e) // Har qanday xatolik (masalan, noto'g'ri format, bo'lishda xato) ushlanadi
        {
            Console.WriteLine(e.Message); // Xatolik xabari ekranga chiqariladi
        }
        // Dastur bu yerda yakunlanadi
    } // Main metodining oxiri
} // Klassning oxiri

//___________________________________
/*
 * 1 - variant A=5, B=12
 *    Natija: x = 12 / 5 = 2.4
 *    Chiqish: "Yechim: X = 2.4"
 *    Sabab: a ≠ 0 → oddiy bo'lish amalga oshiriladi.
 */

/*
 * 2 - variant A=0, B=12
 *    Natija: a = 0, b ≠ 0 → 0*x = 12 → yechim yo'q
 *    solve() metodi: "Yechimga ega emas" xabar bilan ArithmeticException tashlaydi
 *    Chiqish: "Yechimga ega emas"
 *    Sabab: nolga bo'lish emas, balki mantiqiy yechim mavjud emas.
 */

/*
 * 3 - variant A=0, B=0
 *    Natija: 0*x = 0 → har qanday x yechim
 *    solve() metodi: "Xar qanday son yechimga ega" xabari bilan ArithmeticException tashlaydi
 *    Chiqish: "Xar qanday son yechimga ega"
 *    Sabab: cheksiz ko'p yechim — lekin dastur bitta son qaytarolmaydi.
 */

/*
 * 4 - variant A=5, B=b
 *    Natija: Foydalanuvchi "b" kiritdi → bu raqam emas
 *    Double.Parse("b") → FormatException yuzaga keladi
 *    catch (Exception e) ishlaydi
 *    Chiqish: "Input string was not in a correct format." (yoki ruscha: "Входная строка имела неверный формат.")
 *    Sabab: satrni double ga aylantirib bo'lmaydi.
 */