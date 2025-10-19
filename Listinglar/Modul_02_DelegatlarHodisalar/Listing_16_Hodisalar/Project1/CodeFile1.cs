using System;

// Delegat ta'rifi: MyDelegate - bir dona string parametr qabul qiladi va void qaytaradi.
delegate void MyDelegate(string txt);

class MyClass
{
    // Hodisa (event) e'lon qilinmoqda. Turi: MyDelegate.
    // "event" kalit so'zi tashqaridan faqat += va -= operatsiyalariga ruxsat beradi;
    // hodisani (ya'ni Invoke-ni) faqat shu sinf ichida chaqirish mumkin.
    public event MyDelegate MyEvent;

    // Hodisani ishga tushiruvchi metod (event raiser)
    public void RaiseMyEvent(string txt)
    {
        // Null tekshiruvi: agar hodisaga hech kim obuna bo'lmasa MyEvent null bo'ladi.
        // Bu yerda an'anaviy tekshirish ishlatilgan: if (MyEvent != null) { MyEvent(txt); }
        // Eslatma: ko'p ipli muhittlarda bu usul kichik yarim-treaddan xavf tug'dirishi mumkin
        // (check-then-invoke orasida boshqa ip MyEvent-ni o'zgartirishi mumkin).
        if (MyEvent != null)
        {
            // MyEvent — bu multicast delegat; unga ulangan barcha metodlar ketma-ket chaqiriladi.
            MyEvent(txt);
        }
    }

}

class Alpha
{
    public string name;
    public Alpha(string txt)
    {
        name = txt;
    }

    // show metodi delegat imzosiga mos (string -> void), shuning uchun uni hodisaga qo'shish mumkin.
    public void show(string t)
    {
        Console.WriteLine("Obyekt: " + name + "  ");
        Console.WriteLine(t);
    }
}

class EventDemo
{
    static void Main()
    {
        MyClass obj = new MyClass();
        Alpha A = new Alpha("A");
        Alpha B = new Alpha("B");

        // 1) Hech kim obuna bo'lmagan holatda hodisani chaqiramiz -> hech narsa chiqmaydi
        obj.RaiseMyEvent("1 - hodisa");

        // 2) A obyektining show metodini hodisaga obuna qilamiz
        obj.MyEvent += A.show;

        // 2 - hodisa: faqat A.show chaqiriladi
        obj.RaiseMyEvent("2 - hodisa");
        Console.WriteLine(); // bo'sh qator bilan ajratib ko'rsatish

        // 3) Endi B.show ni ham qo'shamiz (ketma-ket qo'shiladi: avval A.show, keyin B.show)
        obj.MyEvent += B.show;

        // 3 - hodisa: A.show va B.show ikkovi ham chaqiriladi
        obj.RaiseMyEvent("3 - hodisa");
        Console.WriteLine();

        // 4) A.show ni ro'yxatdan olib tashlaymiz; qoladi: B.show
        obj.MyEvent -= A.show;

        // 4 - hodisa: faqat B.show chaqiriladi
        obj.RaiseMyEvent("4 - hodisa");
        Console.WriteLine();

        // 5) A.show ni yana olib tashlash -> hech qanday xato bo'lmaydi (agar u mavjud bo'lmasa, no-op)
        obj.MyEvent -= A.show;

        // B.show ni ham olib tashlaymiz -> hozir MyEvent ga hech kim obuna emas
        obj.MyEvent -= B.show;

        // 5 - hodisa: hech kim obuna emas -> hech narsa chiqmaydi
        obj.RaiseMyEvent("5 - hodisa");

        // 6) MyDelegate turidagi md ga A.show ni beramiz
        MyDelegate md = A.show;
        // md endi multicast bo'lib, B.show ni ham qo'shamiz (md = A.show + B.show)
        md += B.show;
        // butun md ni bitta qo'shish sifatida hodisaga qo'shamiz -> A.show va B.show qo'shiladi
        obj.MyEvent += md;

        // 6 - hodisa: A.show va B.show ketma-ket chaqiriladi
        obj.RaiseMyEvent("6 - hodisa");
    }
}

//__________________________________________________________________________________
/// Batafsil tahlil va muhim izohlar (oʻzbekcha):
///
/// 1) Delegat va hodisa munosabati:
///    - `delegate void MyDelegate(string txt);` — bu metod imzosi (signature).
///    - `public event MyDelegate MyEvent;` — hodisa e'lon qilinadi; u delegatlarga asoslangan.
///
/// 2) Multicast delegatlar:
///    - Delegat nusxasi bir nechta metodga ishora qilishi mumkin.
///    - `+=` operatori yangi handler qo'shadi (zanjir oxiriga qo'shiladi).
///    - `-=` operatori handlerni ro'yxatdan olib tashlaydi. Agar olib tashlanayotgan handler yo'q bo'lsa, bu hech narsa qilmaydi (xato emas).
///
/// 3) Qo'shilish tartibi va chaqirish:
///    - Handlerlar hodisa chaqirilganda **qo'shilgan tartibda** chaqiriladi (A so'ng B).
///
/// 4) Null tekshiruvi va thread-safety:
///    - `if (MyEvent != null) { MyEvent(txt); }` — oddiy va ishlaydi, lekin ko'p ipli holatda kichik yarim-vaziyat bo'lishi mumkin:
///        boshqa ip tekshirish va chaqirish orasida handlersni olib tashlashi yoki qo'shishi mumkin.
///    - Yaxshiroq usullar:
///        * `MyEvent?.Invoke(txt);`    // qisqargan va keng tarqalgan usul (C# 6+)
///        * yoki:
///            var handler = MyEvent;
///            if (handler != null) handler(txt);
///      Bu usullar check-then-invoke muammosining oldini qisqacha oladi.
///
/// 5) Xatoliklar (exception) va ularning ta'siri:
///    - Agar hodisaga ulangan bir handler ichida istisno (exception) tashlansa,
///      bu istisno chaqiruvni to'xtatadi va keyingi handlerlar ishlamay qoladi.
///    - Agar hamma handlerlar chaqirilishini xohlaysiz va xatoliklarni alohida qayd etmoqchi bo'lsangiz,
///      `GetInvocationList()` orqali har bir delegate ni alohida chaqirib va try/catch ichida ishlatish tavsiya etiladi.
///
/// 6) md misoli (multicast delegat o'zgaruvchisi):
///    - `MyDelegate md = A.show; md += B.show; obj.MyEvent += md;` bilan siz `A.show` va `B.show` ni bitta "paket" sifatida qo'shasiz.
///    - Bu `obj.MyEvent += A.show; obj.MyEvent += B.show;` bilan yakka xilda teng.
///
/// 7) Event vs public delegate field:
///    - Agar `public MyDelegate MyEvent;` deb yozilsa, tashqaridan bu o'zgaruvchiga to'g'ridan-to'g'ri tayinlash (`=`) ham mumkin bo'lardi.
///    - `event` so'zi buni cheklaydi: tashqaridan faqat `+=` yoki `-=` ishlatilishi mumkin. Bu encapsulation uchun yaxshi.
///
///
/// Kutilgan konsol chiqishi (output)
/// ---------------------------------
/// (1) "1 - hodisa" -> hech narsa (hech kim obuna emas)
///
/// (2) "2 - hodisa" -> A.show ishlaydi:
/// Obyekt: A  
/// 2 - hodisa
///
/// (bo'sh qatorda ajratish)
///
/// (3) "3 - hodisa" -> avval A.show, keyin B.show:
/// Obyekt: A  
/// 3 - hodisa
/// Obyekt: B  
/// 3 - hodisa
///
/// (bo'sh qatorda)
///
/// (4) "4 - hodisa" -> faqat B.show:
/// Obyekt: B  
/// 4 - hodisa
///
/// (bo'sh qatorda)
///
/// (5) "5 - hodisa" -> hech narsa (ning obunachilar yo'q)
///
/// (6) "6 - hodisa" -> A.show va B.show (md orqali qo'shilgan):
/// Obyekt: A  
/// 6 - hodisa
/// Obyekt: B  
/// 6 - hodisa
///
///
/// Taklif qilingan yaxshilashlar (misollar):
/// ----------------------------------------
/// 1) Null-conditional operator bilan xavfsizroq chaqirish:
///    public void RaiseMyEvent(string txt)
///    {
///        MyEvent?.Invoke(txt);
///    }
///
/// 2) Agar siz har bir handlerni alohida chaqirib, istisnoni tutib qolmoqchi bo'lsangiz:
///    public void RaiseMyEventSafely(string txt)
///    {
///        var handlers = MyEvent;
///        if (handlers == null) return;
///        foreach (MyDelegate d in handlers.GetInvocationList())
///        {
///            try { d(txt); }
///            catch (Exception ex)
///            {
///                // log qiling yoki xatolikni qayta ishlang
///                Console.WriteLine("Handler xatosi: " + ex.Message);
///            }
///        }
///    }
///
/// 3) Zamonaviy .NET uslubi: EventHandler yoki EventHandler<TEventArgs> ishlatish:
///    public event EventHandler<MyEventArgs> SomethingHappened;
///    bu .NET konventsiyasiga mos keladi (sender, EventArgs).
///
///
/// Yakun:
/// -----
/// Kod toʻgʻri ishlaydi va C# hodisalarining asosiy xususiyatlarini yaxshi namoyish etadi:
/// - obunachilarni qoʻshish/olib tashlash,
/// - multicast delegatlarni yaratish,
/// - hodisani sinf ichida chaqirish.
