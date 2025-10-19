using System; // System nomlar fazosini ulash: Console, Exception kabi klasslardan foydalanish uchun kerak

class FindSymbolDemo // Dastur klassi, nomi "Belgini topish" demostratsiyasi
{
    // find() metodi — matnda belgi izlaydi
    // txt — qayerda qidirish, s — qaysi belgini qidirish
    static int find(string txt, char s)
    {
        // Sikl orqali matnning har bir belgisini tekshiramiz
        for (int i = 0; i < txt.Length; i++)
        {
            // Agar i-indeksdagi belgi s ga teng bo'lsa
            if (txt[i] == s)
                return i; // darhol indeksni qaytaramiz
        }

        // Agar sikl tugaguncha belgi topilmasa
        // Xatolik sifatida istisno tashlaymiz
        throw new Exception
            ("\'" + s + "\'  belgisi  \"" + txt + "\" matnida mavjud emas");
        // Misol: 'x' belgisi "Salom" matnida mavjud emas
    }

    // Asosiy dastur boshi
    static void Main()
    {
        string txt = "Biz C# ni o'rganayapmiz"; // Qayerda qidirish kerak bo'lgan matn
        char s;   // Foydalanuvchi kiritadigan belgi
        int index; // Topilgan indeks saqlanadi

        try // Xatolik sodir bo'lishi ehtimoli bo'lgan kod bloki
        {
            Console.WriteLine(txt); // Matnni ekranga chiqaramiz
            Console.Write("Belgini kiriting:   "); // So'rov xabari

            // Foydalanuvchi birinchi kiritgan belgini o'qiymiz
            // Console.Read() — butun son (int) qaytaradi (ASCII kodi)
            // (char) — uni belgiga o'tkazamiz
            s = (char)Console.Read();

            // find() metodini chaqiramiz — belgini izlaymiz
            index = find(txt, s);

            // Agar topilsa, natijani chiqaramiz
            Console.WriteLine("Belgi indeksi:  " + index);
        }
        catch (Exception e) // Agar find() da throw bo'lsa, bu yerda ushlanadi
        {
            // Xatolik xabarini ekranga chiqaramiz
            Console.WriteLine(e.Message);
        }
        // Dastur bu yerda yakunlanadi
    } // Main metodining oxiri
} // Klassning oxiri

/*
 * SINOV VARIANTLARI:
 *
 * 1 - variant: # qidiriladi
 *   Kiruvchi ma'lumot: #
 *   Natija: 
 *     Biz C# ni o'rganayapmiz
 *     Belgini kiriting:   #
 *     Belgi indeksi:  5
 *   Sabab: '#' belgisi matnda mavjud, uning indeksi 5 (0 dan boshlanadi)
 *
 * 2 - variant: c qidiriladi
 *   Kiruvchi ma'lumot: c
 *   Natija:
 *     Biz C# ni o'rganayapmiz
 *     Belgini kiriting:   c
 *     'c' belgisi "Biz C# ni o'rganayapmiz" matnida mavjud emas
 *   Sabab: 
 *     Matnda 'c' (kichik lotincha) yo'q, lekin 'C' (katta harf) bor.
 *     C# harflar bilan ishlashda katta-kichik harflarni farqlaydi (case-sensitive).
 *     Shu sababli topilmaydi va find() metodi throw orqali xato tashlaydi.
 */