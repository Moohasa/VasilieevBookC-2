GRAFIK INTERFEYSLI DASTURLAR
Professor, bu dunyoda hech qachon bo'lmagan tajriba bo'ladi.
(k/f "It yuragi"dan)

Ushbu bobda grafik interfeysli dasturlarni yaratish bilan bog'liq masalalarni muhokama qilamiz. Xususan, quyidagilarni bilib olamiz:
• grafik interfeysli dasturlarni yaratishning asosiy tamoyillari qanday;
• forma oynasi qanday yaratiladi;
• grafik komponentlar qanday amalga oshiriladi;
• grafik komponentlar bilan bog'liq hodisalarni qayta ishlash uchun nima qilish kerak;
• grafikani ko'rsatishning ayrim imkoniyatlari haqida.

Albatta, bu biz bilan tanishishimiz kerak bo'lgan usullar va metodlarning to'liq ro'yxati emas. Bizning yo'limizda ko'plab yangi va qiziqarli narsalar bo'ladi, shu sababli ishga darhol kirishish maqsadga muvofiqdir.

GRAFIK INTERFEYS YARATISHNING TAMOYILLARI
— Janob Kaliostro, portret haqida nima deysiz?
— Portret bilan bir oz kuting, azizim! Avval haykaltaroshlik bilan hal qilsin.
(k/f "Sevgi formulasidan")

Grafik interfeysli dasturlarni yaratish bilan bog'liq mavzu juda ko'pyoqlidir va g'oyat keng. Biz obyektiv sabablarga ko'ra barcha masalalarni yoritishimiz mumkin emas, lekin eng muhim va asosiy jihatlarga e'tibor qaratishga harakat qilamiz. Avval grafik interfeysli dasturlarni yaratish texnologiyasining asosini tashkil qiluvchi asosiy tamoyillardan boshlaymiz.

Umumiy qilib aytganda, bizning vazifamiz — bajarilganda boshqaruv elementlari bilan oyna namoyish qiluvchi dasturiy kodni yozishdir. Bular tugmalar, ro'yxatlar, belgilash kataklari (checkbox), pereklyuchatellar (radio button) bo'lishi mumkin — elementlar ro'yxati juda keng, ammo baribir cheklangan. Elementlar orasida statiklar ham bor — masalan, matnli yorliq (label), asosiy vazifasi matnni ko'rsatishdir.

Lekin ko'pchilik elementlar funktsionaldir. Ularga ba'zi manipulyatsiyalarni amalga oshirish mumkin (masalan, tugmaga bosish yoki ro'yxatdan elementni tanlash). Odatda bunday manipulyatsiyalarning oqibatlari bo'ladi — chunki boshqaruv elementlari aynan shu maqsadda, ya'ni dasturning ushbu elementlar bilan amallarga reaksiya berishi uchun qo'shiladi. Shunday dasturni qanday yaratish kerak? Vazifani ikkita tarkibiy qismga, ya'ni ikkita pastki vazifaga ajratish mumkin. Birinchisi — o'zida grafik interfeysni yaratish bilan bog'liq. Ikkinchisi esa dasturning grafik interfeys elementlari bilan amallarga qanday reaksiya berishini belgilashni nazarda tutadi. Har bir pastki vazifani alohida ko'rib chiqamiz.

Grafik interfeys yaratishning tamoyili oddiydir. Har bir boshqaruv elementi obyekt yordamida amalga oshiriladi. Har bir element turi uchun o'z klassi mavjud. Masalan, agar bizga tugma kerak bo'lsa, Button klassining obyektini yaratish kerak. Agar matnni ko'rsatish uchun yorliq kerak bo'lsa, Label klassining obyektini yaratamiz. O'ziga boshqaruv elementlarini qo'shish uchun mo'ljallangan oyna esa Form klassining obyekti sifatida amalga oshiriladi. Mos keladigan obyektlar yaratiladi, ularning xususiyatlari, o'lchamlari va joylashuvi belgilanadi, elementlar konteynerga (masalan, oynaga) qo'shiladi. 8.1-jadvalda System.Windows.Forms nomlar fazosidan grafik boshqaruv elementlarini yaratish uchun ishlatiladigan ba'zi (barcha emas) klasslar keltirilgan.

8.1-jadval. Grafik elementlarni yaratish uchun ba'zi klasslar

Klass        Tavsif
Button       Tugma elementini yaratish uchun klass
CheckBox     Tanlovli element (yoki bosiladigan tugma rejimida ishlaydigan tugma) uchun klass
ComboBox     Tanlov ro'yxati elementini yaratish uchun klass
Form         Forma oynasi obyektini yaratish uchun klass
GroupBox     Peredyuklyuchatellar kabi boshqaruv elementlarini guruhlash uchun foydalaniladigan element uchun klass
Label        Matnli yorliq obyektini yaratish uchun klass (matn saqlaydigan element)
ListBox      Ruxsat berilgan ro'yxat elementini yaratish uchun klass
Panel        Boshqa boshqaruv elementlarini joylashtirish uchun konteyner bo'lgan panel obyektini yaratish uchun klass
RadioButton  Peredyuklyuchatel elementini yaratish uchun klass
TextBox      Qiymatlarni kiritish uchun maydon elementini yaratish uchun klass

Yana bir bor ta'kidlaymizki, haqiqatda klasslar va elementlar (shu jumladan turli menyular ham) ancha ko'proq. Yuqoridagi ro'yxatda faqat eng qiziqarli va yaqin kelajakda ishlatiladiganlari keltirilgan.

Komponentlar uchun obyektlar qanday yaratiladi, ularning xususiyatlari qanday sozlanadi va boshqa qo'shimcha operatsiyalar qanday amalga oshiriladi — buni keyinroq aniq misollar orqali ko'rib chiqamiz. Vaziyatning nozik tomoni shundaki, buning ham yetarli emas. Dasturni foydalanuvchining grafik interfeys elementlari bilan amallariga reaksiya berishga "o'rgatish" kerak. Bunda konsolli dasturlar va grafik interfeysli dasturlarni bajarish usullari orasida prinsipial farq mavjudligini hisobga olish kerak. Agar konsolli dastur o'zi operatsion tizimga murojaat qilsa, grafik interfeysli dastur bajarilganda esa operatsion tizim dasturga xabarlar yuboradi. Buni tushunish qiyin emas. Tasavvur qiling, ikkita tugmasi bor oyna mavjud. Foydalanuvchi ulardan istalganiga bosishi mumkin. Tugmalar bilan foydalanuvchi o'rtasida "vosita" — operatsion tizim mavjud. Tugmaga bosilganda operatsion tizim, obrazli aytganda, dasturga qaysi tugmada mos hodisa sodir bo'lganligini xabar qiladi. Dastur esa ushbu hodisaga reaksiya berishni "bilishi" kerak. Nazariy jihatdan shunday. Amalda esa vaziyat quyidagicha. Har bir boshqaruv elementi bilan ma'lum miqdordagi hodisalar bog'langan. Bu yerda "hodisa" dasturchi ma'nida tushuniladi. Masalan, Button klassi (tugma) obyektlarida Click hodisasi mavjud. Ushbu hodisa tugmaga bosilganda yuzaga keladi. Biz hodisa qayta ishlovchilari ro'yxatiga hodisa sodir bo'lganda chaqiriladigan metodlarga havolalarni qo'shishimiz mumkin. Aynan shu bizga kerak bo'lgan narsadir.

QO'SHIMCHA MA'LUMOT
Button tugma klassida Click hodisasidan tashqari ham ko'plab hodisalar mavjud. Masalan, agar tugma faol bo'lsa (tugmaga fokus berilgan bo'lsa), klaviaturadagi tugma bosilganda KeyDown, chiqarilganda esa KeyUp hodisalari yuzaga keladi. MouseEnter hodisasi sichqoncha kursori tugma sohasiga kirganda, MouseLeave hodisasi esa sichqoncha kursori tugma sohasidan chiqib ketganda yuzaga keladi. Va hokazo. Hodisalarning to'liq ro'yxati juda keng.

Hodisalar EventHandler delegatining namunalari (ekzemplyarlari) tomonidan qayta ishlanadi. Ushbu delegat System nomlar fazosida aniqlangan. Delegat natija qaytarmaydigan va ikkita argumentga ega bo'lgan metodlarga mos keladi. Birinchi argument Object klassining obyekt havolasidir. Ushbu argument orqali hodisa sodir bo'lgan element obyektiga (hodisani yaratgan obyektga) havola uzatiladi. Ikkinchi argument — System nomlar fazosidagi EventArgs klassining obyekt havolasidir. Ushbu argument orqali hodisa haqida ma'lumotlarni o'z ichiga olgan obyektga havola uzatiladi.

Albatta, grafik interfeysli dastur yaratishning boshqa jihatlari ham mavjud. Lekin ular ko'pincha ikkinchi darajali ahamiyatga ega bo'lib, tegishli masalalarni misollar muhokama qilinayotganda ko'rib chiqamiz.

BO'SH OYNA YARATISH
Men mehnatni bo'lishni qo'llab-quvvatlayman, doktor.
(k/f "It yuragi"dan)

Grafik interfeysli dasturlarni yaratish usullari bilan tanishishni juda oddiy dasturdan boshlaymiz. Dastur ishga tushirilganda ekranda bo'sh oyna namoyish etiladi. U sarlavha satridan tashqari hech narsa o'z ichiga olmaydi; sarlavha satrida "Soddalik oynasi" sarlavhasi ko'rsatiladi. Oynaning o'lchamlarini sichqoncha yordamida o'zgartirish mumkin, uni yig'ish (minimallashtirish) va yoyish (maksimallashtirish) mumkin, hamda oynani yopish uchun oynaning o'ng yuqori burchagidagi tizimli belgidagi (krestikli) piktogrammaga bosish kerak.  (App_01)
