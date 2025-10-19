Astronavtlar, halogi  gayka shumi
u yerda... zanglagan gayka azizim


Abstrakt klass – bu to‘liq emas bo‘lgan klass. Ya'ni, undan bevosita obyekt (ya’ni new orqali) yaratib bo‘lmaydi. U bazaviy (asosiy) klass bo‘lib xizmat qiladi va boshqa klasslar undan meros olib, undagi abstrakt metodlarni to‘ldirishi kerak.

misol uchun 
abstract class Astronavt
{
    public string Ism { get; set; }

    // Bu metodni har bir voris klass o‘zi to‘ldiradi
    public abstract void IshBajar();
}
Abstrakt klassni oddiy obyekt kabi chaqirib bo‘lmaydi

// Xatolik beradi:
// Astronavt a = new Astronavt(); ❌
lekin undan meros olib klass yoziladi

class KosmikMexanik : Astronavt
{
    public override void IshBajar()
    {
        Console.WriteLine("Zanglagan gaykani burayapti...");
    }
}
Bu yerda KosmikMexanik – Astronavtdan meros olgan va IshBajar() metodini to‘ldirgan klass.
abstract class Astronavt
{
    public abstract void IshBajar();
}

class Mexanik : Astronavt
{
    public override void IshBajar()
    {
        Console.WriteLine("Rjavaya gaykani burayapti, komandir!");
    }
}

class Dasturchi : Astronavt
{
    public override void IshBajar()
    {
        Console.WriteLine("Komp’yuterga yangi kod yozmoqda...");
    }
}

class Program
{
    static void Main()
    {
        Astronavt a1 = new Mexanik();
        Astronavt a2 = new Dasturchi();

        a1.IshBajar();  // => Rjavaya gaykani burayapti, komandir!
        a2.IshBajar();  // => Komp’yuterga yangi kod yozmoqda...
    }
}
 Nima uchun kerak bu?
Kodni modullashtirish uchun: umumiy struktura bir joyda, tafsilotlar esa voris klasslarda.

Yirik dasturda tartib va dizaynni saqlashga yordam beradi.

Turli xil xatti-harakatlarni (behavior) birgina interfeys yoki abstrakt klass orqali boshqarish mumkin.
Bu sarlavha kinoyali hazil: astronavtlar murakkab ish bilan shug‘ullanayotgandek tuyulsa-da, aslida "zanglagan gaykani" burashmoqda. Bu hazil orqali muallif oddiy amaliy ish ortidagi murakkab tuzilmani (ya'ni C#’dagi abstrakt klasslarni) qiziqarli tarzda tushuntirmoqchi bo‘lgan.

Abstrakt metod ta’rifiga ko‘ra virtual hisoblanadi. Biroq, abstrakt metodni e’lon qilishda virtual kalit so‘zi ishlatilmaydi. Shuningdek, shuni hisobga olish kerakki, abstrakt metod statik (static) bo‘la olmaydi.

🔹 Abstrakt metod — virtual metodga o‘xshaydi:
Har doim voris klass (ya'ni undan meros olgan klass) tomonidan qayta yozilishi (override) kerak.

Bu xatti-harakat virtual metodlarga xos.

🔸 Lekin virtual deb yozish shart emas:


abstract class Hayvon
{
    public abstract void OvozChiqar(); // Bu virtualga teng bo‘lsa-da, `virtual` yozilmaydi
}
Yuqoridagi kodda OvozChiqar() metodi aslida virtual, lekin virtual deb yozilmagan. Chunki abstract deb yozishning o‘zi yetarli.
abstract class Test
{
    // Bu xatolik beradi:
    // public abstract static void TestMetod(); ❌
}
Sababi:

Statik metod klassga bog‘langan (obyektga emas),

Abstrakt metod esa obyektga bog‘liq bo‘ladi va voris klass uni bajarishi kerak.

Statik metodni override qilib bo‘lmaydi, shuning uchun u abstract bo‘la olmaydi.

Xulosa qilib aytganda:

Har bir abstrakt metod — bu virtual metod kabi ishlaydi;

virtual so‘zini yozish shart emas;

Abstrakt metodni static qilish mumkin emas.




Agar klass abstract kalit so‘zi bilan e’lon qilinsa, u abstrakt klass bo‘ladi, hatto uning ichida birorta ham abstrakt metod bo‘lmasa ham.
Abstrakt klassdan meros olayotgan voris klassda bazaviy klassdagi barcha abstrakt metodlarni qayta yozish (override qilish) shart emas.
Agar hammasi qayta yozilmasa, unda voris klass o‘zi ham abstrakt bo‘lib qoladi va u ham abstract kalit so‘zi bilan e’lon qilinishi shart.

1. Abstrakt metodsiz ham abstrakt klass bo‘lishi mumkin:
csharp

abstract class Transport
{
    public void Xabar()
    {
        Console.WriteLine("Bu transport vositasi.");
    }
}
Bu yerda Transport klassi abstract, lekin hech qanday abstract metod yo‘q. Bu ruxsat etiladi.
Nega kerak bu? Chunki Transportdan bevosita obyekt yasashni xohlamaymiz, faqat vorislar orqali foydalanamiz.


 2. Barcha abstrakt metodlarni override qilmasangiz – voris klass ham abstract bo‘ladi:
abstract class Hayvon
{
    public abstract void Ovoz();
    public abstract void Harakat();
}

abstract class Qush : Hayvon
{
    public override void Ovoz()
    {
        Console.WriteLine("Chirillaydi");
    }

    // Harakat() hali override qilinmadi => Qush ham abstract bo‘lishi kerak
}
Agar Qush klassi Harakat() metodini override qilmasa, u hali to‘liq emas va o‘zi ham abstract deb e’lon qilinishi kerak.

 Agar barcha metodlar override qilinsa:
csharp

class Qaldirg‘och : Qush
{
    public override void Harakat()
    {
        Console.WriteLine("Uchadi");
    }
}

Holat	Natija
abstract klassda abstract metod bo‘lmasa ham bo‘ladi      	✅
Voris klass barcha abstract metodlarni override qilmasa	        O‘zi ham abstract bo‘lishi kerak
abstract klassdan obyekt yaratib bo‘lmaydi	                ✅


**Property (xususiyat) va indeksatorlar ham abstrakt bo‘lishi mumkin.
Abstrakt property yoki indeksatorni e’lon qilishda abstract kalit so‘zi ishlatiladi.
Property tanasida get va set kabi aksessorlarning tana qismi yozilmaydi — faqat get; yoki set; (yoki ikkalasi) ko‘rsatiladi.
Agar property faqat get yoki setdan birini ishlatsa, faqat o‘sha biri yoziladi.
Voris klassda bunday property yoki indeksator override kalit so‘zi bilan e’lon qilinadi (metoddagi kabi).
Bunda, abstrakt klassda qaysi aksessorlar (get yoki set) ko‘rsatilgan bo‘lsa, voris klassda ham aynan shu aksessorlar to‘liq ta’riflanishi kerak.
**

 1. Abstrakt property qanday yoziladi:
csharp
 abstract class Inson
{
    public abstract string Ism { get; set; }
}
Bu yerda Ism nomli abstrakt property e’lon qilinmoqda. Bu:

string turdagi qiymatga ega bo‘ladi;

get va set mavjud, lekin tanasi yo‘q — faqat e’lon qilingan.

🔸 2. Voris klassda override bilan to‘liq ta’riflash:
class Ishchi : Inson
{
    private string ism;

    public override string Ism
    {
        get { return ism; }
        set { ism = value; }
    }
}
Bu yerda get va set ikkala aksessor ham to‘liq ta’riflangan, chunki bazaviy (abstrakt) klassda ham ikkalasi mavjud edi.
 3. Faqat get bo‘lsa:
class Admin : Foydalanuvchi
{
    public override int ID
    {
        get { return 123; }
    }
}
 4. Indeksatorlar (indexer) uchun ham shu qoida:
abstract class Maqsadlar
{
    public abstract string this[int index] { get; set; }
}
Voris klassda quyidagicha bo‘ladi:

 
class Reja : Maqsadlar
{
    private string[] data = new string[10];

    public override string this[int index]
    {
        get { return data[index]; }
        set { data[index] = value; }
    }
}
			ITERFACELAR
	"Statue (Ayol haykali huddiAbstract class)bu yerda hech nima qila olmaydi. U ham ayol, bechora. U grafiga(grafning ayollari bir nechta) oshiq."(muhabbat formulasi)


Yuqorida biz abstrakt klasslar bilan ishlashning asosiy prinsiplarini ko‘rib chiqdik. Ko‘p bor takrorlanganidek, abstrakt klassni bazaviy klass sifatida ishlatish — voris klasslarni bitta "shablon" asosida yaratish imkonini beradi, ya’ni hamma vorislar bir xil metod va xossalarni oladi.

Lekin bu yerda bir "nozik masala" bor. Gap shundaki, C# tilida ko‘p martalik meros olish (ya’ni bitta voris klass bir nechta ota klassdan meros olishi) taqiqlangan. Boshqacha aytganda, siz birdaniga ikkita (yoki undan ko‘p) bazaviy klasslardan voris ola olmaysiz.

C# tilida siz faqat bitta ota klassdan meros ola olasiz:

class B : A  // OK — A dan voris

class C : A, B  // ❌ — Ikkita klassdan birdaniga meros olish mumkin emas


Nega bu muammo?
Faraz qiling, ikkita ota klassda bir xil nomli metod bor (void Show()). Agar siz ulardan ikkalasidan ham meros olsangiz, qaysi metodni olish kerakligini kompyuter aniqlay olmaydi. Bu mantiqiy to‘qnashuv (collision) deb ataladi.

Shu sababli C# bu muammoni butunlay yo‘q qilish uchun — ko‘p ota-klassdan meros olishni taqiqlagan.


Yechim: Interfeyslar
Ko‘p martalik meros olish o‘rniga, C# sizga interfeyslar orqali shunga o‘xshash imkoniyat beradi:

interface IPrintable
{
    void Print();
}

interface ISavable
{
    void Save();
}

class Document : IPrintable, ISavable
{
    public void Print() { /*...*/ }
    public void Save() { /*...*/ }
}


Tushuncha	    		Abstrakt Klass			Interfeys
Meros olish			Faqat bitta ota klassdan	Ko‘p interfeysdan
Kod bajarilishi			Bo‘lishi mumkin			Bo‘lmaydi
Foyda				Qayta foydalaniladigan logika	Polimorfizm va struktura
C# da ko‘p meros mumkinmi?	❌ Yo‘q				✅ Interfeyslar orqali mumkin






Bu unchalik yaxshi emas, chunki ko‘pincha bir nechta klasslarni "bitta yaxlit narsa"ga birlashtirish zarurati tug‘iladi. Masalan, C++ tilida (u C# tilining "ajdodi" hisoblanadi) bunday imkoniyat mavjud. Bu foydali imkoniyat, lekin ayni vaqtda xavfli ham. Chunki har bir klass o‘z-o‘zicha, mustaqil tarzda yozilgan.

Ularni bitta klassda birlashtirish esa qarama-qarshi holatlarga (konfliktlarga) olib kelishi mumkin. Shu sababli, C# tilida ko‘p martalik meros olish texnologiyasidan voz kechilgan. Uning o‘rniga interfeyslarni amalga oshirishga asoslangan boshqa texnologiya qo‘llaniladi.

Klasslarni birlashtirishdagi eng asosiy xavf — ularda metodlar borligi va bu metodlar ma’lum bir tarzda bajarilishi. Metod yozilgan paytda, u boshqa klassdagi metodlar bilan birgalikda ishlatiladimi — bu ko‘rilmagan bo‘ladi. Natijada — "kutilmagan noqulayliklar" paydo bo‘ladi.

Ammo agar faqat abstrakt metodli klasslarni birlashtirsak, bu muammo avtomatik yo‘qoladi — chunki abstrakt metodlarning bajarilishi yo‘q, ular faqat e’lon qilingan (tanasi yo‘q).

Faqat shuni ta’minlash kerakki — barcha metodlar abstrakt bo‘lsin. Oddiy abstrakt klassda esa bu har doim ham shunday emas. Shuning uchun interfeyslarga ehtiyoj tug‘iladi.

Interfeys — bu abstrakt metodlar, xususiyatlar (properties) va indeksatorlardan tashkil topgan blokdir. Aslida, u abstrakt klassga o‘xshaydi. Lekin abstrakt klassdan farqli o‘laroq, interfeysda hamma narsa butunlay abstrakt hisoblanadi.

Interfeys maxsus usul bilan ta'riflanadi, garchi interfeys ta'rifi klass ta'rifiga o‘xshasa ham.

Interfeysni ta'riflash uchun umumiy shablon quyidagicha bo‘ladi (quyuq shrift bilan ajratilgan qismi — kalit so‘zlar):

Interfeys a’zolarining aniq (ya’ni, explicit) amalga oshirilishi
— Mana, yer yuzida kim kimga nechchi marta o‘tirishi kerakligini qanday bilasiz?
— Xo‘p, bu asosan ko‘zga ko‘rinishiga qarab hal qilinadi...
(«Kin-dza-dza» kinosidan)

Dasturlashda, ayniqsa C# tilida, bir klass bir nechta interfeyslarni meros qilib olishi mumkin. Va bu interfeyslarda bir xil nomdagi metodlar, xususiyatlar (properties), yoki indeksatorlar bo‘lishi mumkin.

Masalan, ikkita interfeysda ham Show() degan metod bo‘lsa, va siz bularni bittasiga bitta metod qilib yozib qo‘ysangiz, qaysi Show() chaqirilayotgani noaniq bo‘lib qoladi.

Mana shu muammoni hal qilish uchun explicit implementation — ya’ni aniq amalga oshirish kerak bo‘ladi.

Explicit implementation qanday ishlaydi?
public void Show()
{
    Console.WriteLine("Show metod");
}
bunday metod barcha interfeyslar uchun umumiy bo‘ladi.

Explicit implementationda esa metodni quyidagicha yozasiz:
void IFirst.Show()
{
    Console.WriteLine("IFirst interfeysining Show metodi");
}

void ISecond.Show()
{
    Console.WriteLine("ISecond interfeysining Show metodi");
}
Bu holatda:

IFirst interfeysining Show() metodini chaqirsangiz — birinchi metod ishlaydi.

ISecond interfeysining Show() metodini chaqirsangiz — ikkinchi metod ishlaydi.

Shunday qilib, bir klassda ikkita bir xil nomdagi metodni to‘liq alohida saqlashingiz mumkin.

Qayerlarda ishlatish qulay?
Agar siz klassda bir nechta interfeyslar bo‘lsa va ular bir xil nomdagi a’zolarga ega bo‘lsa.

Har bir interfeys uchun o‘ziga xos ish bajarilishi kerak bo‘lsa (masalan, turli logika).

Siz interfeys metodlarini faqat interfeys turidagi o‘zgaruvchi orqali chaqirilishini xohlasangiz (ya’ni, klass orqali emas, faqat interfeys orqali).

Qayerlarda explicit implementation o‘rinli emas yoki kerak emas?
Agar interfeyslar o‘rtasida nomlar to‘qnashuvi yo‘q bo‘lsa.

Agar siz metodlarni har doim oddiy, umumiy usulda chaqirishni xohlasangiz.

Kodingizni soddalashtirmoqchi bo‘lsangiz va murakkablikni oshirmaslikni istasangiz.

Misol
interface IFirst
{
    void Show();
}

interface ISecond
{
    void Show();
}

class MyClass : IFirst, ISecond
{
    void IFirst.Show()
    {
        Console.WriteLine("IFirst interfeysining Show metodi");
    }

    void ISecond.Show()
    {
        Console.WriteLine("ISecond interfeysining Show metodi");
    }
}

class Program
{
    static void Main()
    {
        MyClass obj = new MyClass();

        // obj.Show();  // Bu xato, chunki Show metodi explicit implemented va bevosita chaqirib bo‘lmaydi

        IFirst first = obj;
        first.Show();  // Natija: IFirst interfeysining Show metodi

        ISecond second = obj;
        second.Show(); // Natija: ISecond interfeysining Show metodi
    }
}
Qo‘shimcha:
Explicit implementation qilingan metodlar faqat interfeys turidagi o‘zgaruvchi orqali chaqiriladi.

Klass turi orqali chaqirish xatolik bo‘ladi yoki ishlamaydi.



