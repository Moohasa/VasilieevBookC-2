using System; // System nomlar fazosini ulash: Console, OverflowException kabi klasslardan foydalanish uchun kerak

class CheckedDemo // Dastur klassi, nomi CheckedDemo — checked/unchecked ishlatilishini namoyish etadi
{
    static void Main() // Dasturning asosiy boshlanish nuqtasi
    {
        byte a = 100, b = 200, c; // 3 ta byte o'zgaruvchisi: a=100, b=200, c — keyin to'ldiriladi
        // byte: 0 dan 255 gacha bo'lgan butun son (1 bayt)

        try // Xatolik sodir bo'lishi ehtimoli bo'lgan kod bloki
        {
            // a + b = 100 + 200 = 300 → bu 255 dan katta → byte oraliqdan chiqadi
            // (byte)(a + b) — avval a+b hisoblanadi (int sifatida), keyin byte ga o'tkaziladi
            // checked(...) — agar natija byte oraliqdan chiqsa, OverflowException yuzaga keladi
            c = checked((byte)(a + b));
        }
        catch (OverflowException) // Agar byte oraliqdan chiqsa (300 > 255), bu blok ishlaydi
        {
            // Xatolik sodir bo'lgani haqida xabar
            // (a + b) — asl natija (300) ekranga chiqarilmoqda
            Console.WriteLine("Xatolik bor:  " + (a + b));
        }

        // Endi unchecked ishlatilmoqda — overflow tekshirilmaydi
        // (byte)(a + b) = 300 → 300 - 256 = 44 (chunki 256 modul bo'yicha "aylanadi")
        c = unchecked((byte)(a + b));
        // unchecked(...) — bu yerda overflow tekshirilmaydi, shu sababli xatolik yuzaga kelmaydi

        // Natija ekranga chiqariladi: 44
        Console.WriteLine("Xatolik yo'q: " + c);
    } // Main metodining oxiri
} // Klassning oxiri