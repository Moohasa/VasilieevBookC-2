================================================================================
                           Umumiy turlar (Generics)
================================================================================

// BOSHI: FILM IQTIBOSI //
<<А пацаки и чатлане — это национальность?>>  
<<Patsaklar va chatlanlar — millatmi bu?>>  
— iz k/ф «Кин-дза-дза»  

// Izoh: Kin-dza-dza filmidan iqtibos. Bu yerda noaniqlik, farqlar — generik tilda tur noaniqligi bilan solishtirilmoqda.
// Generics ham tur (type) noaniq bo'lganda ishlatiladi — lekin umumiy algoritm bajariladi.

================================================================================
                        BOB: UMUMIY TURLAR (GENERIC TYPES)
================================================================================

Ushbu bobda umumiy turlar (generics) haqida gap ketadi. Bobni o'rganish jarayonida:
• Ma'lumot turini parametr sifatida qanday ishlatishni o'rganamiz;
• Umumiy metodlarni (tur parametrga ega bo'lgan) yaratish va ishlatishni o'rganamiz;
• Umumiy klasslar va strukturalar bilan tanishamiz — ularning maydonlari uchun tur parametr sifatida beriladi;
• Umumiy interfeyslarni yaratish va ishlatishni o'rganamiz;
• Umumiy delegatlarga ega bo'lamiz;
• Tur parametrlariga cheklovlar qo'yishni (constraints) o'rganamiz.

Shuningdek, umumiy turlarni ishlatish bilan bevosita yoki vositaviy bog'liq boshqa masalalar ham muhokama qilinadi.

================================================================================
                     MA'LUMOT TURINI PARAMETR SIFATIDA UZATISH
================================================================================

// YANA FILM IQTIBOSI //
<<А чем они друг от друга отличаются?>>
<<Ular bir-biridan nimasi bilan farq qiladi?>>
<<Ты что, дальтоник, Скрипач? Зеленый цвет от оранжевого отличить не можешь?>>
<<Sening ko'zing chiqdimi, Skripach? Yashil rangni olmaxordan ajrata olmayapsanmi?>>
— iz k/ф «Кин-дza-dza»

// Izoh: Bu yerda farqlar juda aniq — rang. Lekin dasturlashda ham ba'zi narsalar turiga qarab farq qiladi.
// Ammo agar algoritm bir xil bo'lsa, nega tur har doim aniq bo'lishi kerak?

================================================================================
                            GENERIKS NIMA?
================================================================================

Umumiy turlarning asosiy g'oyasi shundan iboratki, metodlar, klasslar, strukturalar, interfeyslar yoki delegatlar bilan ishlashda foydalaniladigan ma'lumot turini maxsus parametr orqali uzatish mumkin.

// QO'SHIMCHA TAHLIL:
// Generik — bu "umumlashtirilgan" degan ma'noni anglatadi.
// Masalan: int, string, User — barcha turlarda ishlaydigan metod yaratish.

// Diqqat!
// Ingliz tilidagi adabiyotlarda bu konstruksiyalar "generics" deb ataladi.
// Buni "umumlashuv" yoki oddiygina "umumiy turlar" deb tarjima qilish mumkin.
// Ba'zi joylarda "shablonlar" (C++ dan olingan termin) ham ishlatiladi.
// Lekin C# da "umumiy turlar" (generics) termini qabul qilingan.

================================================================================
                      MUAMMONI TUSHUNISH UCHUN MISOL
================================================================================

Nima uchun generics kerakligini tushunish uchun quyidagi vaziyatni tasavvur qiling:

Faraz qilaylik, ikkita bir xil turdagi argumentni qabul qilib, ularning qiymatini o'zaro almashtiradigan statik metod yaratmoqchimiz.

Masalan:
void Swap(int a, int b) { ... }
void Swap(string a, string b) { ... }
void Swap(double a, double b) { ... }

Qandaydir murakkab narsami? Yo'q!

Bu metodda bajariladigan algoritm deyarli hech qanday ma'lumot turiga bog'liq emas. Asosiy shart — ikkala argument ham bir xil turda bo'lishi kerak. Qaysi tur ekanligi esa ikkinchi darajali savol.

Agar biz har bir tur uchun alohida metod yozsak:
- Bu juda noqulay va samarasiz (bir xil kodni qayta-qayta yozish).
- Turli turlar soni cheksiz (biz o'zimiz yaratgan klasslar ham bor), barchasini qoplay olish iloji yo'q.

// NATIJA:
// Chiqish yo'li oddiy va chiroyli: Algoritmni yozamiz, lekin turini aniq bajarmaymiz.
// Buning o'rniga, tur "parametr" sifatida beriladi. Metod chaqirilganda, kompilyator turini aniqlab, mos versiyasini yaratadi.

// BU — UMUMIY METODLARNING ASOSIY G'OYASI.

================================================================================
                   UMUMIY KLASLAR BILAN ISHLASH MISO LI
================================================================================

Xuddi shu g'oya umumiy klasslar uchun ham qo'llaniladi.

Masalan, bir dona maydonga ega klass yaratmoqchimiz:
- Maydon ma'lum bir turdagi (int, string, Student va h.k.)
- Konstruktor ushbu turdagi bitta parametr qabul qilsin, uning qiymatini maydonga belgilasin.
- Get() metodi — maydon qiymatini chiqarsin.
- Set(value) metodi — yangi qiymat belgilasin.

Bunday klasslarni yaratishning algoritmi deyarli tur (type)ga bog'liq emas. Faqat shart:
- Maydon, konstruktor parametri va Set() metodi parametri bir xil turda bo'lsin.
- Shu turda Console.WriteLine() ishlatish ma'noli bo'lsin (ya'ni .ToString() ishlasin).

Endi tasavvur qiling — sizga int, string, bool, Person, Product kabi turdagi maydonga ega bir nechta klass kerak.

An'anaviy usulda:
- Har bir tur uchun alohida klass yozishingiz kerak.
- Har bir klass nomi farq qilishi kerak: IntContainer, StringContainer, BoolContainer...
- Kod esa deyarli bir xil bo'ladi — faqat tur nomi farq qiladi.

// MUAMMO:
// Kod takrorlanadi → dastur kattalashadi, xatolar ehtimoli ortadi, boshqarish qiyinlashadi.

// EHTIMOL YECHIM?
// Bitta klassni Object turida yozish: object field;

LEKIN:
// DIQQAT!
// Object asosida klass yaratish ham kamchiliklarga ega:
1. Type safety yo'q — istalgan tur kiritish mumkin, run-time xatolar.
2. Performance past — boxing/unboxing sodir bo'ladi (faqat value type lar uchun).
3. Casting kerak: (string)obj — xatolik ehtimoli.

// XULOSA:
// Bu ham yaxshi yechim emas.

================================================================================
                       YECHIM: UMUMIY KLASLAR (GENERIC CLASSES)
================================================================================

Bir nechta bir xil klasslarni yaratish o'rniga, bitta **umumiy klass** yaratishimiz mumkin.

Oddiy klassdan farqi shundaki, unda maydonning aniq turi ko'rsatilmaydi. Faqat "bu maydon bor, u biror turdagi" deyiladi.

Tur parametr sifatida belgilanadi. Obekt yaratilganda, qaysi tur ekanligi aniq bo'ladi.

Masalan:

public class Box<T>
{
    private T value;

    public Box(T value)
    {
        this.value = value;
    }

    public T GetValue() => value;
    public void SetValue(T newValue) => value = newValue;
}

Foydalanish:

var intBox = new Box<int>(42);
var nameBox = new Box<string>("Ali");

Console.WriteLine(intBox.GetValue()); // 42
Console.WriteLine(nameBox.GetValue()); // Ali

// AFZALLIKLARI:
✅ Kod takrorlanmaydi.
✅ Type safety — xatolar compile time da aniqlanadi.
✅ Yuqori performance — casting, boxing yo'q.
✅ Bir klass — barcha turlar uchun.

================================================================================
                     ABSTRAKTSIYA DARAJALARI HAQIDA
================================================================================

// DIQQAT!
Oddiy klass — obyekt yaratish uchun "tayanak". Ya'ni klass — obyektning shabloni.

Umumiy klass esa — **klasslarning shabloni**.

Soddaroq aytganda:
1. Siz `Box<T>` ni yozdingiz — bu hali obyekt emas.
2. `new Box<int>(5)` — endi `Box<int>` klassi paydo bo'ladi.
3. Undan obyekt yaratiladi.

Demak:
Umumiy klass → [T = int] → Aniq klass → Ob'yekt

Bu juda yuqori darajadagi abstraksiya.

// SHUNGA O'XSHASH:
- Umumiy struktura: struct Pair<T, U> { ... }
- Umumiy interfeys: IEnumerable<T>
- Umumiy delegat: Action<T>, Func<T, TResult>

Biz avval umumiy metodlar va klasslardan boshlaymiz.

================================================================================
                           KEYINGI QADAMLAR
================================================================================

Keyingi qismda quyidagilarni o'rganamiz:
- Umumiy metodlar (Generic methods)
- Cheklovlarni qo'llash (where T : class, where T : new() ...)
- Umumiy interfeyslar va delegatlar
- LINQ va IEnumerable<T> bilan ishlash

================================================================================
                             XULOSA
================================================================================

Umumiy turlar (Generics) — C# dagi eng kuchli imkoniyatlardan biri.
Ular orqali:
- Kod takrorlanishini oldini olasiz.
- Dasturingiz tezroq ishlaydi.
- Xatolar dasturni yig'ilish davrida (compile time) aniqlanadi.
- Kod biroz murakkab tuyulsa ham, u juda keng qo'llaniladi: List<T>, Dictionary<TKey,TValue>, LINQ, Entity Framework va boshqalarda.

// MASLAHAT:
Genericsni tushunish uchun avval oddiy misollar ustida ishlang.
Keyin o'z klasslaringizda sinab ko'ring.
================================================================================
                         O'ZBEKCHA TARJIMA VA TAHLIL: 
                       "ОБОБЩЕННЫЕ МЕТОДЫ" - UMUMIY METODLAR
================================================================================

// FILM IQTIBOSI //
<<Yo'q, sen ham patsak! Sen — patsak, u ham — patsak!>>

<<Ammo men — chatlanin! Ular esa — chatlanlar!>>
— iz k/ф «Кин-дза-дза»

// Izoh: Bu yerda "paцak" ham, "чатлан" ham — turli guruhlarga tegishli.
// Genericsda ham: tur har xil bo'lishi mumkin, lekin algoritm bir xil.
// Klassifikatsiya muhim, lekin umumiy xatti-harakat ham bor.

================================================================================
                   UMUMIY METODLAR BILAN TANISHUV
================================================================================

Shunday qilib, umumiy turlar (generics) bilan tanishuvimizni **umumiy metodlardan** boshlaymiz.

// QO'SHIMCHA TAHLIL:
// Avval statik umumiy metodlarni ko'ramiz.
// So'ngra oddiy (umumiy bo'lmagan) klasslardagi umumiy metodlarga o'tamiz.

================================================================================
                    UMUMIY METODNING ASOSIY FARQI
================================================================================

Oddiy metod bilan umumiy metod o'rtasidagi asosiy farq quyidagidan iborat:

> Umumiy metodni e'lon qilganda, ma'lumot turini aniqlovchi kalit so'z o'rniga **umumiy tur parametri** ishlatiladi — ya'ni tur nomi o'rniga `T` kabi maxsus identifikator.

Bu identifikator metod ichida tur sifatida ishlatiladi.

Masalan:
```csharp
public static void Print<T>(T value)
{
    Console.WriteLine(value);
}
(listing_01_(mavzular) -->> Listing_05_(mavzular) )


================================================================================
                         O'ZBEKCHA TARJIMA VA TAHLIL: 
                        "ОБОБЩЕННЫЕ КЛАССЫ" - UMUMIY KLASSLAR
================================================================================

// FILM IQTIBOSI //

<<Uef, shuncha kichik Patsakni shunchalik boy bo'lishni ko'rganmisiz kyuu?>>  


// Izoh: Bu yerda "kichik patsakni gugurtlarga boyligi" g'alati tuyuladi.
// Generik klass ham g'alati tuyulishi mumkin — lekin aynan kerakli joyda ajoyib ishlaydi.

================================================================================
                          UMUMIY KLASLAR NIMA?
================================================================================

Umumiy klass — bu ba'zi yoki barcha maydonlari **umumiy tur parametrlari** orqali ifodalangan klass.

Ma'lumot turlarining aniq qiymatlari **klass obyekti yaratilganda** aniqlanadi.

Nega bunday klasslar kerak? Ulardan qanday foyda bor?

Aslida, umumiy klass oddiy klassdan ham **yana yuqori darajadagi abstraksiya** hisoblanadi.

Masalan: ikkita maydonga ega obyektlar yaratmoqchimiz.

- Oddiy klassda: har bir maydonning turini aniq ko'rsatishingiz kerak:
  ```csharp
  class Pair
  {
      public int First;
      public string Second;
  }

Umumiy klassda: turlarni parametr sifatida beramiz:
class Pair<T, U>
{
    public T First;
    public U Second;
}
keyin obyekt turi ma'lum bo'ladi
var p1 = new Pair<int, string>(1, "Salom");
var p2 = new Pair<string, bool>("Aktiv", true);

Demak:

Umumiy klass — oddiy klass uchun shablon. 

Boshqacha aytganda, u bir xil struktura, lekin turli turlar uchun yaratilgan klasslarni "o'z ichiga oladi".

Bu yerda muhim jihat — klassda ikkita maydon bor, ularning turi nima ekanligi farqi yo'q.

================================================================================
QACHON UMUMIY KLASSLAR FOYDALI?
================================================================================

Umumiy klass quyidagi hollarda qulay:

✅ Obyektlarning tuzilishi bir xil, lekin ma'lumot turi har xil bo'lishi kerak bo'lsa
✅ Ma'lumotlarni saqlash uchun konteyner kerak bo'lsa
✅ Universal algoritmlar yozish kerak bo'lsa

Misol: Massiv konteyneri
Faraz qilaylik, ma'lumotlarni massiv sifatida saqlash uchun maxsus obyekt kerak.

Oddiy usulda:
class IntContainer { int[] data; ... }
class StringContainer { string[] data; ... }
Bu esa kod takrorlanishiga olib keladi.

Yechim — umumiy klass:

class ArrayContainer<T>
{
    private T[] data;

    public ArrayContainer(T[] arr)
    {
        data = arr;
    }

    public void Add(T item)
    {
        // massivga element qo'shish...
    }

    public T Get(int index)
    {
        return data[index];
    }
}

foydalanish esa 
var numbers = new ArrayContainer<int>(new int[]{1,2,3});
var names = new ArrayContainer<string>(new string[]{"Ali", "Vali"});
Tur (int, string) obyekt yaratilganda belgilanadi.

================================================================================
UMUMIY KLASNI YOZISH QOIDALARI
================================================================================

Umumiy klass oddiy klassga o'xshab yoziladi, faqat klass nomidan keyin <T> qo'shiladi.

Namuna:class Nom<T>
{
    // T — tur parametri
    private T value;

    public T GetValue() => value;
    public void SetValue(T val) => value = val;
}
yoki bir nechta tur kerak bo'lsa
class Pair<T, U>
{
    public T First;
    public U Second;
}
obyekt yaratish
Pair<int, string> pair = new Pair<int, string>();
pair.First = 100;
pair.Second = "Test";
yoki C# 3.0 dan boshlab
var pair = new Pair<int, string>(); // 'var' ham ishlaydi
🔔 Diqqat: Ob'ekt yaratilganda < > ichiga aniq turlar yoziladi. 

================================================================================
ABSTRAKTSIYA DARAJASI
================================================================================

// DIQQAT!
Oddiy klass → obyekt yaratish uchun "shablon"
Umumiy klass → klass yaratish uchun "shablon"

Soddaroq:

Siz Box<T> ni yozdingiz — bu hali obyekt emas.
new Box<int>() — endi Box<int> klassi hosil bo'ladi.
Shundan obyekt yaratiladi.
Shunday qilib:

Umumiy klass → [T = int] → Aniq klass → Obyekt 

Bu juda chuqur dasturlash tamoyili.

================================================================================
UMUMIY KLASNING AFZALLIKLARI
================================================================================

✅ Kod takrorlanmaydi — bitta klass barcha turlar uchun ishlaydi
✅ Type safety — xatolar compile time da aniqlanadi
✅ Yuqori tezlik — casting, boxing yo'q
✅ Moslashuvchan API — List<T>, Dictionary<TKey,TValue> kabi tayyor klasslarning asosi

================================================================================
REAL MISOL: MyList<T> — O'Z RO'YXATINGIZ
================================================================================

Keling, soddaroq umumiy klass yaratamiz:
class MyList<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public T Get(int index)
    {
        return items[index];
    }

    public int Count => items.Count;
}
foydalanish
var list = new MyList<int>();
list.Add(10);
list.Add(20);
Console.WriteLine(list.Get(0)); // 10

Bu List<T> ning o'zimiz yozgan versiyasi!

================================================================================
XULOSA: UMUMIY KLASLAR HAQIDA
================================================================================

📌 Umumiy klass — bu tur (type) noaniq bo'lgan, lekin struktura aniq bo'lgan klass.

📌 U orqali:

Kod takrorlanishini oldini olasiz
Barcha turlarda ishlaydigan universal klasslar yaratasiz
Dasturingiz tezroq, xavfsizroq bo'ladi
📌 Qo'llanilishi:

Konteyner klasslar (Stack<T>, Queue<T>)
Ma'lumotlar uzatish (Result<T>, ApiResponse<T>)
Entity Framework, LINQ, ASP.NET Core — hamma joyda!

================================================================================
                      
                      - UMUMIY STRUKTURALAR
================================================================================

// FILM IQTIBOSI //
<<Здравствуйте! Мы пацаки с планеты Земля.>>
<<Salom! Biz Yer sayyorasidan bo'lgan patsaklarmiz.>>
— iz k/ф «Кин-дза-дза»

// Izoh: Bu yerda oddiy odamlar boshqa olamliklar oldida o'zini tanishtiryapti.
// Dasturlashda ham: klasslar, strukturalar turli "dunyolarga" tegishli — lekin umumiy g'oyalarda uchrashadi.

================================================================================
                          UMUMIY STRUKTURALAR
================================================================================

Strukturalar ham umumiy (generik) ko'rinishda bo'lishi mumkin.

Asosiy g'oya, ularni yaratish va ishlatish tamoyili jihatdan **umumiy klasslar bilan deyarli bir xil**.

Farqi shundaki, bu erda biz **struktura** bilan ishlayapmiz — ya'ni qiymat turi (value type), shu sababli barcha odatdagi farqlar saqlanib qoladi.

Masalan:
- Struktura doim avtomatik ravishda `new` orqali yaratilmaydi
- Stackda saqlanadi (ko'pincha)
- Boxing/unboxing ehtimoli bor
- `null` bo'la olmaydi (agar nullable emas bo'lsa)

Lekin generics bilan ishlashda sintaksis bir xil:
- `<T>` parametr ishlatiladi
- Tur obyekt yaratilganda aniq bo'ladi
- Kod takrorlanmaydi

================================================================================
                    UMUMIY STRUKTURA YOZISH QOIDALARI
================================================================================

Umumiy strukturani yozish juda oddiy:

```csharp
struct Box<T>
{
    public T Value;

    public Box(T value)
    {
        Value = value;
    }

    public void Show()
    {
        Console.WriteLine($"Qiymat: {Value}, Tur: {typeof(T).Name}");
    }
}


================================================================================
                       
                     "ОБОБЩЕННЫЕ ИНТЕРФЕЙСЫ" - UMUMIY INTERFEYS LAR
================================================================================

// FILM IQTIBOSI //
<<А, вот видишь: у вас такой же оголтелый расизм, как и здесь, на Плюке!>>
<<A, ko'ryapsanmi: sizlarda ham Plyukada bo'lgani kabi dahshatli irqchiylik bor!>>

<<Только власть захватили не чатлане, а пацаки.>>
<<Faqat hokimyatni chatlanlar emas, balki patsaklar egallagan.>>
— iz k/ф «Кин-дза-дза»

// Izoh: Bu yerda ikki jamiyat o'rtasidagi farq noaniq — boshqaruv shakli farq qiladi, lekin g'alati qoidalar saqlanadi.
// Dasturlashda ham: klasslar har xil bo'lishi mumkin, lekin ularning "davlat tuzumi" (interfeysi) bir xil bo'lishi kerak.

================================================================================
                          UMUMIY INTERFEYSLAR NIMA?
================================================================================

Interfeys ham umumiy (generik) ko'rinishda bo'lishi mumkin.

> **Umumiy interfeys** — bu ma'lumot turini parametr sifatida qabul qiluvchi interfeys.

Masalan:
```csharp
interface IRepository<T>
{
    void Add(T item);
    T GetById(int id);
    void Delete(T item);
}


================================================================================
                        
               "ОБОБЩЕННЫЕ КЛАССЫ И НАСЛЕДОВАНИЕ" - UMUMIY KLASLAR VA MERO S OLISH
================================================================================

// FILM IQTIBOSI //
<<— А фамилию, позвольте узнать?>>
<<— Familiyangizni bilishim mumkinmi?>>

<<— Фамилию? Я согласен наследственную принять.>>
<<— Familiya? Men vorislik qilib olgan familiyani qabul qilaman.>>
— iz k/ф «Собачье сердце»

// Izoh: Bu yerda "meros" so'zi jiddiy ma'noda emas, balki g'alati tarzda ishlatilmoqda.
// Dasturlashda ham: meros olish oddiy ko'rinadi, lekin generik klasslardan meros olish — yanada murakkab, lekin kuchli imkoniyat.

================================================================================
                          UMUMIY KLASLAR VA MERO S OLISH
================================================================================

Avvalgi bo'limda ko'rgan umumiy interfeyslarni amalga oshirish mexanizmi **klasslarning meros olish** jarayoniga ham qo'llaniladi.

Asosiy g'oya juda sodda:

> **Bitta klass boshqa klassdan meros olishi mumkin, hatto agar ota-klass umumiy (generik) klass bo'lsa ham.**

Shu bilan birga:
- **Voris klass** ham umumiy bo'lishi mumkin
- Yoki **oddiy klass** ham bo'lishi mumkin

Bu esa dastur tuzilishida katta moslashuvchanlikka olib keladi.

---

### 🔄 QANDAY ISHLAYDI?

#### 1. Umumiy ota-klass
```csharp
class Base<T>
{
    protected T Value;
    
    public Base(T value)
    {
        Value = value;
    }

    public void Show()
    {
        Console.WriteLine($"Qiymat: {Value}, Tur: {typeof(T).Name}");
    }
}

================================================================================
                     
                      "ОБОБЩЕННЫЕ ДЕЛЕГАТЫ" - UMUMIY DELEGATLAR
================================================================================

// FILM IQTIBOSI //
<<— Ну и зараза же ты, родной...>>
<<— Sen ham yomon, do'stim...>>

<<— Он хуже. Он просто кю!>>
<<— U sendan ham yomondir. U shunchaki "kyu"!>>
— iz k/ф «Кин-дза-дза»

// Izoh: Bu yerda insonlarning xarakteri baholanmoqda.
// Dasturlashda ham: delegatlar turlicha xatti-harakat namoyon qiladi — lekin barchasi bitta g'oya atrofida birlashadi.

================================================================================
                          UMUMIY DELEGATLAR NIMA?
================================================================================

Delegat ham umumiy (generik) ko'rinishda bo'lishi mumkin.

> **Umumiy delegat** — bu ma'lumot turini parametr sifatida qabul qiluvchi delegat.

Bu orqali:
- Istalgan turga ega metodlarga havola qilish mumkin
- Kod takrorlanmaydi
- Type-safe ishlaydi

---

### 📌 E'XON QOIDASI

Umumiy delegatni e'lon qilishda, **delegat nomidan keyin `<T>`** qavs ichida tur parametri ko'rsatiladi.

Namuna:
```csharp
delegate void MyDelegate<T>(T arg);


================================================================================
                TUR PARAMETRLAR CHEKLOVI
================================================================================

// FILM IQTIBOSI //
<<Уйди отсюда! Как советовать, так все — чатлане, а как работать, так...>>
<<Tashqari chiq! Maslahat berasangiz — hamma chatlan, ishlash kerak bo'lsa — ...>>
— iz k/ф «Кин-дза-дза»

// Izoh: Bu yerda insonlar mas'uliyatni qabul qilmaydi.
// Dasturlashda ham: tur parametrlariga cheklov qo'ymasak, "hammasi ishlaydi" degan noto'g'ri fikr vujudga keladi.
// Shu sababli cheklovlar kerak — faqat ma'noli turlarga ruxsat berish uchun.

================================================================================
                          TUR PARAMETRLARIGA CHEKLOV LAR
================================================================================

Ba'zi hollarda umumiy metodlar, klasslar, strukturalar, interfeyslar yoki delegatlarni e'lon qilganda, **tur parametrlariga cheklov qo'ymoqchi bo'lamiz**.

Masalan:
- Faqat `class` lar uchun ishlasin
- Faqat `struct` lar uchun ishlasin
- Faqat konstruktoriga ega bo'lgan turlar uchun ishlasin
- Faqat ma'lum ota-klassdan meros olgan turlar uchun ishlasin
- Faqat ma'lum interfeysni amalga oshiruvchi turlar uchun ishlasin

Buning barchasi mumkin — va juda oson!

Agar umumiy tur parametri ixtiyoriy emas, balki **ma'lum talablarga javob berishi kerak bo'lsa**, unda `where` kalit so'zidan foydalaniladi.

### 📌 QOIDA:

```csharp
class ClassName<T> where T : [cheqlovlari]
{
    // Kod
}


