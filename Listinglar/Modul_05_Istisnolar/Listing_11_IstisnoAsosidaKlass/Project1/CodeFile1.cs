using System; // System nomlar fazosini ulash: Console, Exception, DateTime kabi klasslardan foydalanish uchun kerak

// O'ZIMIZ YARATGAN ISTISNO KLASSI
class MyException : Exception // MyException — yangi istisno klassi, Exception dan meros oladi
{
    private string time;   // Xatolik sodir bo'lgan vaqtni saqlash uchun
    private string source; // Qaysi turdagi xatolikdan kelib chiqqanligi (masalan: IndexOutOfRangeException)

    // Konstruktor: tashqi tomondan umumiy Exception qabul qilinadi
    public MyException(Exception obj) : base("MyException klassi xatosi")
    {
        // base(...) — ota klass (Exception) ga xabar uzatadi → bu Message bo'ladi
        source = obj.GetType().Name; // Qaysi turdagi xatolik ushlangani: "IndexOutOfRangeException" kabi
        time = DateTime.Now.ToString(); // Xatolik sodir bo'lgan sana-vaqt
    }

    // ToString() metodini qayta yozdik — obyekt ekranga chiqarilganda qanday ko'rinishini belgilaydi
    public override string ToString()
    {
        string txt = Message + "\n"; // Asosiy xabar: "MyException klassi xatosi"
        txt += "Klass chiquvchi xatosi:  " + source + "\n"; // Qaysi xatodan kelib chiqqanligi
        txt += "Kun va vaqt generatsiyasi:  " + time; // Xatolik sodir bo'lgan vaqt
        return txt; // To'liq matn qaytariladi
    }
} // MyException klassining oxiri

// ASOSIY DASTUR KLASI
class MoreMyExceptionDemo
{
    static void Main() // Dasturning asosiy boshlanish nuqtasi
    {
        try // TASHQI try bloki — ichki xatoliklarni ushlash uchun
        {
            try // ICHKI try bloki — haqiqiy xatolik yaratish uchun
            {
                int[] a = { 1 }; // 1 ta elementli massiv: a[0] = 1
                a[1] = 2; // Bu xato! Massivda 1-index mavjud emas → IndexOutOfRangeException
            }
            catch (Exception e) // Ichki catch: har qanday xatolikni ushlaydi
            {
                // Yangi, o'zimiz yaratgan istisno yaratilmoqda
                // e — ushlangan xatolik (bu yerda IndexOutOfRangeException)
                MyException me = new MyException(e);

                // Yangi istisno qayta tashlanmoqda
                throw me; // Re-throw: o'zimizning kengaytirilgan xatoni tashqi qavatga uzatish
            }
        }
        catch (Exception e) // Tashqi catch: MyException ni ushlaydi
        {
            // e.ToString() chaqiriladi (avtomatik)
            // Chunki MyException da ToString() qayta yozilgan, to'liq ma'lumot chiqadi
            Console.WriteLine(e);
        }
        // Dastur bu yerda yakunlanadi
    } // Main metodining oxiri
} // MoreMyExceptionDemo klassining oxiri

/*
 * ========================================
 * BATAFSIL TAHLIL: NIMA SODIR BO'LMOQDA?
 * ========================================
 *
 * 1. ICHKI TRY-BLOCKDA XATOLIK:
 *    - int[] a = {1}; → massiv faqat 1 ta elementga ega (index 0)
 *    - a[1] = 2; → index 1 mavjud emas → IndexOutOfRangeException sodir bo'ladi
 *
 * 2. ICHKI CATCH BLOK ISHLAYDI:
 *    - Xatolik (e) ushlanadi
 *    - Yangi MyException obyekti yaratiladi: unga ushlangan xatolik (e) uzatiladi
 *    - MyException konstruktorida:
 *        - source = "IndexOutOfRangeException"
 *        - time = joriy sana-vaqt
 *    - Keyin: throw me; → yangi istisno tashlanadi
 *
 * 3. TASHQI CATCH BLOK USHLAYDI:
 *    - Tashqi catch (Exception e) MyException ni ham ushlaydi (chunki u Exception dan meros olgan)
 *    - Console.WriteLine(e); → e.ToString() chaqiriladi
 *    - MyException ning o'zgaruvchan ToString() metodi ishlaydi
 *
 * 4. NATIJA (EKRAN CHIQISHI):
 *    
 *    MyException klassi xatosi
 *    Klass chiquvchi xatosi:  IndexOutOfRangeException
 *    Kun va vaqt generatsiyasi:  05.04.2025 14:23:15
 *
 *    (Sana-vaqt joriyga qarab farq qiladi)
 *
 * ========================================
 * MUHIM JIHATLAR:
 * ========================================
 *
 * ✅ 1. O'Z ISTISNO KLASSINI YARATISH:
 *    - MyException: maxsus ma'lumotlar (source, time) saqlaydi
 *    - Real loyihalarda log yozish, monitoring uchun ishlatiladi
 *
 * ✅ 2. XATOLIKNI QAYTA TASHLASH (re-throw):
 *    - throw me; → xatolikni tashqi qavatga uzatish
 *    - Bu yerda stack trace saqlanadi (agar throw e; bo'lsa — yo'qoladi)
 *
 * ✅ 3. ToString() ni qayta yozish:
 *    - Console.WriteLine(e) avtomatik ravishda ToString() ni chaqiradi
 *    - Biz o'z versiyamizni yozdik — to'liq ma'lumot chiqadi
 *
 * ✅ 4. Meros (inheritance):
 *    - MyException : Exception → barcha standart xususiyatlar (Message, StackTrace) saqlanadi
 *
 * ⚠️ Eslatma:
 *    - using System; yetarli, boshqa namespace kerak emas
 *    - Kod ta'lim uchun a'lo, real loyihada ham shunday struktura ishlatiladi
 *
 * 💡 Amaliyotda:
 *    - Xatoliklar log faylga yoziladi
 *    - Tez-tez takrorlanadigan xatoliklarni aniqlash uchun
 *    - Monitoring tizimlarida foydalaniladi
 */