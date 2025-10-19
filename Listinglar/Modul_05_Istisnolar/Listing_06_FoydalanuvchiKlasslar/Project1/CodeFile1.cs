using System; // System nomlar fazosini ulash: Console, Exception kabi klasslardan foydalanish uchun kerak

// O'ZIMIZ YARATGAN ISTISNO KLASSI
class MyException : ApplicationException // MyException — yangi istisno klassi, ApplicationException dan meros oladi
{
    private int code; // Xato kodi saqlash uchun maxfiy o'zgaruvchi

    // Konstruktor: tashqi tomondan raqam (n) va xabar (txt) qabul qiladi
    public MyException(int n, string txt) : base(txt) // base(txt) — ota klassga xabar uzatadi (ApplicationException)
    {
        code = n; // o'zimizning "code" maydoniga qiymat beramiz
    }

    // ToString() metodini qayta yozdik — obyekt ekranga chiqarilganda qanday ko'rinishini belgilaydi
    public override string ToString()
    {
        // Xabar (Message) + qo'shimcha: xato kodi
        string res = Message + "\nXato kodi:  " + code;
        return res; // To'liq matn qaytariladi
    }
} // MyException klassining oxiri

// ASOSIY DASTUR KLASI
class MyExceptionDemo
{
    static void Main() // Dasturning boshlanish nuqtasi
    {
        try // Xatolik sodir bo'lishi ehtimoli bo'lgan kod bloki
        {
            // O'ZIMIZ YARATGAN XATOLIKNI QO'LDAN SODIR QILAMIZ
            throw new MyException(123, "Katta xato");
            // Yangi MyException obyekti yaratilmoqda:
            // - xabar: "Katta xato"
            // - kod: 123
            // Va darhol tashlanmoqda (throw)
        }
        catch (Exception e) // Har qanday istisnoni ushlaydi (umumiy catch)
        {
            // e.ToString() chaqiriladi, chunki Console.WriteLine(e) — avtomatik ravishda ToString() ni ishlatadi
            Console.WriteLine(e);
            // Natijada: "Katta xato\nXato kodi: 123" chiqadi
        }
        // Dastur bu yerda yakunlanadi
    } // Main metodining oxiri
} // MyExceptionDemo klassining oxiri