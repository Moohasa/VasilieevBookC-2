REZYUME: KO'RSATKICHLAR (UKAZATELLER) — C#DA XOTIRAGA TO'G'RIDAN-TO'G'RI MURUJAAT

• Ko'rsatkich (pointer) — bu xotiradagi manzilni saqlaydigan maxsus o'zgaruvchi.  
  Masalan: agar `int x = 10;` bo'lsa, uning xotiradagi manzili mavjud.  
  Ko'rsatkich shu manzilni saqlaydi: `int* p = &x;`

• C#da ko'rsatkichlar faqat `unsafe` kontekstda ishlatiladi.  
  Chunki ular xotiraga bevosita kirish imkonini beradi — bu xavfli.  
  Shu sababli:  
  - Loyihaga `AllowUnsafeBlocks=true` sozlamasi kerak  
  - Kod `unsafe` blok ichida yoziladi

• Asosiy operatsiyalar:  
  - `&` — manzilni olish  
  - `*` — qiymatni o'qish yoki o'zgartirish  
  - `p++` — ko'rsatkichni keyingi elementga siljitish (ko'rsatkich arifmetikasi)

• Massivlar bilan ishlashda `fixed` operatori ishlatiladi:  
  Chunki garbage collector massivni siljitishi mumkin,  
  shu sababli uning manzilini "bog'lash" kerak:  
  ```csharp
  fixed (int* p = arr) { ... }

REZYUME: KO'RSATKICHLAR (UKAZATELLER) — C#DA XOTIRAGA TO'G'RIDAN-TO'G'RI MURUJAAT

Ko'rsatkich (pointer) nima?
----------------------------
Ko'rsatkich — bu boshqa o'zgaruvchining xotiradagi manzilini saqlaydigan maxsus o'zgaruvchi.  
Masalan: agar int x = 10; bo'lsa, uning xotiradagi manzili (masalan, 0x7fff23a1) mavjud.  
Ko'rsatkich shu manzilni saqlaydi: int* p = &x;

Nima uchun ko'rsatkich kerak?
-----------------------------
Odatda o'zgaruvchiga nomi orqali murojaat qilamiz.  
Lekin ba'zida:
- Tez ishlash kerak (katta massivlar, grafika, AI)
- Tashqi C/C++ kutubxonalari bilan ishlash kerak
- Xotirani qo'lda boshqarish kerak

Bunday hollarda ko'rsatkichlar juda qulay.

Ko'rsatkichni e'lon qilish
--------------------------
Ko'rsatkichni e'lon qilishda ikki narsa ko'rsatiladi:
1. Bu ko'rsatkich ekanligi (* belgisi bilan)
2. Qaysi turdagi o'zgaruvchiga ishora qilishi

Misol:
int* p;        // p — int turidagi o'zgaruvchiga ishora qiladi
double* q, r;  // q va r — double turidagi o'zgaruvchilarga ishora qiladi
char* s;       // s — char turidagi o'zgaruvchiga ishora qiladi

Eslatma: C#da double* q, r; yozuvida ham q, ham r ko'rsatkich hisoblanadi.  
C++da esa faqat q ko'rsatkich, r oddiy o'zgaruvchi bo'ladi.

Ko'rsatkichga manzil o'tkazish
------------------------------
& — adresni olish operatori

int x = 10;
int* p = &x;   // p endi x ning manzilini saqlaydi

Ko'rsatkich orqali qiymat o'qish yoki o'zgartirish
--------------------------------------------------
* — dereference (qiymatni olish) operatori

Console.WriteLine(*p);  // 10 - p ko'rsatayotgan joydagi qiymat
*p = 25;                // x ni 25 qilish
Console.WriteLine(x);   // 25

Nega unsafe kerak?
-------------------
C# — xavfsiz (safe) tildir. Garbage Collector (GC) xotirani avtomatik boshqaradi.  
Ko'rsatkichlar esa bevosita xotiraga kirish imkonini beradi — bu xavfli.

Shu sababli:
- Kod `unsafe` blok ichida yozilishi kerak
- Loyihaga `AllowUnsafeBlocks=true` sozlamasi qo'shilishi kerak

Misol:
unsafe
{
    int x = 10;
    int* p = &x;
    *p = 100;
}

Ko'rsatkich faqat value type uchun
----------------------------------
Ko'rsatkich faqat value type (struct, int, double, char...) uchun ishlatiladi.  
Class (reference type) uchun ko'rsatkich e'lon qilib bo'lmaydi.

Sababi: class obyektlariga murojaat allaqachon havola (reference) orqali amalga oshiriladi.  
Havola o'zi — allaqachon manzil.

Xotira bloklari va tur hajmi
----------------------------
- Xotira 1 bayt (8 bit) li bloklarga bo'linadi
- Har bir blokda manzil bor
- int — 4 bayt (32 bit) → 4 ta blok
- char — 2 bayt (16 bit) → 2 ta blok
- byte — 1 bayt → 1 ta blok

Ko'rsatkich faqat birinchi bayt manzilini saqlaydi, lekin turini bilish orqali qancha bayt egallashini biladi.

Ko'rsatkich arifmetikasi
------------------------
Ko'rsatkichni siljitish orqali massivlar bilan tez ishlash mumkin.

int[] arr = {10, 20, 30};
fixed (int* p = arr)
{
    Console.WriteLine(*p);      // 10
    Console.WriteLine(*(p+1));  // 20
    Console.WriteLine(*(p+2));  // 30
}

p+1 — p ni keyingi int elementga siljitadi (4 bayt oldinga)

Eslatma: Ko'rsatkich arifmetikasida oshish tur hajmiga qarab amalga oshiriladi:
- int* p → p++ → +4 bayt
- double* p → p++ → +8 bayt
- char* p → p++ → +2 bayt

Massivlar bilan ishlash — fixed operatori
-----------------------------------------
Massivlar xotirada ketma-ket joylashadi, lekin GC ularni siljitishi mumkin.

fixed operatori massiv manzilini "bog'lab" qo'yadi — GC siljitmaydi.

Misol:
int[] arr = {1, 2, 3, 4, 5};
unsafe
{
    fixed (int* p = arr)
    {
        for (int i = 0; i < 5; i++)
        {
            Console.Write(*(p + i) + " ");
        }
    }
}

Satrlar bilan ishlash
---------------------
Satrlar ham xotirada ketma-ket, lekin o'zgarmas (immutable).

string s = "Salom";
unsafe
{
    fixed (char* p = s)
    {
        for (int i = 0; i < 5; i++)
        {
            Console.Write(*(p + i));
        }
    }
}

Eslatma: Satrni o'zgartirish xavfli, lekin imkoniyat bor.

Ko'p qavatli ko'rsatkichlar (multilevel addressing)
---------------------------------------------------
int x = 10;
int* p = &x;
int** pp = &p;  // pp — ko'rsatkichga ishora qiladi

Console.WriteLine(**pp); // 10

- int* — int qiymatga ishora
- int** — int* ko'rsatkichga ishora
- Murakkab tuzilmalarda ishlatiladi

Nega ko'rsatkich — alohida tur?
--------------------------------
Adresni oddiy int da saqlab bo'ladimi? Yo'q.

Sababi:
- Ko'rsatkich ustida maxsus arifmetika amallar bajariladi
- p++ — p ni 1 emas, balki tur hajmi qadar siljitadi
- Ko'rsatkich — nafaqat raqam, balki xotiraga kirish vositasi

Shu sababli ko'rsatkichlar — maxsus tur, oddiy int emas.

Zamonaviy alternativalar
------------------------
C# 7.0+ da Span<T>, Memory<T> kabi xavfsiz alternativalar mavjud:

Span<int> span = stackalloc int[5];
span[0] = 10;

- Span<T> — xotiraga tez kirish, lekin unsafe emas
- stackalloc — stackda xotira ajratish
- Tavsiya etiladi: unsafe o'rniga Span<T> ishlating

XULOSA
------
• Ko'rsatkich — xotiradagi manzilni saqlaydigan o'zgaruvchi
• Faqat unsafe kontekstda ishlatiladi
• Faqat value type uchun
• fixed operatori massiv, satr ishlatilganda kerak
• Ko'rsatkich arifmetikasi — p++, p+i
• Zamonaviy usul: Span<T>, stackalloc

Eslatma: Ko'rsatkichlar — kuchli, lekin xavfli vosita.  
Faqat kerak bo'lganda, tushungan holda ishlating.
 KO'RSATKICHLAR BILAN ISHLASH — ASOSIY OPERATSIYALAR

Ko'rsatkichni e'lon qildingiz, endi nima qilish kerak?
------------------------------------------------------
Ko'rsatkichlar bilan ishlashda ikkita asosiy operatsiya mavjud:

1. O'zgaruvchining xotiradagi manzilini olish (&)
2. Ko'rsatkich orqali qiymatni o'qish yoki o'zgartirish (*)

Bu operatsiyalar — ko'rsatkichlar bilan ishlashning asosi.

1. MANZILNI OLISH — & OPERATORI
--------------------------------
& — "ampersand" operatori. U o'zgaruvchining xotiradagi manzilini qaytaradi.

Misol:
int n;     // Butun sonli o'zgaruvchi
int* p;    // Ko'rsatkich (int ga ishora qiladi)

p = &n;    // p ga n ning manzili o'tkazildi

Izoh:
- &n — n o'zgaruvchining xotiradagi manzili
- p — shu manzilni saqlaydi
- p endi n ga ishora qiladi

Shart: Ko'rsatkich turini o'zgaruvchi turi bilan mos bo'lishi kerak.
- int* p; → &n (int) — ✅ To'g'ri
- double* p; → &n (int) — ❌ Xato (tur farq qiladi)

2. QIYMATNI O'QISH YOKI O'ZGARTIRISH — * OPERATORI
--------------------------------------------------
* — "dereference" (qiymatni olish) operatori. Ko'rsatkich orqali qiymatga murojaat qiladi.

Misol:
*p = 123;              // p ko'rsatayotgan joyga 123 yoziladi
Console.WriteLine(*p); // p ko'rsatayotgan joydagi qiymatni chiqaradi

Izoh:
- *p — p manzilidagi qiymat
- *p = 123 → agar p = &n bo'lsa, n = 123 bo'ladi
- Console.WriteLine(*p) → n ning qiymatini chiqaradi

Boshqacha qilib aytganda:
- &n — n ning "manzilini" olish
- *p — p ning "qiymatini" olish

Bu ikkalasi — ko'rsatkichlar bilan ishlashning "olma-parda"si.

MASALAN:
int n = 10;
int* p;
p = &n;       // p endi n ning manzilini saqlaydi
*p = 25;      // n = 25
Console.WriteLine(n); // Natija: 25

Ko'rsatkich turining ahamiyati
------------------------------
Ko'rsatkichda tur ko'rsatiladi — bu nima uchun kerak?

Sababi:
- Har bir tur xotirada turli hajm egallaydi:
  - int — 4 bayt
  - double — 8 bayt
  - char — 2 bayt
- Ko'rsatkich faqat birinchi bayt manzilini saqlaydi
- Lekin turini bilish orqali qancha bayt o'qish/yozish kerakligini biladi

Masalan:
int* p = &x;
*p = 100;  // 4 bayt yoziladi

Agar tur noto'g'ri bo'lsa — noto'g'ri hajmda o'qish/yozish sodir bo'ladi → xatolar.

Shu sababli:
- Ko'rsatkich turi o'zgaruvchi turi bilan mos bo'lishi kerak
- Agar farq qilsa — tashqi o'tkazish (casting) kerak bo'ladi (keyinroq o'rganamiz)

Nega kod "nobezopasniy" (unsafe) hisoblanadi?
---------------------------------------------
Ko'rsatkichlar xotiraga bevosita kirish imkonini beradi. Bu quyidagi xavflarni keltirib chiqaradi:

1. Garbage Collector (GC) xotirani siljitishi mumkin → ko'rsatkich eskiradi
2. Noto'g'ri manzilga yozish — boshqa o'zgaruvchilarga ta'sir qiladi
3. Xotira o'qilmasa yoki buzilsa — dastur tushib ketadi

Shu sababli:
- Ko'rsatkichli kod `unsafe` blokda yoziladi
- Loyihada `Allow unsafe code` yoqilishi kerak

QANDAY QILINADI?

Visual Studio:
1. Loyiha ustida o'ng tugma → Properties
2. Build → Allow unsafe code (belgi qo'ying)

Yoki .csproj faylga:
<AllowUnsafeBlocks>true</AllowUnsafeBlocks>

Kod misoli:
unsafe
{
    int n = 10;
    int* p = &n;
    *p = 100;
    Console.WriteLine(n); // 100
}

Eslatma: `unsafe` — bu faqat ogohlantirish emas, balki **mehanizm**.  
U kompilyatorga: "Men buni tushunaman, xavfsizlikni o'zim boshqarayman" — deb aytadi.

XULOSA
------
• & — o'zgaruvchining manzilini olish
• * — ko'rsatkich orqali qiymatni o'qish yoki o'zgartirish
• Ko'rsatkich turi o'zgaruvchi turi bilan mos bo'lishi kerak
• Kod `unsafe` blokda yoziladi
• Loyihada `Allow unsafe code` sozlamasi yoqilishi kerak
• Asosiy maqsad: tezlik, tashqi kutubxonalarga murojaat, xotirani qo'lda boshqarish

Eslatma: Ko'rsatkichlar — kuchli, lekin xavfli vosita.  
Faqat kerak bo'lganda, tushungan holda ishlating.

__________________________________________
REZYUME: ADRES ARIFMETIKASI — KO'RSATKICHLAR BILAN ISHLASH

Adres arifmetikasi nima?
-------------------------
Adres arifmetikasi — bu ko'rsatkichlar ustida bajariladigan maxsus arifmetik amallar.  
Ular orqali:
- Ko'rsatkichni biror yo'nalishda siljitish
- Massivlar bilan tez ishlash
- Xotiradagi bloklar orasidagi masofani hisoblash
mumkin.

Ko'rsatkich — bu nafaqat raqam (manzil), balki tur (int*, char*, double*) ham bor.  
Shu sababli arifmetikada tur hajmi hisobga olinadi.

Xotira tuzilishi
----------------
- Xotira 1 bayt (8 bit) li bloklarga bo'linadi
- Har bir blokda manzil bor
- Manzillar o'suv tartibida: 0x1000, 0x1001, 0x1002, ...
- Qo'shni bloklar manzili orasidagi farq — 1

Tur bo'yicha blok hajmi:
- byte  — 1 bayt  (1 ta blok)
- char  — 2 bayt  (2 ta blok)
- int   — 4 bayt  (4 ta blok)
- double — 8 bayt (8 ta blok)

Ko'rsatkich har doim blokning birinchi bayt manzilini saqlaydi.

Ko'rsatkichlarni taqqoslash
---------------------------
Ko'rsatkichlarni quyidagi operatorlar bilan taqqoslash mumkin:
==, !=, <, >, <=, >=

Misol:
int* p = &arr[0];
int* q = &arr[3];

if (p < q) Console.WriteLine("p oldinroq joylashgan");

Natija: p ning manzili q dan kichik bo'ladi

Bu — manzillar son sifatida taqqoslanadi.

Ko'rsatkichlarning farqi
------------------------
Ikkita bir xil turdagi ko'rsatkich orasida farq hisoblanishi mumkin:

int* p = &arr[0];
int* q = &arr[5];
int farq = q - p;  // natija: 5

Farq — nechta **tur bloki** orqali siljiganligini ko'rsatadi:
- q - p = 5 → 5 ta int bloki (5 * 4 = 20 bayt)
- Agar char* bo'lsa: 5 * 2 = 10 bayt

Eslatma: farq manfiy bo'lishi ham mumkin:
p - q = -5

Ko'rsatkichga son qo'shish
---------------------------
Ko'rsatkichga butun son qo'shish orqali u keyingi elementga siljitiladi.

int* p = &arr[0];
int* r = p + 3;  // r endi arr[3] ni ko'rsatadi

Siljish hajmi:
- int* → +1 → +4 bayt
- double* → +1 → +8 bayt
- char* → +1 → +2 bayt

Agar p = 0x1000 bo'lsa:
- p + 1 = 0x1004 (int* uchun)

Ko'rsatkichdan son ayirish
--------------------------
int* p = &arr[5];
int* q = p - 2;  // q endi arr[3] ni ko'rsatadi

Bu — teskari siljish.

Ko'rsatkichni indekslash
------------------------
Ko'rsatkichni massiv kabi ishlatish mumkin:

int* p = &arr[0];
Console.WriteLine(p[2]);  // arr[2] qiymati

Bu quyidagiga ekvivalent:
*(p + 2)

Barcha indekslar ishlaydi:
p[0] → *(p + 0) → *p
p[3] → *(p + 3)
p[-1] → *(p - 1) — oldingi element

Mantiqiy qoidalar
-----------------
1. p[0] == *p  // har doim to'g'ri
2. p[k] == *(p + k)  // har doim to'g'ri
3. p + 1 — keyingi tur blokiga ishora qiladi
4. q - p — nechta tur bloki orqali siljiganligi

Misol:
int[] arr = {10, 20, 30, 40};
fixed (int* p = arr)
{
    Console.WriteLine(p[0]);  // 10
    Console.WriteLine(p[1]);  // 20
    Console.WriteLine(*(p + 2)); // 30
    Console.WriteLine(p[3]);  // 40
}

sizeof() operatori
------------------
Tur uchun ajratilgan bayt hajmini o'lchash uchun sizeof() ishlatiladi:

Console.WriteLine(sizeof(int));   // 4
Console.WriteLine(sizeof(char));  // 2
Console.WriteLine(sizeof(double)); // 8

Eslatma: sizeof() faqat unsafe kontekstda ishlaydi.

Adres arifmetikasining afzalligi
--------------------------------
- Massivlar bilan tez ishlash
- Chegaralarni tekshirishsiz murojaat (tez)
- Tashqi kutubxonalarga integratsiya
- Low-level dasturlash

Xavflari:
- Xotira xatolari (out of bounds)
- GC bilan ziddiyat
- Platformaga bog'liq (endianness)

XULOSA
------
• Ko'rsatkichlarni taqqoslash: ==, !=, <, >, <=, >=
• Ko'rsatkichlarning farqi: q - p → tur bloklari soni
• Ko'rsatkichga son qo'shish: p + k → k ta blok oldinga
• Ko'rsatkichdan son ayirish: p - k → k ta blok orqaga
• Ko'rsatkichni indekslash: p[k] == *(p + k)
• sizeof() — tur hajmini o'lchash
• Adres arifmetikasi — tur hajmiga qarab ishlaydi

Eslatma: Adres arifmetikasi — kuchli, lekin xavfli vosita.  
Faqat kerak bo'lganda, tushungan holda ishlating.


iqtibos;   ESLAB QOLING, QONUNLAR SIZLAR UCHUN EMAS, MENING KO'RSATMA BO'YICHA HARAKATGA TUSHAMIZ(Kapitan Vrungel sayohatlari B/F)

 STRUKTURA USTUNI KO'RSATKICHLAR — C#DA XOTIRAGA TO'G'RIDAN-TO'G'RI MURUJAAT

Ko'rsatkich nima?
-----------------
Ko'rsatkich (pointer) — bu boshqa o'zgaruvchining xotiradagi manzilini saqlaydigan maxsus o'zgaruvchi.  
Masalan: agar int x = 10; bo'lsa, uning xotiradagi manzili mavjud.  
Ko'rsatkich shu manzilni saqlaydi: int* p = &x;

Struktura ustuniga ko'rsatkich nima?
------------------------------------
Agar struktura faqat value type maydonlarga ega bo'lsa (int, char, double, boshqa struct),  
undan yaratilgan obyektning manziliga ko'rsatkich yaratish mumkin.

Misol:
struct Point
{
    public int X, Y;
}

Point p = new Point { X = 5, Y = 8 };
Point* ptr = &p;  // ptr — p ning manzilini saqlaydi

Eslatma: Agar struktura reference type (string, class) maydonlarga ega bo'lsa,  
ko'rsatkich yaratish xavfli, lekin hali ham mumkin — lekin uning ichki qurilishi murakkab.

Ko'rsatkich e'lon qilish
------------------------
Ko'rsatkichni e'lon qilishda:
- Struktura nomi yoziladi
- Undan keyin * (yulduzcha) qo'yiladi
- So'ng ko'rsatkich nomi

Misol:
MyStruct* pnt;

Bu yerda:
- MyStruct — struktura nomi
- * — ko'rsatkich belgisi
- pnt — ko'rsatkich nomi

Ko'rsatkichga manzil o'tkazish
------------------------------
& — adresni olish operatori

Point p = new Point { X = 5, Y = 8 };
Point* ptr = &p;

ptr endi p ning xotiradagi manzilini saqlaydi.

Ko'rsatkich orqali maydonga murojaat
------------------------------------
Ko'rsatkich orqali struktura maydonlariga murojaat qilishning ikki usuli bor:

1. Dereference orqali:
   (*ptr).X = 10;  // ptr ko'rsatayotgan joydagi X ni o'zgartirish

2. -> (strelochka) operatori orqali:
   ptr->X = 10;    // qisqaroq, o'qilishi osonroq

-> operatori faqat ko'rsatkichlar uchun ishlatiladi.

Misol:
ptr->X = 10;
ptr->Y = 20;
Console.WriteLine($"X = {ptr->X}, Y = {ptr->Y}"); // X = 10, Y = 20

Nega -> operatori qulay?
-------------------------
(*ptr).X — yozish uzun, qavslar kerak  
ptr->X — qisqaroq, tushunarli, C/C++ odatiga mos

Bu — faqat sintaktik qisqartirma, lekin dasturchilar orasida keng qo'llaniladi.

Xavfsizlik masalasi
-------------------
Ko'rsatkichlar faqat `unsafe` blokda ishlatiladi.  
Sababi: xotiraga bevosita kirish xavfli.

Loyihada `AllowUnsafeBlocks=true` sozlamasi kerak.

Misol:
unsafe
{
    Point p = new Point { X = 1, Y = 2 };
    Point* ptr = &p;
    ptr->X = 100;
    Console.WriteLine(p.X); // 100
}

Struktura ko'rsatkichlarining afzalliklari
-----------------------------------------
• Tez ishlash — maydonlarga to'g'ridan-to'g'ri kirish
• Massivlardagi strukturalar bilan ishlashda samarali
• Tashqi kutubxonalarga (C/C++) murojaatda kerak
• Xotirani qo'lda boshqarish

Kamchiliklari
-------------
• Xavfli kod
• Garbage Collector (GC) xotirani siljitishi mumkin
• `fixed` operatori kerak bo'lishi mumkin (agar massivda saqlansa)

fixed operatori
---------------
Agar strukturalar massivda saqlansa, GC ularni siljitishi mumkin.

fixed (Point* p = points)
{
    p->X = 10;        // birinchi element
    (p + 1)->Y = 20;  // ikkinchi element
}

`fixed` — massiv manzilini vaqtincha "bog'lab" qo'yadi.

Zamonaviy alternativalar
------------------------
C# 7.0+ da `Span<T>`, `ref` strukturalar kabi xavfsiz alternativalar mavjud.

Misol:
Span<Point> span = stackalloc Point[10];
span[0].X = 5;
span[1].Y = 8;

• `Span<T>` — xotiraga tez kirish, lekin `unsafe` emas
• Tavsiya etiladi: `unsafe` o'rniga `Span<T>` ishlating

 FIXED INSTRUKTSIYASI — KO'RSATKICHLAR VA XOTIRA XAVFSIZLIGI

SITUATSIYA: NIMA UCHUN FIXED KERAK?

Tasavvur qiling:
- Dasturda klass obyekti yaratilgan
- Ob'ektning `int` kabi qiymatli maydoni bor
- Siz ushbu maydonga ko'rsatkich yaratmoqchisiz

LEKIN:
- Ob'ekt heapda saqlanadi
- Garbage Collector (GC) ob'ektni o'chirib tashlashi mumkin
- Agar ob'ekt o'chirilsa — ko'rsatkich "osilib qoladi" (dangling pointer)
- Bu — xavfli holat: xotiraga noto'g'ri kirish, dastur tushib ketishi

SHU SABABLI:
- Ko'rsatkich orqali ob'ekt maydoniga murojaat qilishda
- Ob'ekt o'chirilmasligini ta'minlash kerak
- Buning uchun `fixed` operatori ishlatiladi

FIXED NIMA QILADI?

`fixed` — bu operator, GC ni:
- "Bu ob'ektga hali murojaat bor, o'chirma!"
— deb ogohlantiradi

Shu sababli:
- `fixed` blok bajarilayotganda
- Ob'ekt heapdan o'chirilmaydi
- Ko'rsatkich xavfsiz ishlaydi

FIXED SYNTAXI

fixed(tur* ko'rsatkich = &maydon) 
{
    // Bu yerda ko'rsatkich xavfsiz ishlatiladi
    // GC ob'ektning o'chirilishini bloklaydi
}

MASALAN:
class MyClass 
{
    public int value;
}

MyClass obj = new MyClass();
unsafe 
{
    fixed(int* p = &obj.value) 
    {
        *p = 100;  // xavfsiz yozish
        Console.WriteLine(*p);
    }
}
// fixed blok tugagach, ko'rsatkich ishlamaydi

QANDAY ISHLAYDI?

1. `&obj.value` — obj.value maydonining manzilini oladi
2. `fixed` — shu manzilni "bog'lab" qo'yadi
3. GC: "Ah, hali ishlatilmoqda" — deydi
4. Blok tugagach, bog'lanish bo'lib, GC ob'ektga kirish mumkin

Eslatma: 
- `fixed` faqat `unsafe` kontekstda ishlaydi
- Ko'rsatkich faqat blok ichida mavjud
- `fixed` faqat value type maydonlar uchun ishlaydi

QAYERDA KERAK?

- Massivlar bilan ishlashda
- Tashqi kutubxonalarga murojaatda
- Tez ishlash kerak bo'lganda

XULOSA

• `fixed` — GC ni to'xtatmaydi, lekin ob'ektning o'chirilishini vaqtincha bloklaydi
• Faqat `unsafe` da ishlaydi
• Ko'rsatkich faqat blok ichida mavjud
• Ob'ekt maydoniga murojaat qilishda xavfsizlikni ta'minlaydi
• Massivlar, satrlar, strukturalar uchun ishlatiladi

Eslatma: 
`fixed` — xavfli kodni xavfsizlashtiruvchi vosita. 
Faqat kerak bo'lganda ishlatiladi.


REZYUME: KO'P MANZILLI ADRESATSIYA (MULTI-LEVEL ADDRESSING) — C#DA KO'RSATKICHLAR USTI KORSATKICH

Ko'p manzilli adresatsiya nima?
-------------------------------
Ko'rsatkichlar faqat o'zgaruvchilarga emas, balki **boshqa ko'rsatkichlarga ham** ishora qilishi mumkin.

Ya'ni:
- Birinchi ko'rsatkich — o'zgaruvchining manzilini saqlaydi
- Ikkinchi ko'rsatkich — birinchi ko'rsatkichning manzilini saqlaydi
- Uchunchi ko'rsatkich — ikkinchi ko'rsatkichning manzilini saqlaydi

Bu — "ko'rsatkich ustida ko'rsatkich" yoki "ko'p manzilli adresatsiya" deyiladi.

Tasavvur qiling:
- A — xonadon raqami (o'zgaruvchi)
- B — A manzilini yozib qo'yganda: "A ni manzili — 101-xonadon"
- C — B manzilini yozib qo'yganda: "B manzili — 2-qavat"
- D — C manzilini yozib qo'yganda: "C manzili — 3-uy"

Shunday qilib:
A ← B ← C ← D
Har biri oldingisining manzilini saqlaydi.

Ko'rsatkichlarda ham shunday:
int x = 10;
int* p = &x;    // p — x ning manzili
int** pp = &p;  // pp — p ning manzili
int*** ppp = &pp; // ppp — pp ning manzili

Ko'rsatkich e'lon qilish qoidasi
--------------------------------
Ko'rsatkich e'lon qilishda:
- Tur nomi yoziladi (masalan, int)
- So'ng * qo'yiladi — nechta * bo'lsa, shuncha manzil darajasi
- Ko'rsatkich nomi

Misol:
int* p;     // p — int ga ishora qiladi
int** pp;   // pp — int* ga ishora qiladi (ko'rsatkichga ishora)
int*** ppp; // ppp — int** ga ishora qiladi

Har bir * — "manzil" darajasini bittaga oshiradi.

Ko'rsatkich orqali qiymat o'qish yoki o'zgartirish
--------------------------------------------------
int x = 10;
int* p = &x;
int** pp = &p;

// x qiymatini o'qish:
Console.WriteLine(x);     // 10
Console.WriteLine(*p);    // 10
Console.WriteLine(**pp);  // 10

// x qiymatini o'zgartirish:
x = 20;
*p = 30;
**pp = 40;  // barchasi x ni o'zgartiradi

Ko'rsatkichlarni o'zgartirish
-----------------------------
// p endi boshqa o'zgaruvchiga ishora qilsin
int y = 100;
*pp = &y;  // **pp = &y emas, *pp = &y
// chunki pp — p ning manzilini saqlaydi
// *pp — p ning o'zini (ya'ni p = &y)

Natijada:
p = &y;
**pp = 50;  // y = 50

QAYERDA KERAK?

Ko'p manzilli ko'rsatkichlar kamdan-kam hollarda ishlatiladi, lekin:
- Tashqi kutubxonalarga (C/C++) murojaatda
- Dinamik massivlar bilan ishlashda (masalan, 2D massiv)
- Sistemaga yaqin dasturlashda
- Low-level tizimlarda

Misol: 2D massiv (C uslubida)
int** matrix = (int**)malloc(3 * sizeof(int*));
for (int i = 0; i < 3; i++)
    matrix[i] = (int*)malloc(3 * sizeof(int));

matrix[0][0] = 1;

C#da esa:
int[][] jagged = new int[3][];
for (int i = 0; i < 3; i++)
    jagged[i] = new int[3];

jagged[0][0] = 1;

