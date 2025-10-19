using System; // Konsolga yozish va boshqa asosiy .NET funksiyalari uchun kutubxona

// 1️⃣ DELEGAT E'LON QILISH
delegate void MyDelegate(string txt);
// MyDelegate — bu string tipidagi parametr qabul qiladigan va hech narsa qaytarmaydigan metodlarni ishora qila oladi.

// 2️⃣ MYCLASS — HODISA SAQLAYDIGAN KLASS
class MyClass
{
    // Hodisani saqlash uchun private event
    private event MyDelegate myevent;

    // Public hodisa (MyEvent) — maxsus add/remove aksessorlari bilan
    public event MyDelegate MyEvent
    {
        add
        {
            // Hodisaga yangi metod qo‘shish
            myevent += value;
        }
        remove
        {
            // Hodisadan metodni olib tashlash
            myevent -= value;
        }
    }

    // Hodisani ishga tushirish (trigger qilish) metodi
    public void RaiseMyEvent(string txt)
    {
        // Hodisaga hech bo‘lmaganda bitta metod ulanishi kerak
        if (myevent != null)
        {
            myevent(txt); // Hodisaga ulangan barcha metodlar ketma-ket chaqiriladi
        }
    }
}

// 3️⃣ ALPHA KLASSI — HODISAGA ULANADIGAN OBYEKT
class Alpha
{
    public string name; // Obyekt nomi

    // Konstruktor — nomni belgilash
    public Alpha(string txt)
    {
        name = txt;
    }

    // Hodisaga ulanishi mumkin bo‘lgan metod
    public void show(string msg)
    {
        Console.WriteLine("Obyekt " + name + ": ");
        Console.WriteLine(msg);
    }
}

// 4️⃣ ASOSIY PROGRAMMA — HODISA TESTI
class EventDempo
{
    static void Main()
    {
        MyClass obj = new MyClass(); // Hodisaga ega obyekt

        Alpha A = new Alpha("A"); // Birinchi Alpha obyekt
        Alpha B = new Alpha("B"); // Ikkinchi Alpha obyekt

        // ❌ Hodisaga hali hech kim ulanmagan — hech narsa chiqmaydi
        obj.RaiseMyEvent("1 - hodisa");

        // ✅ Hodisaga A.show metodini ulash
        obj.MyEvent += A.show;
        obj.RaiseMyEvent("2 - hodisa");
        // Natija: faqat A.show ishlaydi

        // ✅ Hodisaga B.show metodini ham ulash
        obj.MyEvent += B.show;
        Console.WriteLine();
        obj.RaiseMyEvent("3 - hodisa");
        // Natija: A.show va B.show ketma-ket ishlaydi

        Console.WriteLine();

        // ❌ A.show ni hodisadan ajratish
        obj.MyEvent -= A.show;
        obj.RaiseMyEvent("4 - hodisa");
        // Natija: faqat B.show ishlaydi

        Console.WriteLine();

        // ❌ Yana A.show ni ajratishga urinish (lekin u allaqachon ajratilgan)
        obj.MyEvent -= A.show;

        // ❌ B.show ni ham ajratish
        obj.MyEvent -= B.show;
        obj.RaiseMyEvent("5 - hodisa");
        // Natija: hech kim ulanmagan — chiqmaydi

        // 🔄 MyDelegate orqali lokal delegat yaratish
        MyDelegate md = A.show;
        md += B.show; // Ikki metod ulash

        // Hodisaga bu delegatni ulash
        obj.MyEvent += md;

        // ✅ Hodisani chaqirish — A.show va B.show ketma-ket ishlaydi
        obj.RaiseMyEvent("6 - hodisa");
    }
}
/*______________________________________________________________________
 * 
 * listing 16 bilan farqi
 * 1️⃣ DELEGAT E'LON QILISH QISMI
-------------------------------------------------
Ikkala kodda ham delegat bir xil e'lon qilingan:
delegate void MyDelegate(string txt);

Farq yo‘q.


2️⃣ EVENT E'LON QILISH
-------------------------------------------------
📌 1-kod:
public event MyDelegate MyEvent;
- Hodisa bevosita public sifatida ochiq e’lon qilingan.
- Hodisaga qo‘shish (+=) va ajratish (-=) avtomatik ishlaydi.
- Hodisaga faqat tashqaridan ishlov berish mumkin.

📌 2-kod:
private event MyDelegate myevent;
public event MyDelegate MyEvent
{
    add { myevent += value; }
    remove { myevent -= value; }
}
- Hodisa private bo‘lib, tashqaridan to‘g‘ridan-to‘g‘ri kira olmaydi.
- Public hodisa (MyEvent) maxsus add/remove aksessorlari orqali ishlaydi.
- Bu hodisa qo‘shish va olib tashlash jarayonini nazorat qilish imkonini beradi.
- Hodisani boshqarishda xavfsizlik yuqori (inkapsulyatsiya kuchliroq).

✅ Xulosa: 2-kodda event mexanizmi yanada xavfsiz va moslashuvchan.


3️⃣ RAISEMyeVENT METODI
-------------------------------------------------
📌 Ikkala kodda ham RaiseMyEvent bir xil ishlaydi:
- Hodisa null emasligini tekshiradi.
- Ulangan barcha metodlarni ketma-ket ishga tushiradi.

Farq yo‘q.


4️⃣ ALPHA KLASSI
-------------------------------------------------
📌 1-kod:
public void show(string t)
{
    Console.WriteLine("Obyekt: " + name + "  ");
    Console.WriteLine(t);
}

📌 2-kod:
public void show(string msg)
{
    Console.WriteLine("Obyekt " + name + ": ");
    Console.WriteLine(msg);
}

- Farq faqat matn formatida: 1-kodda “Obyekt: A” ko‘rinishida, 2-kodda esa “Obyekt A:” ko‘rinishida.
- Parametr nomi ham o‘zgargan: `t` → `msg`.

✅ Xulosa: Faqat matn dizayni o‘zgargan, ishlash prinsipi bir xil.


5️⃣ MAIN METODI ISHLASH JARAYONI
-------------------------------------------------
Ikkala koddagi jarayon tartibi deyarli bir xil:

1. Hodisaga hech kim ulanmagan holda RaiseMyEvent chaqiriladi (natija yo‘q).
2. A.show ulanadi, hodisa chaqiriladi.
3. B.show ulanadi, hodisa chaqiriladi (ikkalasi ishlaydi).
4. A.show ajratiladi, faqat B.show ishlaydi.
5. B.show ham ajratiladi, hodisa chaqiriladi (natija yo‘q).
6. MyDelegate orqali A.show va B.show qo‘shilib, hodisaga ulanadi.
7. Hodisa chaqiriladi (ikkalasi ishlaydi).

📌 Asosiy farq:
- 1-kodda MyEvent oddiy public event bo‘lgani uchun bevosita += va -= ishlaydi.
- 2-kodda esa MyEvent maxsus add/remove bilan ishlaydi, lekin tashqi ko‘rinishda farq sezilmaydi (ichki mexanizm farqli).


6️⃣ XULOSA
-------------------------------------------------
- 2-kod xavfsizlik nuqtai nazaridan yaxshiroq (private event + add/remove aksessorlari).
- 1-kod oddiyroq, lekin inkapsulyatsiya kuchsizroq.
- Ishlash natijasi ikkala kodda ham bir xil.
- Matn formatida va parametr nomlarida kichik farqlar bor.

 */