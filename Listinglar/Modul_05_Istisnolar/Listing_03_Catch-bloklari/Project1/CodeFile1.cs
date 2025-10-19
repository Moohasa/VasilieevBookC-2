using System; // System nomlar fazosini ulash: Console, Random, Int32 kabi klasslardan foydalanish uchun kerak

class MoreExceptionsDemo // Dastur klassi, nomi MoreExceptionsDemo — "Ko'proq istisnolar" degan ma'noni anglatadi
{
    static void Main() // Dasturning asosiy boshlanish nuqtasi
    {
        Random rnd = new Random(); // Tasodifiy sonlar generatori yaratildi
        int[] nums; // Butun sonlar massivi e'lon qilindi (hali xotiraga ajratilmagan)
        int x; // x o'zgaruvchisi e'lon qilindi, bo'lish natijasini saqlash uchun

        // 10 marta takrorlanadigan sikl (i = 0 dan 9 gacha)
        for (int i = 0; i < 10; i++)
        {
            Console.Write("[{0}]  ", i); // Joriy takrorlanish tartib raqami chiqarilmoqda, masalan: [0] [1] ...

            try // Xatolik sodir bo'lishi ehtimoli bo'lgan kod bloki boshlandi
            {
                // 1. Massiv yaratish: 2 * rnd.Next(3) - 1
                // rnd.Next(3) -> 0, 1 yoki 2 qaytaradi
                // Natija: 2*0 -1 = -1, 2*1 -1 = 1, 2*2 -1 = 3
                // Agar -1 chiqsa, new int[-1] — bu manfiy uzunlik, ArgumentException keltiradi
                nums = new int[2 * rnd.Next(3) - 1];

                // 2. 1 ni tasodifiy songa bo'lish: rnd.Next(3) -> 0, 1 yoki 2
                // Agar 0 bo'lsa, 1 / 0 → DivideByZeroException keltiradi
                x = 1 / rnd.Next(3);

                // 3. Massivga qiymat yozish: indeks = rnd.Next(3) - 1
                // rnd.Next(3) -> 0,1,2 → indeks: -1, 0, 1
                // Agar indeks -1 yoki 1 bo'lib, massiv hajmi 1 bo'lsa, indeks noto'g'ri bo'lishi mumkin
                // Masalan: new int[1] → faqat [0] mavjud, [1] yoki [-1] ga kirish IndexOutOfRangeException keltiradi
                nums[rnd.Next(3) - 1] = x;

                // 4. "no'l" satrini butun songa aylantirish
                // "no'l" — bu raqam emas, shu sababli Int32.Parse xato beradi
                // Natijada FormatException sodir bo'ladi
                nums[0] = Int32.Parse("no'l");
            } // try blokining oxiri

            // Endi har xil turdagi istisnolar alohida ushlanmoqda
            catch (OverflowException) // Manfiy massiv hajmi uchun (asosan ArgumentException, lekin Overflow emas!)
            {
                // Eslatma: new int[-1] umuman OverflowException keltirmaydi, balki ArgumentException keltiradi
                // Shu sababli bu blok hech qachon ishlamaydi!
                Console.WriteLine("Hato N№1:  Massivning noto'g'ri o'lchami");
            }
            catch (DivideByZeroException) // 1 / 0 sodir bo'lsa ishlaydi
            {
                Console.WriteLine("Hato N№2:  No'lga bo'lishga urunish");
            }
            catch (IndexOutOfRangeException) // Massiv chegarasidan tashqari indeks ishlatilsa ishlaydi
            {
                Console.WriteLine("Hato N№3:  Elementning noto'g'ri indeksi");
            }
            catch (FormatException) // Int32.Parse("no'l") kabi noto'g'ri formatda satr tashlansa ishlaydi
            {
                Console.WriteLine("Hato N№4:  Noto'g'ri format raqami");
            }
            // Agar boshqa istisno (masalan, ArgumentException) sodir bo'lsa, hech qaysi catch ushlamaydi
            // Va dastur to'xtab qoladi (chunki umumiy Exception bloki yo'q)
        } // for siklining oxiri

        // Dastur tugaydi
    } // Main metodining oxiri
}