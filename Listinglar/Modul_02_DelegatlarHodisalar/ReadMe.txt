 Delegatlar va hodisalar
"Men chiroyli yigitman. Balki noma'lum itlar shahzodasidirman. Inkognito."
— "It yuragi" filmidan 


Bu bobda C# tilidagi juda muhim va unchalik ham odatiy bo‘lmagan mavzular muhokama qilinadi.
Delegatlar bilan tanishish — metodga havola sifatida ishlatiladi.
Metodlarga havola va delegat nusxasini yaratish — metodni o‘zgaruvchiga bog‘lash.
Anonim metodlar — nom berilmagan funksiyalar.
Lambda ifodalar — qisqacha yozilgan funksiyalar.
Hodisalar bilan tanishish — tugma bosilishi, signal yuborilishi kabi hodisalar.
Bu kirish qism shuni anglatadi:
Delegatlar oddiy mavzu emas, lekin C#’da juda zarur.
Siz o‘rganadigan mavzular kelajakda tugma bosilishi, signal yuborilishi, yoki boshqa interaktiv hodisalarni dasturga qo‘shishda kerak bo‘ladi.
Bu mavzular nafaqat nazariy, balki real loyihalarda keng qo‘llaniladi.
Agar sizda matnning keyingi qismlari (masalan, definitsiyalar, kodlar, misollar) bo‘lsa, jo‘natavering — men sizga har birini alohida tarjima qilib, tushuntirib beraman, shunda kitobdagini o‘qibgina qolmay, amaliy jihatdan ham tushunib borasiz.

Delegatlar bilan tanishish
---------------------------

"Biz sizga keldik, professor, va bu bejiz emas."
– “It yuragi” filmidan

Avvalgi boblarda biz turli xil klasslarni ko‘rib chiqdik, ular asosida
obyektlar yaratilgan. Biz bevosita yoki bilvosita shuni nazarda tutgan
edikki, klass — bu ma’lum ma’noda “ma’lumot turi”ga o‘xshaydi, lekin
bitta farqi bor: klass tarkibida nafaqat ma’lumotlar (yoki ularni saqlash
vositalari), balki shu ma’lumotlar ustida ishlov beruvchi kod — ya’ni
funksionallik ham mavjud.

Endi esa biz undan ham o‘ziga xos bo‘lgan “tur” bilan tanishamiz —
bu delegat deb ataladi.

Delegat nima ekanini tushunish uchun, uni klassga o‘xshash narsa
sifatida tasavvur qilish qulay. Qanday qilib klass asosida obyekt
yaratilsa, xuddi shunday delegat asosida ham obyekt yaratiladi.
Biz bunday obyektni delegatning nusxasi yoki delegat obyekti deb
ataymiz.

Delegatning nusxasi — bu shunday maxsus obyektki, u metodlarga
havola (ya’ni ko‘rsatkich) bo‘la oladi.

Delegatlar haqida qo‘shimcha tushunchalar
-----------------------------------------

Terminologiyaga oid biroz noaniqlik mavjud. Ba'zida "delegat" atamasi
ham delegat tipini, ham uning nusxasini (ya'ni delegat obyekti) anglatadi.
Bu xavotirli holat emas — asosiy narsa, chalkashlikka olib kelmaslikdir.

Shuningdek, ba'zida "delegat" so‘zi o‘rniga "delegat turi" atamasi ishlatiladi.
Biz esa bu bo‘limda quyidagi yondashuvga amal qilamiz:

- Delegat bu — ma'lumot turi
- Delegat asosida yaratilgan obyekt — bu delegat nusxasi (yoki delegat obyekti)
- Bu xuddi klass asosida obyekt yaratilishiga o‘xshaydi.

---

Bu yerda ajablanarli hech narsa yo‘q. Masalan:

- Massiv o‘zgaruvchisi — massivga havola qiladi
- Obyekt o‘zgaruvchisi — obyektga havola qiladi

Xuddi shuningdek:

- Delegatning nusxasi — metodga havola qiladi

Agar biz massiv o‘zgaruvchisiga murojaat qilsak — massivga kiramiz.  
Agar obyekt o‘zgaruvchisiga murojaat qilsak — obyektga kiramiz.  
Agar delegatga murojaat qilsak — bu metodni chaqirishni bildiradi.

Ya'ni, **delegatga murojaat — bu metodni ishga tushirish** degani.

---

Shuningdek, shuni eslatib o‘tish kerakki:

- Delegatdagi argumentlarning turi, u bilan bog‘lanadigan metodning
  argumentlar turi uchun **asosiy (baza) tur** bo‘lishi mumkin.
- Delegatning qaytaruvchi turi (return type) ham metodning natijasiga
  nisbatan **baza tur** bo‘lishiga ruxsat beriladi.

Bu esa delegatlarning **moslashuvchan** va **polimorfik** bo‘lishiga imkon beradi.



Ko'p martali dlegatlar

- ho'sh meniki qirolimga nima dey;
- qirolinga bizdan alangali salom yetkaz(Ivan vasilivich kasbini o'zgartiradi b/f)

Ko‘p martali manzilga murojaat qilish — bu delegatlarning asosiy xususiyatlaridan biri.

Delegat bir nechta metodga bir vaqtning o‘zida murojaat qilishi mumkin.

Bunday delegatlarni multicast delegatlar deb atashadi.

Qanday ishlaydi?

Delegatga bir nechta metodlarni qo‘shish mumkin (+= operatori yordamida).

Delegat chaqirilganda, u ro‘yxatdagi barcha metodlarni ketma-ket chaqiradi.

Har bir metod o‘z navbatida bajariladi, va oxirgi metodning natijasi qaytariladi (agar natija bo‘lsa).

Agar metodlar void bo‘lsa, shunchaki ularning har biri chaqiriladi.

Misol:

csharp
Копировать
Редактировать
delegate void MyDelegate(string message);

void FirstMethod(string msg) {
    Console.WriteLine("First: " + msg);
}

void SecondMethod(string msg) {
    Console.WriteLine("Second: " + msg);
}

MyDelegate d = FirstMethod;
d += SecondMethod;

d("Salom!");
Natija:

makefile
Копировать
Редактировать
First: Salom!
Second: Salom!
Nima uchun kerak?

Hodisalar (events) ko‘pincha multicast delegatlardan foydalanadi.

Dasturda bir xil voqea yuz berganda, turli joylardagi bir nechta metodlar ishga tushishi kerak bo‘lsa, qulay.

Bu ko‘p foydalanuvchiga xabar berish, GUI elementlarda turli ishlarni bajarish uchun ishlatiladi.

E'tibor bering:

Agar qatordagi metodlardan birida istisno (exception) yuz bersa, keyingi metodlar chaqirilmasligi mumkin. Shuning uchun istisnolarni to‘g‘ri boshqarish zarur.

Multicast delegatlar .NET da Delegate.Combine yordamida hosil qilinadi.

Agar xohlasangiz, batafsil misollar yoki undan keyingi mavzuga o‘tamiz.
Fayl sifatida emas, mana shu ko‘rinishda berishni istasangiz, ayting!


ZNAKOMSTVO S ANONIMNYMI METODAMI (Anonymous Methods)
====================================================

💬 Iqtibos:  
"Nikto takogo eshche ne videl. Ponablyudaem."  
— kinofilm “Sobachye serdtse”dan.  
(Ma’nosi: “Hech kim bunaqasini ko‘rmagan. Kuzataylik.”)

1. ANONIM METOD NIMA?
----------------------

Anonymous method — bu **nomi yo‘q metod** bo‘lib, u **delegatga to‘g‘ridan-to‘g‘ri** bog‘lanadi.  
U odatda vaqtinchalik yoki qisqa ishlovchi metodlar uchun ishlatiladi.

✅ Foydalangan joylar:
- Mahalliy (local) funksiya sifatida
- Hodisalarga (events) ulanadigan qisqa funksiya sifatida
- Kodni soddalashtirish uchun

2. SINTAKSIS (C# da)
----------------------

```csharp
delegate void MyDelegate(string msg);

MyDelegate d = delegate(string txt)
{
    Console.WriteLine("Xabar: " + txt);
};

d("Salom, anonim metod!");

Qachon ishlatiladi
Hodisalar bilan ishlaganda (event handler)
Kodni soddalashtirishda
Vaqtinchalik, takrorlanmaydigan funksiyalar uchun

KAMCHILIKLARI:

Katta va murakkab metodlar uchun noqulay
Faqatgina delegatlar bilan bog‘lanadi
Qayta foydalanish uchun emas — lokal foydalanish uchun

FOYDALILIGI:

Kod qisqaradi
Metodni alohida joyda yozish talab qilinmaydi
Hodisalarni (events) tez va toza yozish mumkin


💡 LAMBDA IFODALAR (λ)

🎬 Kinodan iqtibos:  
— “E, hech qanday xavf yo‘q. Hech qanday kontrrevolyutsiya.”  
   ("It yuragi" filmidan)

📌 A. Umumiy tushuncha:

Lambda-ifodalar — bu anonim metodlarning raqobatchisi.  
Ikkalasining vazifasi bir xil: **delegat o‘zgaruvchisiga kod blokini biriktirish**, ya'ni "metod" sifatida ishlatish.

Farqi — qanday yozilishidadir:
- Anonim metodlar `delegate` bilan yoziladi
- Lambda — esa **oddiyroq va ixcham sintaksis**ga ega

---

📌 B. Sintaksis:

Lambda — bu ikki qismli ifoda:
    ➤ **Chap qism** — argumentlar (`(int x, int y)` yoki `x`)  
    ➤ **O‘ng qism** — metod tanasi (`{ return x + y; }`)  
Ikki qism orasida `=>` belgisi turadi. Bu belgi **"nimadir uchun"** degani — o‘q sifatida qaralsa bo‘ladi.

**Umumiy shakli:**

    (argumentlar) => { metod tanasi }

---

📌 C. Anonim metod va lambda solishtiruv:

Anonim metod:
```csharp
delegate int MyDel(int x);
MyDel d = delegate(int x) { return x * x; };
lambda bilan
MyDel d = (int x) => { return x * x; };
yoki soddalashtirilgan
MyDel d = x => x * x;

📌 D. Lambda yozishda soddalashtirish qoidalari:

Argument tiplarini yozmasa ham bo‘ladi, agar delegat tipi orqali aniqlanadigan bo‘lsa.
➤ x => x * x

Agar bitta argument bo‘lsa — () qavslar kerak emas.
➤ x => x + 1

Agar faqat bitta buyruq bo‘lsa — {} kerak emas.
➤ x => x * 2

Agar bitta return bo‘lsa — return yozmasa ham bo‘ladi.
➤ x => x + 1 bu return x + 1; degani.

Hodisalar(Event)
- Sharmandalik, Bu yerda sizlar nima qilayapsizlar
- biz haligi.... uxlayapmiz(B/F  Taqdir hazili yoki pardek yengl bo'ling)


C# - HODISALAR BO‘YICHA QISQA TUSHUNTIRISH VA IZOH

------------------------------------------------
1. HODISA NIMA?
------------------------------------------------
- Hodisa — bu obyektlar o‘rtasida avtomatik xabarnoma (signal) beruvchi mexanizm.
- Maqsad: bir obyekt ichida hodisa ro‘y bersa, boshqa obyektlar bunga metodlari orqali javob bersin.
- Hodisalar delegatga asoslanadi.

------------------------------------------------
2. DELEGAT BILAN BOG‘LIQLIK
------------------------------------------------
- Delegat — metodga ishora qiluvchi tur.
- Hodisalar aynan delegatlar orqali ishlaydi.

------------------------------------------------
3. HODISA E’LON QILISH SINTAKSISI
------------------------------------------------
public event MyDelegate MyEvent;

- public      -> tashqaridan ulanish uchun
- event       -> kalit so‘z
- MyDelegate  -> delegat turi
- MyEvent     -> hodisa nomi

⚠️ Agar "event" so‘zini olib tashlasak, oddiy field bo‘lib qoladi.

------------------------------------------------
4. OBUNA BO‘LISH (SUBSCRIBE)
------------------------------------------------
MyEvent += MyMethod;

- MyMethod — bu delegat imzosiga mos bo‘lgan metod.
- Metod avtomatik tarzda hodisa sodir bo‘lganda ishga tushadi.

⚠️ Obunani bekor qilish uchun:
MyEvent -= MyMethod;

------------------------------------------------
5. HODISANI TRIGGER QILISH (CHAQIRISH)
------------------------------------------------
if (MyEvent != null)
    MyEvent("Hodisa sodir bo‘ldi!");

⚠️ Hodisa faqat shu class ichida chaqirilishi mumkin!

------------------------------------------------
6. .NET STANDART KO‘RINISHI (EventHandler)
------------------------------------------------
public event EventHandler<EventArgs> MyEvent;

- EventHandler — maxsus delegat turi (imzo: void Handler(object sender, EventArgs e))
- EventArgs — parametr (hodisa haqidagi info)

------------------------------------------------
7. MUXTASAR XULOSA
------------------------------------------------
| Tushuncha      | Ma’no                                              |
|----------------|---------------------------------------------------|
| delegate       | Metodga ishora qiluvchi tur                       |
| event          | Delegat asosidagi xabarnoma mexanizmi             |
| +=             | Hodisaga metod ulash                              |
| -=             | Hodisadan metodni ajratish                        |
| Invoke         | Hodisani ishga tushirish (class ichida)           |
| EventHandler   | Tayyor delegat turi                               |
| EventArgs      | Hodisa haqida ma'lumot tashuvchi obyekt           |

------------------------------------------------
8. MISOL KOD
------------------------------------------------
public delegate void MyDelegate(string message);

public class MyClass
{
    public event MyDelegate MyEvent;

    public void Trigger()
    {
        MyEvent?.Invoke("Salom, hodisa sodir bo‘ldi!");
    }
}

class Program
{
    static void Main()
    {
        MyClass obj = new MyClass();
        obj.MyEvent += msg => Console.WriteLine("Xabar: " + msg);
        obj.Trigger();
    }
}


