using System; // System nomlar fazosini ulash: Console, Int32, char kabi klasslardan foydalanish uchun kerak

class NestedTryDemo // Dastur klassi, nomi "Ichma-ich try" demostratsiyasi
{
    // generator metodi — bitta string argument qabul qiladi
    static void generator(string num)
    {
        // Metod qaysi argument bilan chaqirilganini ekranga chiqaradi
        Console.WriteLine("\"{0}\"  argumentli metod bilan ish boshlanayapdi...", num);

        // Xabar matni, massiv yaratilganligi haqida ma'lumot saqlash uchun
        string msg = "Massiv yaratilmadi";

        try // Birinchi try bloki — metod ichidagi xatoliklarni ushlash
        {
            // 1. Stringni butun songa aylantirish (masalan: "5" -> 5)
            // Agar num raqam bo'lmagan bo'lsa (masalan: "Bir"), FormatException sodir bo'ladi
            int m = Int32.Parse(num);

            // 2. m hajmli massiv yaratish
            // Agar m manfiy bo'lsa (masalan: -2), new int[-2] — bu ham xato emas, lekin mantiqan noo'rin
            int[] arr = new int[m];

            // Massiv yaratildi degan xabar
            msg = "Massiv yaratildi";

            // 3. Sikl orqali massiv elementlariga qiymat berish: i = 0 dan 4 gacha (jami 5 marta)
            for (int i = 0; i <= 4; i++)
            {
                // arr[i] ga 12 / (4 - i) natijasini yozamiz
                // i=0 → 12/4 = 3
                // i=1 → 12/3 = 4
                // i=2 → 12/2 = 6
                // i=3 → 12/1 = 12
                // i=4 → 12/0 = 0 ga bo'lish → DivideByZeroException!
                arr[i] = 12 / (4 - i);

                // Har bir natijani xabarga qo'shib boramiz
                msg += " " + arr[i];
            }
        }
        catch (IndexOutOfRangeException) // Faqat massiv chegarasidan chiqish xatosini ushlaydi
        {
            // Bu yerda faqat massiv indeks noto'g'ri bo'lganda ishlaydi
            // Lekin yuqoridagi kodda IndexOutOfRange sodir bo'lmaydi, chunki arr uzunligi m >= 5 bo'lsa kerak
            // Aks holda, agar m < 5 bo'lsa, arr[i] da i >= m bo'lganda xato sodir bo'ladi
            Console.WriteLine("Metodda xatolik:  MASSIV CHEGARASIDAN CHIQIB KETDI");
        }
        finally // Bu blok har doim bajariladi, xatolik bo'lsin yoki bo'lmasin
        {
            // Oxirgi xabarni ekranga chiqaradi: "Massiv yaratilmadi" yoki "Massiv yaratildi ..."
            Console.WriteLine(msg);
        }

        // Metod ishini tugatdi
        Console.WriteLine("Metod ishi yakunlandi");
    } // generator() metodining oxiri

    // Asosiy dastur boshi
    static void Main()
    {
        // 4 ta turli argumentdan iborat massiv — ular generator() metodiga ketma-ket uzatiladi
        string[] arg =
        {
            "Bir",   // Raqam emas → Int32.Parse xato qaytaradi → FormatException
            "-2",    // Manfiy son → massiv yaratiladi, lekin mantiqsiz, keyin siklda xato
            "5",     // To'g'ri son, lekin siklda i=4 da 12/(4-4)=12/0 → DivideByZeroException
            "2"      // Massiv hajmi 2, lekin sikl i=0..4 gacha → arr[2], arr[3], arr[4] da IndexOutOfRangeException
        };

        // 1 ta elementli massiv e'lon qilingan, lekin [1] chi index mavjud emas
        char[] symbs = new char[1]; // faqat index 0 mavjud, index 1 — yo'q

        // Har bir argument uchun takrorlash
        for (int i = 0; i < arg.Length; i++)
        {
            try // TASHQI try blok — ichki xatoliklarni ushlash uchun
            {
                Console.WriteLine("Sikl Bajarilishi N№{0}:", i + 1);

                try // ICHKI try blok — generator() va symbs[1] ga murojaat
                {
                    generator(arg[i]);       // Argumentga qarab generator() chaqiriladi
                    symbs[1] = 'A';          // Bu xato! massiv hajmi 1, shu sababli index 1 — chegaradan tashqari
                }
                catch (DivideByZeroException e) // Nolga bo'lish xatosini ushlaydi
                {
                    // generator() ichida 12/0 sodir bo'lsa ushlanadi
                    // e.GetType().Name — istisnoning turini o'ziga qaytaradi (masalan: "DivideByZeroException")
                    Console.WriteLine("Birinchi ichki catch-bloki: {0}", e.GetType().Name);
                }
                catch (IndexOutOfRangeException e) // Massiv chegarasidan chiqish xatosini ushlaydi
                {
                    // Bu yerda ikkita holatda ishlashi mumkin:
                    // 1. generator() da arr[i] da i >= m bo'lsa
                    // 2. symbs[1] = 'A' qilganda (chunki symbs faqat 1 elementli)
                    Console.WriteLine("Ikkinchi ichki catch-bloki:  {0}", e.GetType().Name);
                }
                finally // Ichki try-catch blokidan keyin HAR DOIM bajariladi
                {
                    // symbs[0] ga belgi yozilmoqda: 'A' + i
                    // i=0 → 'A', i=1 → 'B', i=2 → 'C', i=3 → 'D'
                    symbs[0] = (char)('A' + i);
                    Console.WriteLine("Belgilar: \'{0}\'", symbs[0]);
                }
            }
            catch (Exception e) // AGAR ichki catch hech narsani ushlamasa, bu tashqi catch ishlaydi
            {
                // Masalan: FormatException (Int32.Parse("Bir")) — ichki catchda ushlanmaydi!
                // Chunki ichki catch faqat DivideByZero va IndexOutOfRange ni ushlaydi
                Console.WriteLine("Tashqi catch-bloki:  {0}", e.GetType().Name);
            }

            // Joriy takrorlanish tugadi
            Console.WriteLine("Tsikl N№{0} yakunlamdi...", i + 1);
            Console.WriteLine("\n______________"); // Ajratuvchi chiziq
        } // for siklining oxiri
    } // Main metodining oxiri
} // Klassning oxiri