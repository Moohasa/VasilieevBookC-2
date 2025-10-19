MAVZU: SANOVCHI TURLAR VA STRUKTURALAR

"Xudoyim, nima uchun kalaflarsiz yurib yuribsiz?
Birinchidan, soqol olishingiz mumkin. Ikkinchidan, menga
gilemlarga parda tashlaysiz. Barcha gilemlarim esa forsdir."
— "It yurag'i" kinofilmdan

Ushbu bobda biz **sanovchi turlar** (enumeratsiyalar) va **strukturalar** bilan tanishamiz:  
ular nima, ular qanday e'lon qilinadi va qanday ishlatiladi?  
Bobni o'rgangandan so'ng quyidagilarni bilib olamiz:

• Sanovchi tur qanday e'lon qilinadi;
• Sanovchi turdagi o'zgaruvchi qanday yaratiladi va ishlatiladi;
• Struktura qanday e'lon qilinadi;
• Struktura klassdan nimasi bilan farq qiladi;
• Struktura namunasi qanday yaratiladi;
• Struktura namunalari bilan qanday amallar bajarish mumkin.

Barcha tushunchalar misollar orqali tushuntiriladi.

---

SANOVCHI TURLAR BILAN TANISHUV

"Vladimir Nikolayevich, insoniyat bir dona oy tosh uchun ming yillar sarfladi,  
bunda esa tirik boshqalaylik va noma'lum metall!"
— "Kin-dza-dza" kinofilmdan

**Sanovchi tur** — bu dasturchi tomonidan aniqlanadigan ma'lumotlar turi.  
Sanovchi turga tegishli o'zgaruvchi faqat **oldindan belgilangan butun sonli konstantalardan birining** qiymatini qabul qilishi mumkin.  
Ushbu konstantalarning ro'yxati sanovchi turning o'zini aniqlaydi.

ESLATMA:
Boshqacha qilib aytganda, bizda butun sonli konstantalar to'plami mavjud.  
O'zgaruvchi ushbu to'plamdagi bitta konstantani tanlaydi.  
Bu to'plam esa o'zgaruvchiga tegishli bo'lgan yangi ma'lumotlar turini hosil qiladi.  
Bunday tur **sanovchi tur** (enumeration) deb ataladi.

Shunday qilib, sanovchi tur e'lon qilinishi bilan dasturchi o'zgaruvchi qabul qilishi mumkin bo'lgan **cheklangan qiymatlar to'plamini** aniqlaydi.  
Bu qiymatlar barchasi butun sonlardir (standart ravishda `int` turida),  
lekin har biri o'ziga xos **nom**ga ega — ya'ni nomlangan konstantadir.

Dasturda sanovchi turdan foydalanish uchun avval uning turini e'lon qilish kerak.  
Tur e'lon qilingandan so'ng, uni o'zgaruvchilarni e'lon qilishda ishlatish mumkin.

Quyida sanovchi tur e'lon qilish namunasi keltirilgan:

enum Hayvonlar { Mushuk, It, Tulki, Bo'ri, Ayiq };

E'lon **enum** kalit so'zidan boshlanadi. Bu so'z yangi sanovchi tur e'lon qilinayotganini anglatadi.  
enum dan keyin **tur nomi** ko'rsatiladi — bu yangi ma'lumotlar turining nomi bo'ladi.  
Masalan, yuqoridagi misolda nomi — `Hayvonlar`.

Tur nomidan keyin jingalak qavslar `{}` ichida, vergul bilan ajratilgan holda **konstanta nomlari** keltiriladi.  
Bu konstantalarni avvaldan e'lon qilish shart emas — ularni sanovchida ko'rsatish bilan ular avtomatik e'lon qilinadi hamda boshlang'ich qiymat olishadi.

**Standart bo'yicha:**
- Birinchi konstanta — `0` qiymatini oladi,
- Ikkinchi konstanta — `1`,
- Uchinchisi — `2`,
- Va hokazo: har bir keyingi konstanta oldingisidan `1` ga katta.

Yuqoridagi misolda:
- Mushuk = 0
- It = 1
- Tulki = 2
- Bo'ri = 3
- Ayiq = 4

Endi `Hayvonlar` yangi ma'lumotlar turiga ega bo'ldik.  
Siz quyidagicha o'zgaruvchi e'lon qilishingiz va qiymat berishingiz mumkin:

Hayvonlar meningItim = Hayvonlar.It;

Bu yerda:
- `meningItim` — `Hayvonlar` turidagi o'zgaruvchi,
- `Hayvonlar.It` — uning qiymati (qiymati 1, lekin nomi "It").

Sanovchi turlar dasturda aniq, tushunarli, xatolarni kamaytiruvchi tur sifatida ishlatiladi.  
Masalan, ranglar, kunlar, oy lar, holatlar (status) kabi cheklangan qiymatlarni ifodalashda qo'l keladi.

SANOVCHI TURLAR BILAN TANISHUV

"Vladimir Nikolayevich, insoniyat bir dona oy tosh uchun ming yillar sarfladi,  
bunda esa tirik boshqalaylik va noma'lum metall!"
— "Kin-dza-dza" kinofilmdan

Sanovchi tur — dasturchi tomonidan aniqlanadigan ma'lumotlar turi.  
Sanovchi turga tegishli o'zgaruvchi faqat **oldindan belgilangan butun sonli konstantalardan birining** qiymatini qabul qilishi mumkin.  
Ushbu konstantalarning ro'yxati sanovchi turning o'zini aniqlaydi.

ESLATMA:
Boshqacha qilib aytganda, butun sonli konstantalar to'plami mavjud.  
O'zgaruvchi ushbu to'plamdagi bitta konstantani tanlaydi.  
Bu to'plam esa o'zgaruvchiga tegishli bo'lgan yangi ma'lumotlar turini hosil qiladi.  
Bunday tur **sanovchi tur** (enumeration) deb ataladi.

Shunday qilib, sanovchi tur e'lon qilinishi bilan dasturchi o'zgaruvchi qabul qilishi mumkin bo'lgan **cheklangan qiymatlar to'plamini** aniqlaydi.  
Bu qiymatlar barchasi butun sonlardir (standart ravishda `int` turida),  
lekin har biri o'ziga xos **nom**ga ega — ya'ni nomlangan konstantadir.

Dasturda sanovchi turdan foydalanish uchun avval uning turini e'lon qilish kerak.  
Tur e'lon qilingandan so'ng, uni o'zgaruvchilarni e'lon qilishda ishlatish mumkin.

Quyida sanovchi tur e'lon qilish namunasi keltirilgan:

enum Hayvonlar { Mushuk, It, Tulki, Bo'ri, Ayiq };

E'lon **enum** kalit so'zidan boshlanadi. Bu so'z yangi sanovchi tur e'lon qilinayotganini anglatadi.  
enum dan keyin **tur nomi** ko'rsatiladi — bu yangi ma'lumotlar turining nomi bo'ladi.  
Masalan, yuqoridagi misolda nomi — `Hayvonlar`.

Tur nomidan keyin jingalak qavslar `{}` ichida, vergul bilan ajratilgan holda **konstanta nomlari** keltiriladi.  
Bu konstantalarni avvaldan e'lon qilish shart emas — ularni sanovchida ko'rsatish bilan ular avtomatik e'lon qilinadi hamda boshlang'ich qiymat olishadi.

**Standart bo'yicha:**
- Birinchi konstanta — `0` qiymatini oladi,
- Ikkinchi konstanta — `1`,
- Uchinchisi — `2`,
- Va hokazo: har bir keyingi konstanta oldingisidan `1` ga katta.

Masalan:
enum Hayvonlar { Mushuk, It, Tulki, Bo'ri, Ayiq };

Bu e'lon orqali `Hayvonlar` nomli yangi sanovchi tur yaratiladi.  
Endi ushbu nomni ma'lumotlar turi sifatida ishlatish mumkin.

Masalan, o'zgaruvchi e'lon qilish:
Hayvonlar hayvon;

Bu o'zgaruvchi `Mushuk`, `It`, `Tulki`, `Bo'ri`, `Ayiq` qiymatlardan birini qabul qilishi mumkin.

Eslatma: bu konstantalar butun sonlardir:
- Mushuk = 0
- It = 1
- Tulki = 2
- Bo'ri = 3
- Ayiq = 4

Qiymatlar avtomatik ravishda belgilanadi.

SANOVCHI KONSTANTALARIGA MURAJAAT

Sanovchi konstantalari oddiy global konstantalardan farq qiladi.  
Ular faqat sanovchi nomi orqali murojaat qilinadi.

Masalan:
hayvon = Hayvonlar.It;

Bu yerda:
- `Hayvonlar` — sanovchi tur nomi,
- `It` — uning ichidagi konstanta,
- `Hayvonlar.It` — konstantaga to'liq murojaat.

Bu — standart usul: `TurNomi.KonstantaNomi`.

ASOSIY TURNI O'ZGARTIRISH

Standart bo'yicha sanovchi qiymatlari `int` sifatida saqlanadi.  
Lekin bu `byte`, `short`, `long` kabi boshqa butun sonli turga o'zgartirilishi mumkin.

Buning uchun tur nomidan keyin `:` va asosiy tur ko'rsatiladi:

enum Hayvonlar : byte { Mushuk, It, Tulki, Bo'ri, Ayiq };

Endi barcha qiymatlar `byte` sifatida saqlanadi (0 dan 255 gacha).

KONSTANTALARGA BOSHLANG'ICH QIYMAT BERISH

Siz konstantalarga o'z qo'lingiz bilan boshlang'ich qiymat berishingiz mumkin.

Misol:
enum Hayvonlar : byte { Mushuk, It, Tulki = 100, Bo'ri, Ayiq = 200 };

Bu holda:
- Mushuk = 0
- It = 1
- Tulki = 100  (ko'rsatilgan)
- Bo'ri = 101  (Tulki + 1)
- Ayiq = 200  (ko'rsatilgan)

Agar konstantaga qiymat berilmasa, u oldingisidan 1 taga katta bo'ladi.

MUHIM ES LATMA

Sanovchi konstantalari — butun sonlar bo'lsa ham, ular bilan **avtomatik tur o'zgartirish** qilmaydi.  
Masalan:
int n = Hayvonlar.It;   // ❌ Xato (C# da ruxsat etilmagan)
int n = (int)Hayvonlar.It; // ✅ To'g'ri — aniq tur o'zgartirish

Aksincha:
Hayvonlar h = (Hayvonlar)2; // h = Tulki

XULOSA:
Sanovchi tur dasturda aniq, tushunarli, xatolarni kamaytiruvchi vosita sifatida ishlatiladi.  
U cheklangan qiymatlarni (kunlar, oy lar, ranglar, statuslar) ifodalashda qo'l keladi.  
Turlarni aniq boshqarish, xotira tejash (byte ishlatish) ham imkoniyatdir.



STRUKTURALAR BILAN TANISHUV

"Yo'q, keling, biz Yerda, biror cho'ldamiz deb hisoblaymiz."
— "Kin-dza-dza" kinofilmdan

C# da strukturalar klasslarga o'xshaydi. Klasslarga nisbatan imkoniyatlari cheklangan, lekin struktura namunalari qiymat turiga mansub bo'lgani uchun ular bilan ishlash tezroq va samaraliroq bo'ladi. Endi batafsil ko'rib chiqaylik.

STRUKTURA NIMA?

Struktura ham klass kabi — ob'ektlar yaratish uchun andozadir (shablon). Struktura asosida yaratilgan ob'ektlarni **struktura namunasi** (instance) deb ataymiz.

Struktura e'lon qilish klassga juda o'xshaydi, farqi — `class` o'rniga `struct` kalit so'zidan foydalaniladi:

struct StrukturaNomi
{
    // Struktura tanasi: maydonlar, metodlar, xususiyatlar, voqealar
}

Struktura tarkibiga:
- Maydonlar (field)
- Metodlar
- Xususiyatlar (property)
- Indeksatorlar
- Voqealar (event)
Kirishi mumkin.

ESLATMA:
C++ da strukturalar faqat maydonlarni o'z ichiga oladi, metodlarni emas. Lekin C# da struktura klassga juda yaqin — u metodlarga ham ega bo'lishi mumkin.

STRUKTURALARNING ASOSIY XUSUSIYATLARI

1. **Konstruktorlar:**
   - Strukturalarda konstruktorlar bo'lishi mumkin.
   - Lekin **argumentlarsiz konstruktor (default constructor) e'lon qilish mumkin emas**.
   - Har bir struktura uchun **odatiy konstruktor avtomatik mavjud** (`new Struktura()`).
   - Siz faqat **argumentli konstruktorlarni** e'lon qilishingiz mumkin.

2. **Destrustor (finalize) yo'q:**
   - Strukturalarda `~Struktura()` kabi destrustor yozib bo'lmaydi.

3. **Vorislik (inheritance) yo'q:**
   - Struktura boshqa klass yoki strukturadan voris ola olmaydi.
   - Boshqa klass yoki struktura ham uning vorisi bo'la olmaydi.
   - Barcha strukturalar `object` dan voris olishadi (masalan, `object o = yangiNuqta;` ishlaydi).

4. **Dasturiy daraja (access modifier):**
   - Agar ko'rsatilmagan bo'lsa, struktura a'zolari `private` (yopiq) bo'ladi.
   - `protected` ishlatilmaydi, chunki vorislik yo'q.

5. **Maydonlarga boshlang'ich qiymat berish:**
   - Oddiy maydonlarga e'lon qilish joyida qiymat berib bo'lmaydi.
   - Faqat `static` yoki `const` maydonlarga boshlang'ich qiymat berish mumkin.

6. **Interfeyslarni amalga oshirish:**
   - Struktura interfeyslarni amalga oshirishi mumkin (masalan: `struct Nuqta : ICloneable`).

7. **Qiymatli tur (value type):**
   - Struktura **qiymatli tur** (value type), klass esa **ma'lumotga havola tur** (reference type).
   - Struktura o'zgaruvchisi **qiymatni o'zida saqlaydi**, klass esa **xotiradagi manzilni** (havolani) saqlaydi.
   - Strukturalarni o'zgartirish boshqa nusxalarga ta'sir qilmaydi.

8. **Namunani nusxalash:**
   - Struktura boshqasiga o'tkazilganda **barcha maydonlari nusxalanadi** (pobit kopiya).
   - Bu tez ishlashga imkon beradi, lekin katta hajmli strukturalar uchun xavfli bo'lishi mumkin.

STRUKTURA NEGA KERAK?

Savol: "Agar klass ham hamma narsani qilsa, nega struktura kerak?"

Javob: **Tezlik va xotira samaradorligi.**

- Klasslar xotiraning **heap** qismida saqlanadi, ularga kirish uchun **havola** kerak.
- Strukturalar **stack** da saqlanadi, ular bilan to'g'ridan-to'g'ri ishlanadi.
- Bu ularni ishlashini tezlashtiradi.

Masalan:
- `int`, `double`, `bool` — bular hamma C# da **struktura sifatida amalga oshirilgan**.
- Siz `int x = 5;` yozganda, `x` qiymatni o'zida saqlaydi — hech qanday havola yo'q.

STRUKTURA NAMUNASINI YARATISH

Struktura namunasi odatiy o'zgaruvchi kabi yaratiladi:

Nuqta nuqta1;  // Namuna yaratildi, lekin maydonlari noma'lum

Bu holda maydonlar ishlatishdan oldin boshlang'ich qiymat olishi kerak.

Agar konstruktor ishlatmoqchi bo'lsangiz:

Nuqta nuqta2 = new Nuqta(3, 4);

Bu yerda `new` operatori ishlatiladi, lekin struktura still heapda emas, stackda saqlanadi.

ODATIY KONSTRUKTOR (default)

Nuqta nuqta3 = new Nuqta();

Bu holda barcha maydonlar **boshlang'ich qiymatga ega bo'ladi**:
- `int` → 0
- `double` → 0.0
- `string` → null
- `bool` → false

Bu `new` operatori yordamida chaqirilganda amalga oshadi.

STRUKTURA BILAN ISHLASH

Namuna yaratilgandan so'ng, maydonlari va metodlari nuqta (`.`) orqali chaqiriladi:

nuqta1.x = 10;
nuqta1.y = 20;
nuqta1.ChopEt();

Bu klass bilan ishlashga o'xshaydi.

ESLATMA:
Strukturalarda ham xususiyatlar, indeksatorlar, voqealar, statik a'zolar bo'lishi mumkin. Ularni ishlatish ham klassga o'xshaydi.

XULOSA:

Struktura — bu **tez ishlaydigan, qiymatli tur**. U klassga o'xshaydi, lekin:
- Vorislik yo'q
- Heapda saqlanmaydi
- To'g'ridan-to'g'ri qiymat sifatida ishlatiladi
- Kichik ma'lumotlar uchun ideal (masalan: Nuqta, Rang, Vektor)

Masalan:
struct Nuqta
{
    public int x;
    public int y;

    public Nuqta(int x, int y)
    {
        this.x = x;
        this.y = y;
    }

    public void ChopEt()
    {
        Console.WriteLine($"Nuqta: ({x}, {y})");
    }
}

Keyin:
Nuqta p1 = new Nuqta(1, 2);
p1.ChopEt();

Strukturalar — C# ning kuchli tomoni: tez, xavfsiz, tushunarli.

MAVZU: STRUCT VS CLASS, STACK VA HEAP, VALUE TYPE VA REFERENCE TYPE

Bu — C# dasturlash tilining asosiy poydevori.  
Ular nima ekanligini tushunish — dasturchi sifatida o'sishingizning kaliti.

---

1. VALUE TYPE (Qiymatli tur) VA REFERENCE TYPE (Havola tur)

Tasavvur qiling: sizda ikkita kovchak bor.

🔹 1-KOVCHAK: ichida narsa (masalan, kalta) — bu **qiymatli tur**
🔹 2-KOVCHAK: ichida boshqa joyga yo'naltiruvchi xarita — bu **havola tur**

| Xususiyat          | Value Type (qiymatli)       | Reference Type (havola)       |
|--------------------|-----------------------------|-------------------------------|
| Qayerda saqlanadi? | Stack                        | Heap (xotiraning bosh qismi)  |
| Nusxalanish        | Qiymat nusxalanadi           | Havola nusxalanadi            |
| Tezlik             | Tez                          | Biroz sekin                    |
| Misollar           | int, double, bool, struct    | class, string, array, object  |

📌 Qisqacha:
- Value type — narsa o'zini o'zida saqlaydi
- Reference type — narsaning "manzilini" saqlaydi

---

2. STACK VA HEAP — XOTIRA QANDAY ISHLAYDI?

Xotira ikkita qismga bo'linadi:

🔹 STACK (tirnoq) — tez, tartibli, qisqa muddatli ma'lumotlar uchun
- O'zgaruvchilar, metod parametrlari, lokal o'zgaruvchilar
- LIFO (oxirgi kirgan, birinchi chiqadi)
- Har bir metod chaqirilganda yangi "qavat" qo'shiladi

🔹 HEAP (yig'indi) — katta, sekin, uzoq muddatli ma'lumotlar uchun
- Klass namunalari, massivlar, matnlar
- Dinamik xotira
- Tozalash: Garbage Collector (GC) tomonidan

📌 Misol:
int x = 5;              // Stackda: x = 5
MyClass obj = new MyClass(); // obj (havola) — Stackda, MyClass() — Heapda

---

3. STRUCT VS CLASS — FARQLAR

| Jihat               | struct (struktura)                           | class (klass)                              |
|---------------------|----------------------------------------------|--------------------------------------------|
| Tur                 | Value type                                   | Reference type                             |
| Yaratilish joyi     | Odatda Stackda                               | Heapda                                     |
| Nusxalanish         | Qiymat nusxalanadi (pobit kopiya)            | Havola nusxalanadi                         |
| Vorislik            | Yo'q                                         | Ha                                         |
| Konstruktor         | Argumentli e'lon qilish mumkin, default bo'lishi shart | Ixtiyoriy, default ham e'lon qilish mumkin |
| Destrustor          | Yo'q                                         | Ha                                         |
| null qiymat         | Bo'lmaydi (lekin Nullable<T> bilan mumkin)   | Ha                                         |
| Tezlik              | Tez (stackda, to'g'ridan-to'g'ri ishlaydi)   | Sezilarli sekin (havola orqali)            |
| Misollar            | Nuqta, Rang, Vektor, int, double             | Odam, Mashina, Dastur, List<T>             |

📌 Qoida:
- Kichik, oddiy, o'zgartirilmas ma'lumotlar uchun — struct
- Katta, murakkab, o'zgaruvchan ma'lumotlar uchun — class

---

4. AMALIY MISOL: STRUCT VS CLASS

struct NuqtaS
{
    public int x, y;
    public NuqtaS(int x, int y) { this.x = x; this.y = y; }
}

class NuqtaC
{
    public int x, y;
    public NuqtaC(int x, int y) { this.x = x; this.y = y; }
}

// Dastur
NuqtaS s1 = new NuqtaS(1, 2);
NuqtaS s2 = s1;
s2.x = 10;

Console.WriteLine(s1.x); // Natija: 1 (s1 o'zgarmadi)

NuqtaC c1 = new NuqtaC(1, 2);
NuqtaC c2 = c1;
c2.x = 10;

Console.WriteLine(c1.x); // Natija: 10 (c1 ham o'zgardi)

📌 Tushuntirish:
- s2 = s1 → s2 s1 ning qiymatini nusxaladi → alohida xotira
- c2 = c1 → c2 c1 ning havolasini oladi → bir xil ob'ekt

---

5. QACHON STRUCT, QACHON CLASS?

✅ struct ishlatish kerak:
- Kichik hajmli ma'lumot (2-16 bayt)
- O'zgartirilmas (immutable)
- Tez ishlash kerak
- Vorislik kerak emas
- Misollar: Nuqta, Rang, Vektor, Sanad, Vaqt

✅ class ishlatish kerak:
- Murakkab tuzilma
- Vorislik kerak
- Uzoq muddat ishlaydi
- Ko'p o'zgaruvchan
- Misollar: Foydalanuvchi, Buyurtma, OyinOb'ekti

---

6. QO'SHIMCHA: STRING — REFERENCE TYPE, LEKIN VALUE GA O'XSHAYDI

string s = "Salom";
string t = s;
t = "Alo";

Console.WriteLine(s); // "Salom" — o'zgarmadi

📌 Sabab: string — immutable (o'zgartirilmaydigan).  
Har bir o'zgartirishda yangi ob'ekt yaratiladi.

---

7. XULOSA

- struct — qiymatli tur, stackda, tez, nusxalanadi
- class — havola tur, heapda, sekin, havola ulanadi
- Stack — tez, qisqa muddatli
- Heap — sekin, uzoq muddatli
- Value type — qiymat nusxalanadi
- Reference type — havola nusxalanadi

Agar siz buni tushunsangiz — C# ning 80% asosini bilasiz.

---

📌 Eslatma: Bu tushunchalar barcha C# dasturchilari uchun majburiy.
Ular GUI, ASP.NET, OOP, LINQ, Entity Framework — hamma joyda qo'llaniladi.

Siz ularni tushunishingiz — kuchli dasturchi bo'lishingizning belgisi.