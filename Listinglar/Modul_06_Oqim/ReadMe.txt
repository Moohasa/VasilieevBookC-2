Ko'p oqimli dasturlash

Ikki otga bir vaqtda minish — tuya yetmaydi!  
kinofilmdan «Sevgi formulasi»

Endi ko'p oqimli dasturlash kabi quvvatli va samarali mexanizmni muhokama qilish vaqti keldi. Keling, yangi va qiziq narsalarni bilib olaylik. Quyidagi mavzularni ko'rib chiqamiz:

• Ko'p oqimli ilovalarni amalga oshirish tamoyillari;
• Thread klassi bilan tanishuv;
• Bolalar oqimlarini yaratish va ularni boshqarish usullari;
• Asosiy oqim obyektiga kirish;
• Fon oqimlarini yaratish;
• Sinxronlashtirish metodlari bilan tanishuv.

Ushbu mavzolarni muhokama qilish jarayonida ko'p oqimli dasturlashning asosiy tushunchalarini amaliy jihatdan qanday amalga oshirish mumkinligini tushuntiruvchi misollarni ham ko'rib chiqamiz.

Thread klassi va oqimlarni yaratish

Ah, menga qiyin! Yana bir bor ayt, sen shayton emassanmi?  
kinofilmdan «Ivan Vasilyevich kasb almashinadi»

Ko'p oqimli dasturlash bilan bog'liq masalalarni ko'rib chiqishdan oldin, bu nima ekanligini aniq tushunish maqsadga muvofiq. Umuman olganda, oqimlar bir vaqtda bajariladigan dasturning turli qismlari hisoblanadi. Aynan bir nechta kod blokining bir vaqtda bajarilishi ko'p oqimli dasturlashdagi "asosiy nuqta"dir. C# tilida ko'p oqimli dasturlashni amalga oshirish uchun sodda va samarali vositalar mavjud. Shu vositalar bilan tanishishni rejalashtiryapmiz.

Strategik vazifa ikkita kichik vazifaga bo'linadi. Birinchidan, bir vaqtda bajariladigan kod bloklarini belgilash kerak (oqimda bajariladigan kod). Ikkinchidan, ushbu kodlarni maxsus rejimda ishga tushirish kerak (ular bir vaqtda bajarilsin). Oqim rejimida kodni ishga tushirish uchun bizga maxsus obyekt — oqim obyekti kerak bo'ladi. Bunday obyekt Thread klassi asosida yaratiladi.

MA'LUMOT
Thread klassi System.Threading nomlar fazosida aniqlangan.
Thread klassi sealed kalit so'zi bilan belgilangan. Bu klassdan meros olib, yangi klass yaratib bo'lmaydi degan ma'noni anglatadi.

Oqim obyektini yaratish oqim bajarilishini boshlashni anglatmaydi.
Oqimni bajarishni boshlash uchun uning obyektidan Start() metodi chaqirilishi kerak.

MA'LUMOT
Agar allaqachon ishga tushirilgan oqim obyektidan Start() metodi qayta chaqirilsa, ThreadStateException istisnosi yuzaga keladi.

Ya'ni, hamma narsa nisbatan oddiy: Thread klassi obyektini yaratamiz va uning Start() metodini chaqiramiz. Lekin ochiq savol qolmoqda: oqimda bajarilishi kerak bo'lgan dastur kodini oqim obyektiga qanday bog'lash kerak? Bunday "bog'lanish" oqim obyektini yaratish bosqichida amalga oshiriladi. Qanday qilib? Thread klassi asosida oqim obyektini yaratayotganda, konstruktor argumenti sifatida ThreadStart delegati ekzempliari havolasi uzatiladi. Taxmin qilinadi-ki, delegat ekzempliari oqim bajarilayotganda chaqiriladigan metod(lar)ga havola saqlaydi. ThreadStart delegati hech qanday parametr qabul qilmaydigan va natija qaytarmaydigan metodlar uchun mo'ljallangan.

MA'LUMOT
Thread klassi obyektini yaratishda, formal jihatdan konstruktor argumenti ThreadStart tipidagi havola bo'lishi kerak bo'lsada, siz bevosita hech qanday parametr qabul qilmaydigan, natija qaytarmaydigan metod havolasini uzata olasiz. Qanday qilib? Konstruktor uchun ThreadStart tipidagi o'zgaruvchi ajratiladi. Unga metod havolasi beriladi. Natijada, metodga havolasi bo'lgan delegat ekzempliari yaratiladi va uning havolasi konstruktor argumenti uchun ajratilgan o'zgaruvchiga beriladi.

Agar oqimda bir nechta metod (ketma-ket, bir-birining orqasidan) bajarilishini xoxlasangiz, ThreadStart delegati ekzempliarini yaratib, unga mos metodlarga havolalarni kiritishingiz, keyin esa delegat ekzempliari havolasini Thread klassi konstruktoriga argument sifatida uzatishingiz (oqim obyektini yaratish paytida) maqsadga muvofiq bo'ladi.(Listing_01_OqimDemo)



Oqimlarni qo'llash

Shaharda kim nima sotib olsin? Bir tonnagacha bo'lgan buyurtmalarni qabul qilaman.  
kinofilmdan «Qizlar»

Keyinroq dasturda oqimlarni yaratishning turli usullarini ko'rib chiqamiz. Yana bir dastur esa, dasturda bir nechta bolalar oqimlari yaratiladigan, bunda oqimlarning dastur kodlari noo'zgarmas (nostatik) metodlar asosida amalga oshiriladigan yondashuvni tushuntiradi.(Listing_02_oqimlarFoydalanish)


Fondagi oqimlar
Avval aytganimizdek, agar asosiy oqim ishini tugatgan bo'lsa, uning yordamchi oqimlari avtomatik ravishda tugatilmaydi. Bunday yordamchi oqimlar odatiy oqimlar (yoki "asosiy oqim tugaganda ham davom etadigan oqimlar") deyiladi.

Biroq, fon oqimlari deb nomlanuvchi boshqa turdagi oqimlar ham mavjud. Ularning asosiy xususiyati shundaki, asosiy oqim tugaganda fon oqimlari ham avtomatik ravishda tugatiladi.

Har bir oqim obyektining IsBackground degan xususiyati mavjud. Bu xususiyat true yoki false qiymatini qabul qiladi:

- Agar oqim obyektining IsBackground xususiyati true bo'lsa, unda bu oqim fon oqimi hisoblanadi.
- Agar IsBackground xususiyati false bo'lsa, unda bu oqim odatiy oqim (yoki "mustahkam oqim") hisoblanadi.

Odatiy holda, yangi yaratilgan oqimlar uchun IsBackground qiymati false bo'ladi. Shu sababli ham biz hozirgacha yaratgan barcha oqimlar — odatiy oqimlardir.

Agar siz fon oqimi yaratmoqchi bo'lsangiz, unda oqim obyektining IsBackground xususiyatiga true qiymatini berishingiz kerak.(Listing_05_FonOqimlari)


Oqimlar bilan ishlash

"Xudoyim, qanday rol! Bravo, bravo! 
sizni grimda tanimayapman! Siz kimsiz?" —
"Ivan Vasilyevich kasbini o'zgartiradi" kinofilmdan.

Oqimlar bilan turli amallarni bajarish uchun xususiyatlar hamda metodlar mavjud. Masalan, Thread klassida statik xususiyat — CurrentThread mavjud. Ushbu xususiyatning qiymati — unga murojaat qilingan oqim obyektiga havola bo'ladi.

{Eslatma
Avval asosiy oqim bilan ishlagandik, lekin asosiy oqim obyektidan avval hech qachon foydalanmagan edik. Shunday bo'lsada, u mavjud va unga kirish mumkin. Buning uchun asosiy oqimda Thread klassining CurrentThread xususiyatidan foydalanishingiz kerak.

Har bir oqim obyektining Name degan xususiyati bor — bu oqim nomini belgilaydi. Oqimning Priority xususiyati esa uning ustuvorligini (prioritetini) belgilaydi. Priority xususiyati quyidagi qiymatlarni qabul qilishi mumkin: Highest (eng yuqori), AboveNormal (normaldan yuqori), Normal (odatiy, standart qiymat), BelowNormal (normaldan past), Lowest (eng past) — bular ThreadPriority nomli enum (sanaladigan) turiga tegishli.

{Eslatma
Oqimning ustuvorligi uning tizim resurslariga kirish tezligiga ta'sir qiladi, ayniqsa bir nechta oqim bir xil resurs uchun kurashayotganda. Odatda, aniq qiymat emas, balki qaysi oqimning ustuvorligi boshqasidan yuqoriroq ekanligi hal etuvchi omil hisoblanadi.

Abort() metodi yordamida oqimni tugatish mumkin — ushbu metod qaysi oqim obyektida chaqirilsa, shu oqim to'xtatiladi. (Listing_06_OqimAmallar)



Oqimlarni sinxronlashtirish

"Dam olish daqiqasi ham yo'q. Shunday dam olish kunida ham hamma bir vaqtda qaytib kelolmaydi."
— "Kelajak mehmori" kinofilmdan

Odatda turli oqimlar umumiy resurslardan foydalanadi. Avvalgi misolda ikkita oqim bir xil statik maydonga bir vaqtda kirishga harakat qildi.

Bunday holatlarda qanday muammolar yuzaga kelishi mumkinligini tushunish uchun dasturlash bilan bevosita aloqasi bo'lmagan misolni ko'rib chiqaylik.

Faraz qilaylik, bank hisobi mavjud bo'lib, unda 1000 pul birligi mablag' saqlanmoqda. Bu hisobga bir nechta odamlar kirish huquqiga ega — ular mablag'ni yechib olishi yoki hisobni to'ldirishi mumkin.

Aniqlik uchun quyidagi vaziyatni tasavvur qilaylik:
• Birinchi mijoz hisobga 100 pul birligi qo'shishni xohlaydi;
• Ikkinchi mijoz esa hisobdan 100 pul birligini yechib olishni xoxlaydi.

Natijada operatsiya nolga teng bo'lishi kerak: necha pul yechilgan bo'lsa, shuncha pul qo'shiladi. Lekin endi jarayonning texnologiyasini ko'rib chiqaylik.

Pul yechish ham, to'ldirish ham masofadagi terminal orqali amalga oshiriladi. Operatsiya naqd pulni berish yoki qabul qilish hamda hisob holati bo'yicha yozuvni yangilashdan iborat.

Hisobni to'ldirishda quyidagi amallar ketma-ket bajariladi:
1. Hisobdagi joriy summa o'qiladi
2. Summaga 100 qo'shiladi
3. Yangi qiymat hisob holati sifatida saqlanadi

Pul yechishda ham xuddi shunday:
1. Joriy summa o'qiladi
2. Summadan 100 ayiriladi
3. Yangi qiymat saqlanadi

Masalan, avval to'ldirish amali bajarilsa:
- 1000 (boshlang'ich) o'qiladi
- 1000 + 100 = 1100 hisoblanadi
- 1100 saqlanadi

Keyin pul yechilsa:
- 1100 o'qiladi
- 1100 - 100 = 1000 hisoblanadi
- 1000 saqlanadi

Agar tartib aylantirilsa (avval yechish, keyin to'ldirish), natija baribir 1000 bo'ladi.

Lekin endi ikkala jarayon — pul yechish va to'ldirish — deyarli bir vaqtda bajarilsa nima bo'ladi?

Faraz qilaylik, pul to'ldirish jarayonida:
- 1000 qiymati o'qiladi
- Lekin yangi qiymat (1100) saqlanishidan oldin, pul yechish jarayoni boshlanadi
- U ham joriy summani o'qiydi — 1000
- To'ldiruvchi jarayon 1100 ni hisoblaydi
- Yechuvchi jarayon 900 ni hisoblaydi

Endi barcha narsa shunday qachon saqlanishiga bog'liqki, qaysi jarayon tezroq bo'ladi.

Agar to'ldiruvchi jarayon tezroq bo'lsa:
- Avval 1100 saqlanadi
- Keyin yechuvchi jarayon 900 ni yozadi → yakuniy natija: 900

Agar yechuvchi jarayon tezroq bo'lsa:
- Avval 900 saqlanadi
- Keyin to'ldiruvchi jarayon 1100 ni yozadi → yakuniy natija: 1100

Natijada:
- Mablag' 100 ta ortib ketadi yoki 100 ta kamayib ketadi
- Bunda hech qanday pul o'tkazilmaganga qaramay!

Muammo nimada?  
Bir jarayon boshqa jarayon ishlashi jarayonida aralashib kirdi.

Yechim qanday?  
Resursni (bu holda hisob) **bloklash** kerak: bitta jarayon resurs bilan ishlamoqda bo'lsa, boshqalarga kirish taqiqlanadi. Birinchi jarayon ishini tugatgandan keyingina boshqa jarayonlar ishlatishi mumkin bo'ladi (lekin asosiysi: faqat bittasi ishlashi kerak).

Dasturlashda ham xuddi shunday muammo sodir bo'lishi mumkin — bir nechta oqim bir xil umumiy resursga (masalan, obyektga) bir vaqtda kirishga harakat qilganda.

Agar bir nechta oqimning bir vaqtda umumiy obyektga kirishidan kelib chiqadigan muammolardan qochmoqchi bo'lsangiz, bu obyektni oqim ishlashi davomida bloklashingiz kerak.

Buning uchun `lock` operatori ishlatiladi.

`lock` dan keyin qavs ichida qaysi obyekt bloklanganligi ko'rsatiladi, jumlalar bloki esa figurali qavslar ichida yoziladi.

Umumiy `lock` operatori strukturasi quyidagicha:

lock(ob'ekt){
    // Buyruqlar
}
(Listing_07_SinxronOqim)




Xulosa

"Dustlar! Parvarishlilar! Mana sizning paypoqingiz, rahmat."
— "Kin-dza-dza" kinofilmdan

• Ko'p oqimli dasturlash — bu dasturning ba'zi qismlari yoki kod bloklari bir vaqtda bajarilishini nazarda tutadi. Oqim yaratish (yoki oqimni ishga tushirish) uchun avvalo oqimda bajariladigan kodni aniqlash kerak, so'ngra ushbu kodni yordamchi oqim sifatida ishga tushirish kerak.

• Oqim yaratish uchun System.Threading nomlar fazosidagi Thread klassi asosida oqim obyekti yaratiladi. Thread klassi konstruktoriga TreadStart delegatining namunasiga havola uzatiladi. Bu delegat hech qanday parametr qabul qilmaydigan va natija qaytarmaydigan metodlar bilan ishlaydi. Oqimni ishga tushirish uchun uning obyektidan Start() metodi chaqiriladi.

• Oqimlar bilan ishlashda foydali bo'lgan xususiyatlar hamda metodlar mavjud. Thread klassining statik Sleep() metodi oqim bajarilayotgan paytda vaqtincha to'xtashni amalga oshirish imkonini beradi. Uzatilgan vaqt millisoniyalarda ko'rsatiladi. Join() metodi oqim tugaguncha kutish zarurati bo'lganda ishlatiladi — ya'ni ushbu metod qaysi oqim obyektida chaqirilsa, asosiy oqim shu oqim tugaguncha keyingi qatorga o'tmaydi. Abort() metodi orqali oqimni majburan tugatish mumkin. IsAlive xususiyati oqim hali ishlayotganligini aniqlash uchun ishlatiladi. Name xususiyati oqim nomini, Priority xususiyati esa oqim ustuvorligini belgilaydi. CurrentThread statik xususiyati joriy oqim obyektiga havolani qaytaradi.

• Standart holatda yordamchi oqimlar "odatiy oqimlar" hisoblanadi, shu sababli asosiy oqim tugaganda ularning ishi davom etaveradi. Siz fon oqimi yaratishingiz mumkin — u asosiy oqim tugaganda avtomatik ravishda tugaydi. Buning uchun oqim obyektining IsBackground xususiyatiga true qiymatini berishingiz kerak (standart qiymat false).

• Agar oqimlar bir xil umumiy resursga murojaat qilsa, ularni sinxronlashtirish kerak bo'ladi. Buni hal etishning bir usuli — oqimlar murojaat qilayotgan obyektni bloklash. Agar lock operatoridan foydalansangiz va uning qavs ichida obyekt ko'rsatilsa, shu obyekt faqatgina joriy oqim tomonidan ishlatilishi mumkin bo'ladi. Boshqa oqimlar shu kod bloki bajarilayotguncha kutadi.