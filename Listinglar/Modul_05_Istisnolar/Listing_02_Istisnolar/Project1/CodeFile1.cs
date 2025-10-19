using System; // System nomlar fazosini ulash, Console, Random, Int32 kabi klasslardan foydalanish uchun kerak

class UsingExpectionDemo // Dastur klassi, nomi UsingExpectionDemo (ehtimol xato yozilgan — "Exception" emas "Expection")
{
    static void Main() // Dasturning asosiy boshlanish nuqtasi
    {
        Random rnd = new Random(); // Tasodifiy sonlar generatori yaratildi
        int[] nums; // Butun sonlar massivi e'lon qilindi, lekin hali xotiraga ajratilmagan
        int x, y; // x va y o'zgaruvchilari e'lon qilindi

        // 10 marta takrorlanadigan sikl (i = 0 dan 9 gacha)
        for (int i = 0; i < 10; i++)
        {
            Console.Write("[{0}] ", i); // Joriy takrorlanish tartib raqami chiqarilmoqda, masalan: [0] [1] ...
            y = 1; // y o'zgaruvchisiga 1 qiymat berildi, bu "qaysi qadamda xato sodir bo'ldi" ni belgilash uchun

            try // Xatolik sodir bo'lishi ehtimoli bo'lgan kod bloki boshlandi
            {
                // 1. Massiv hajmi aniqlanmoqda: 2 * rnd.Next(3) - 1
                // rnd.Next(3) -> 0, 1 yoki 2 qaytaradi
                // Shunday qilib: 2*0 -1 = -1, 2*1 -1 = 1, 2*2 -1 = 3
                // Agar -1 bo'lsa, new int[-1] — bu manfiy uzunlikdagi massiv, bu ArgumentException keltirib chiqaradi
                nums = new int[2 * rnd.Next(3) - 1];
                y++; // Agar yuqoridagi qator bajarilsa, y=2 bo'ladi

                // 2. 1 ni tasodifiy songa bo'lish: rnd.Next(3) -> 0, 1 yoki 2
                // Agar 0 bo'lsa, 1 / 0 — bu nolga bo'lish, DivideByZeroException keltiradi
                x = 1 / rnd.Next(3);
                y++; // Agar bo'lish amali bajarilsa, y=3 bo'ladi

                // 3. "no'l" satrini butun songa aylantirish
                // Lekin "no'l" — bu o'zbekcha so'z, raqam emas, Int32.Parse buni tushunmaydi
                // Natijada FormatException yoki OverflowException (lekin asosan FormatException) sodir bo'ladi
                nums[0] = Int32.Parse("no'l");
            } // try blokining oxiri

            catch (Exception e) // Agar try ichida istalgan istisno sodir bo'lsa, bu yerda ushlanadi
            {
                // Xatolik sodir bo'lganda, qaysi "komanda"da (qadamda) ekanligi ko'rsatiladi
                // y o'zgaruvchisi xatolikgacha qancha qadam amalga oshirilganini anglatadi
                Console.Write("Komanda N№{0}:  ", y);

                // Qaysi turdagi istisno sodir bo'lgani ko'rsatiladi (masalan: IndexOutOfRangeException)
                Console.Write(e.GetType().Name);

                // Xatolik haqida tushunarli xabar (tizim tilida — ruscha, inglizcha, etc.)
                Console.WriteLine(" - " + e.Message);
            } // catch blokining oxiri

            // Sikl keyingi iteratsiyasiga o'tadi
        } // for siklining oxiri

        // Dastur tugaydi, lekin Console.ReadLine() yo'q, shu sababli oynada tez o'tib ketishi ehtimoli bor
    } // Main metodining oxiri
} // Klassning oxiri