using System; // System nomlar fazosini ulash: Console, OverflowException kabi klasslardan foydalanish uchun kerak

// O'ZIMIZ YARATGAN KLAS
class MyClass
{
    private byte num; // 0..255 oralig'idagi butun son saqlaydigan maydon

    // Hossa (property): number — tashqaridan kirish uchun interfeys
    public int number
    {
        get
        {
            return num; // Hozirgi qiymatni qaytaradi (byte -> int avtomatik o'tkaziladi)
        }
        set
        {
            try
            {
                // checked bloki — agar qiymat byte oraliqdan chiqsa, xatolik sodir bo'ladi
                checked
                {
                    num = (byte)value; // value (int) ni byte ga o'tkazish harakati
                                       // Masalan: 300 -> byte qilishda overflow
                }
            }
            catch (OverflowException) // Agar qiymat 0..255 oraliqdan chiqsa ushlanadi
            {
                num = 255; // Xatolik bo'lsa, maksimal qiymat (255) o'rnatiladi
            }
        }
    } // number hossasi tugadi
} // MyClass tugadi

// ASOSIY DASTUR KLASI
class CheckedDemo
{
    static void Main() // Dasturning asosiy boshlanish nuqtasi
    {
        MyClass myClass = new MyClass(); // MyClass obyekti yaratilmoqda

        // 1. Qiymat berish: 100
        myClass.number = 100; // set: 100 -> byte (100 <= 255) → muvaffaqiyatli
        Console.WriteLine("Hossa qiymati:  " + myClass.number); // get: 100 chiqadi

        // 2. Qiymat berish: 300
        myClass.number = 300; // set: 300 -> byte (300 > 255) → overflow!
                              // checked blokda OverflowException sodir bo'ladi
                              // catch ishlaydi → num = 255 qilib o'rnatiladi
        Console.WriteLine("Hossa qiymati:  " + myClass.number); // get: 255 chiqadi
    } // Main metodining oxiri
} // CheckedDemo klassining oxiri

/*
 * ========================================
 * BATAFSIL TAHLIL: NIMA SODIR BO'LMOQDA?
 * ========================================
 *
 * 1. MAQSAD:
 *    - `number` int tipidagi hossa orqali `byte` tipidagi `num` maydonini boshqarish.
 *    - Lekin `value` (ya'ni yangi qiymat) `byte` oraliqdan (0..255) chiqishi ehtimoli bor.
 *    - Shu sababli `checked` va `try-catch` bilan xavfni nazorat qilish.
 *
 * 2. QANDAY ISHLAYDI?
 *
 *    A) myClass.number = 100;
 *       - value = 100
 *       - checked { num = (byte)100; }
 *       - 100 <= 255 → overflow yo'q → to'g'ri bajariladi
 *       - natija: num = 100
 *
 *    B) myClass.number = 300;
 *       - value = 300
 *       - checked { num = (byte)300; }
 *       - 300 > 255 → overflow sodir bo'ladi
 *       - checked bu xatolikni aniqlaydi → OverflowException tashlanadi
 *       - catch (OverflowException) ishlaydi → num = 255 qilib o'rnatiladi
 *
 * 3. NATIJA (EKRAN CHIQISHI):
 *
 *     Hossa qiymati:  100
 *     Hossa qiymati:  255
 *
 * 4. MUHIM JIHATLAR:
 *
 *    ✅ 1. checked {} bloki:
 *       - Butun sonlarni kichik tipga o'tkazishda overflow tekshiriladi.
 *       - Agar unchecked bo'lsa, 300 % 256 = 44 bo'lib, xavfli "silliqlik" sodir bo'lardi.
 *
 *    ✅ 2. Hossada (property) mantiq bajarish:
 *       - `set` ichida murakkab amallar (tekshiruv, xatolik boshqarish) bajarish mumkin.
 *       - Bu yerda: "Agar noto'g'ri qiymat kiritilsa, standart qiymat (255) qo'yilsin"
 *
 *    ✅ 3. Xavfsizlik:
 *       - Foydalanuvchi istalgan int kiritadi, lekin hech qachon `byte` chegarasidan tashqari qiymat saqlanmaydi.
 *       - Dastur to'xtamaydi — xatolik boshqariladi.
 *
 *    ✅ 4. Avtomatik tip o'tkazish:
 *       - get da: `return num;` → byte -> int (avtomatik, xavfsiz)
 *       - set da: `value` int, lekin `(byte)value` — aniq cast, xavfli, shu sababli `checked`
 *
 * 5. REAL LOYIHA MISOLOLARI:
 *    - Parol uzunligi chegarasi
 *    - Yosh chegarasi (0..150)
 *    - Tezlik chegarasi (masalan, mashina tezligi)
 *    - Har doim noto'g'ri qiymat kiritilish ehtimoli hisobga olinadi
 *
 * 💡 TAVSIYA:
 *    - Agar kerak bo'lsa, foydalanuvchiga ogohlantirish ham berish mumkin:
 *      catch(OverflowException)
 *      {
 *          num = 255;
 *          Console.WriteLine("Diqqat: Qiymat juda katta, maksimal qiymat o'rnatildi!");
 *      }
 */