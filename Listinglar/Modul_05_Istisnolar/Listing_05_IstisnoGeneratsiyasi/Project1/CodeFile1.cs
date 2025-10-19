using System; // System nomlar fazosini ulash: Console, ArithmeticException kabi klasslardan foydalanish uchun kerak

class ThrowDemo // Dastur klassi, nomi "Throw Demo" — xatolik tashlashni namoyish etadi
{
    static void Main() // Dasturning asosiy boshlanish nuqtasi
    {
        try // TASHQI try bloki — ichki xatoliklarni ushlash uchun
        {
            try // ICHKI try bloki — xatolik yaratish uchun
            {
                // Foydalanuvchiga xabar: endi xatolik sodir bo'ladi
                Console.WriteLine("Hozir xatolik bo'ladi...");

                // O'ZIMIZ istisno (xatolik) yaratmoqchimiz
                // new ArithmeticException("Qandaydir xatolik") — yangi xatolik obyekti yaratilmoqda
                // throw — bu xatolikni tizimga "tashlaydi" (sodir qiladi)
                throw new ArithmeticException("Qandaydir xatolik");
            }
            catch (ArithmeticException e) // Ichki catch: faqat ArithmeticException turidagi xatoliklarni ushlaydi
            {
                // Xatolikning xabar matnini (Message) ekranga chiqaradi
                Console.WriteLine(e.Message); // "Qandaydir xatolik"

                // QAYTA TASHLASH: xatolikni ushlab, uni yana tashlab yuborish
                // Bu tashqi catch blokiga yetib borishini ta'minlaydi
                throw; // Xatolikni qayta tashlaydi (re-throw)
            }
        }
        catch (ArithmeticException e) // Tashqi catch: ichki catchdan qayta tashlangan xatolikni ushlaydi
        {
            // Xatolik yana bir marta qayd etilmoqda
            // e.Message — xuddi shu xabar: "Qandaydir xatolik"
            Console.WriteLine("Yana bir: \"{0}\"", e.Message);
        }
        // Dastur bu yerga kelganda muvaffaqiyatli yakunlangan
    } // Main metodining oxiri
} // Klassning oxiri