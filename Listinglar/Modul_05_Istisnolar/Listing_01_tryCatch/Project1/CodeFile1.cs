using System; // System nomlar fazosini ulash, Console kabi standart klasslardan foydalanish uchun kerak

class UsingTryCatchDemo // Dastur klassi, nomi UsingTryCatchDemo
{
    static void Main() // Dasturning boshlanish nuqtasi (asosiy metod)
    {
        Console.WriteLine("Dastur bajarilish boshlandi");
        // Ekranga xabar chiqaradi: dastur boshlandi
        int A = 10, B = 0; // A ga 10, B ga 0 qiymat berildi
        Console.WriteLine("A = " + A); // A ning qiymatini ekranga chiqaradi
        Console.WriteLine("B = " + B); // B ning qiymatini ekranga chiqaradi

        try // Xatolik sodir bo'lishi ehtimoli bo'lgan kodni boshlaydi
        {
            Console.WriteLine("A / B hisoblash amali: "); // Bo'lish amali boshlanayotganini xabar qiladi
            Console.WriteLine("Natija  " + A / B); // 10 / 0 — bu amal nolga bo'lish xatosi keltirib chiqaradi
            Console.WriteLine("Hisoblash amali yakunlandi"); // Agar xato bo'lmasa, natija hisoblanganidan keyin chiqadi
        } // try blokining oxiri

        catch (Exception ex) // Agar try ichida xato (istisno) sodir bo'lsa, bu blok ishlaydi
        {
            Console.WriteLine("XATOLIK SODIR BO'LDI!!!"); // Xatolik sodir bo'lgani haqida ogohlantirish
            Console.WriteLine("Xatolik turi:  " + ex.GetType().Name); // Qaysi turdagi xatolik sodir bo'lganini ko'rsatadi (masalan: DivideByZeroException)
            Console.WriteLine("Xato tavsifi:  " + ex.Message); // Xatolik haqida tushunarli matnli tavsif beradi
            //Diqqat!!  .NETda o'zbekcha lokalizatsiya yo'q hatolik habari rus tilida bo'ladi
            Console.WriteLine("Dastur:  " + ex.Source); // Xatolik qaysi dastur yoki komponentda sodir bo'lganini ko'rsatadi
            Console.WriteLine("Metod:  " + ex.TargetSite.Name); // Xatolik qaysi metodda sodir bo'lganini aytadi (bu yerda Main)
            Console.WriteLine("Xato joylashuvi:  " + ex.StackTrace); // Xatolik qayerda sodir bo'lganini aniq satr va chaqiruv yo'nalishini ko'rsatadi
        } // catch blokining oxiri

        Console.WriteLine("Dastur bajarilishi yakunlandi"); // Dastur tugaganini xabar beradi, xatolik bo'lsin yoki bo'lmasin, bu satr bajariladi
    } // Main metodining oxiri
} // Klassning oxiri