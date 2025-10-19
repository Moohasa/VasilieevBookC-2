📌 MAVZU: ISTISNOLAR BILAN ISHLASH

— o'rtoq étsilopp! Ular bizning narsalarimizni o‘g‘irlashdi!  
— Ularni tuting!  
(k/f «Kin-dza-dza» dan)

Ushbu bob istisno holatlarni qayta ishlashga bag‘ishlanadi. Biz dasturiy kodni kutilmagan vaziyatlarga chidamli qilishni o‘rganamiz. Bizning asosiy vazifalarimiz quyidagilar:
• istisnolarni qayta ishlashning asosiy tamoyillari bilan tanishish;  
• try-catch konstruktsiyasidan foydalanib istisnolarni ushlash;  
• asosiy istisno sinflari bilan tanishish;  
• turli turdagi istisnolarni ushlash uchun bir nechta catch bloklaridan foydalanish;  
• ichma-ich try bloklari va finally blokidan foydalanish;  
• istisnolarni sun’iy ravishda generatsiya qilish;  
• foydalanuvchi istisno sinflarini yaratish;  
• checked va unchecked operatorlaridan foydalanish.  

Odatdagidek, barcha mavzular maxsus tanlangan misollar orqali yoritiladi.  

---

### ISTISNOLAR TAMOYILLARI

— Salom! Biz sayyohlarmiz, guruhdan qolib ketdik.  
Shahargacha olib boring, keyin o‘zimiz yo‘lni topamiz! Tarjima qiling.  
(k/f «Kin-dza-dza» dan)

Dasturlar samarali, tez va ishonchli ishlashi uchun yoziladi. Afsuski, kodni barcha xatolardan himoyalash juda qiyin. Bu yerda gap sintaksis xatolari yoki noto‘g‘ri algoritmlar haqida emas. Gap dastur bajarilish jarayonida yuzaga keladigan, oldindan ko‘ra bilish qiyin bo‘lgan xatolar haqida bormoqda.  

Misol: dastur foydalanuvchidan butun son kiritishni kutadi. Foydalanuvchi esa matn yoki boshqa noto‘g‘ri qiymat kiritsa, xatolik yuz beradi. Bu koddagi xato emas, foydalanuvchi xatti-harakati sabab bo‘lgan vaziyat. Har safar dastur ishga tushganda bunday holat yuz berishi mumkin.  

Muammo shundaki, xato yuz bersa, dastur bajarilishini to‘xtatadi va xatolik xabari chiqadi. Bu noqulay. Shunday vaziyatlardan qochishga imkoniyat mavjud.  

📌 Eslatma: biz 1-qism, 3-bobda istisnolar bilan juda qisqa tanishgan edik.  

Agar xato yuz bersa, quyidagilar sodir bo‘ladi:  
- Xato bo‘lgan buyruq bajarilishi to‘xtaydi.  
- Avtomatik tarzda xato haqida ma’lumot saqlovchi obyekt yaratiladi.  
- Bunday xatoga **istisno** yoki **istisno holati** deyiladi.  
- Yaratilgan obyekt esa **istisno obyekti** deb ataladi.  

Bu obyekt dasturga yuboriladi. Ba’zan uni “programmaga tashlanadi” (throw) ham deyiladi.  

Keyingi ikki holat mumkin:  
1. Agar dasturda istisnoni qayta ishlash yozilgan bo‘lsa → dastur ishlashda davom etadi.  
2. Agar yozilmagan bo‘lsa → standart mexanizm ishlaydi: dastur to‘xtaydi va xato xabari chiqadi.  

📌 Eslatma: har bir xato obyekt sifatida yaratiladi. Har bir obyekt esa klass asosida yaratiladi. C# tilida istisnolar uchun maxsus klasslar iyerarxiyasi mavjud.  

Shunday qilib, biz dasturimizni xatolarga mos ravishda reaksiyaga keltira olamiz. Asosiy afzallik shundaki, dastur avariya holatida to‘xtab qolmaydi. Ba’zan esa hatto foyda uchun istisnoni o‘zimiz sun’iy tarzda chaqirishga to‘g‘ri keladi.  

---

### TRY-CATCH KONSTRUKTSIYASI

— Ular emaklab yuradi, biz esa ularga tupuramiz!  
— Nega?  
— Qanday nega? Ma’za olish uchun!  
(k/f «Kin-dza-dza» dan)

Biz try-catch bilan ilgari ham tanishganmiz. Uning eng oddiy ko‘rinishi quyidagicha ishlatiladi:  

```csharp
try
{
    // Xatolik yuz berishi mumkin bo‘lgan kod
}
catch
{
    // Istisno qayta ishlash
}

ASOSIY ISTISNO KLASSLARI

— Nima, nimadir noto‘g‘rimi?
— Hammasi to‘g‘ri. Faqat Yer uzoqda.
(k/f «Kin-dza-dza» dan)

Yuqorida aytilganidek, istisnolar uchun butun iyerarxiya mavjud. Ularning aksariyati System namespace ichida joylashgan.

Iyerarxiya cho‘qqisida Exception klassi turadi. Undan ikkita muhim sinf meros oladi:

SystemException → tizim xatolari uchun

ApplicationException → odatda foydalanuvchi yaratadigan xatoliklar uchun

Quyidagi ba’zi muhim istisno sinflarini ko‘rib chiqamiz:

Klass	Tavsif
ArgumentException	Noto‘g‘ri argument berilganda
ArithmeticException	Arifmetik amallar bilan bog‘liq xatolik
└ DivideByZeroException	Nolga bo‘lish xatosi
└ NotFiniteNumberException	Cheksiz qiymat hosil bo‘lganda
└ OverflowException	Arifmetik toshib ketish (overflow)
ArrayTypeMismatchException	Massivga noto‘g‘ri turdagi qiymat yozilsa
FormatException	Ma’lumot formati noto‘g‘ri bo‘lganda
IndexOutOfRangeException	Massiv chegarasidan chiqib ketganda
InvalidCastException	Noto‘g‘ri turga o‘tkazishda
InvalidProgramException	Noto‘g‘ri kompilyatsiya xatoligi
MemberAccessException	Klass a’zosiga noto‘g‘ri murojaat
└ FieldAccessException	Maydonga kirish xatosi
└ MethodAccessException	Metodga kirish xatosi
└ MissingMemberException	Klass a’zosi topilmaganda
NotImplementedException	Hali yozilmagan metod chaqirilganda
NotSupportedException	Qo‘llab-quvvatlanmaydigan amal bajarilganda
NullReferenceException	Null obyektga murojaat qilinganda
OutOfMemoryException	Xotira tugaganda
RankException	Massiv o‘lchami noto‘g‘ri bo‘lganda
StackOverflowException	Stack to‘lib ketganda (masalan, cheksiz rekursiya)
TimeoutException	Amal bajarilishi uchun vaqt tugaganda

Bu faqat kichik qismi, aslida iyerarxiya juda keng. Kerak bo‘lganda turli klasslardan foydalanamiz.


Bir nechta catch-bloklardan foydalanish

— Bizni ular biz gastrollarda bo‘lganimizda “plukanetranklyurovali” qildilar.
— Nima uchun?
— Chunki biz ularga yetib bormadik.
— Siz ularga nima uchun?
— Shuncha qilmasliklari uchun, boshimiz ustida paydo bo‘lmasinlar!
“Kin-dza-dza” filmidan


Oldingi misolda, dastur bajarilishi jarayonida turli klassdagi istisnolar yaratilgan, lekin ularni bitta blokda ushladik va qayta ishladik. Boshqacha aytganda, turli turdagi xatolarni ishlash uchun biz bir xil kod blokidan foydalandik.  

Ha, biz istisno obyektidan foydalandik, bu esa yaratilgan istisno klassini aniqlash imkonini berdi, lekin prinsipal jihatdan bu ko‘p narsani o‘zgartirmaydi: qaysi xato yuzaga kelmasin, ishlash uchun bir xil kod bajariladi.  

Ammo istisnolarni ushlash va qayta ishlash jarayonini **moslashuvchanroq qilish** mumkin. Biz har bir xato turi uchun shaxsiy ishlash blokini belgilashimiz mumkin. Bu juda oddiy.  

- Try-blokdan keyin **bitta emas, bir nechta catch-bloklar** ko‘rsatiladi.  
- Har bir catch-blokda (dumaloq qavs ichida) ushbu blok tomonidan ishlanadigan xato turi ko‘rsatiladi.  

Agar try-blokda xato yuzaga kelsa, kontrolli kodning bajarilishi to‘xtaydi va catch-bloklar ketma-ketligi tekshiriladi: yaratilgan istisno klassi catch-blokda ko‘rsatilgan klass bilan mos keladimi.  

- Agar mos keladigan catch-blok topilsa, shuni ishlatib, istisno qayta ishlanadi.  
- Agar barcha catch-bloklar tekshirilsa va mos keladigan topilmasa, xato **qayta ishlanmagan** holatda qoladi.  

📌 Eslatma:  

Yaratilgan istisno klassining catch-blokdagi klass bilan mos kelishi shuni anglatadiki, klasslar **to‘liq mos kelishi yoki yaratilgan istisno klassi catch-blokda ko‘rsatilgan klassdan meros olgan bo‘lishi** kerak.  

Boshqacha aytganda, catch-blokda ko‘rsatilgan klass va uning barcha merosxo‘rlari istisnolarini ishlash mumkin. Shu sababli, masalan, xato tipi Exception klassi sifatida ko‘rsatilgan blok **oxirida** joylashtiriladi, chunki bu blok **barcha xatolarni** ushlaydi.


Ichma-ich try-catch konstruktsiyalari va finally bloki
— Shu sababli siz aytasiz, lekin o‘ylamaysiz, va o‘ylaysiz, lekin o‘ylamaysiz, shuning uchun qafaslarda o‘tiribsiz.
“Kin-dza-dza”

Bir try-blok (tashqi) ichida boshqa try-catch konstruktsiyalari (ichki) bo‘lishi mumkin. Qiziq jihat – ichki try-blokda xato yuzaga kelganda. Ichki try-blokning o‘z catch-bloklari bor, ular istisnolarni ishlash uchun mo‘ljallangan.  

Ikkita vaziyat bo‘lishi mumkin:  
1. Ichki try-blokdagi xato o‘z catch-blokida ushlanadi va qayta ishlanadi.  
2. Ichki try-blokdagi xato o‘z catch-blokida ushlanmaydi.  

- Birinchi holatda hammasi odatdagi tartibda: xato ishlanadi va ichki try-catch blokidan keyingi komandalar bajariladi.  
- Ikkinchi holatda, agar xato ichki try-catch blokida ishlanmasa, tashqi try-catch bloklari ishga tushadi.  

Ya’ni, ichki try-blokdagi istisno tashqi try-catch blokiga uzatiladi. Agar tashqi catch-bloklarda ishlansa, tashqi try-catch blokidan keyingi komandalar bajariladi.  
Agar tashqi try-blokda ham ishlanmasa, istisno keyingi tashqi try-catch blokiga uzatiladi, agar mavjud bo‘lsa. Oxir-oqibat, xato yoki ishlanadi, yoki barcha tashqi try-catch bloklari tugaydi. So‘nggi holatda, dastur bajarilishi to‘xtaydi va xato xabari chiqadi.
Try-catch-finally konstruktsiyasi

Try va catch-bloklardan tashkil topgan konstruktsiyani finally-blok bilan to‘ldirish mumkin. Bu blok catch-bloklardan keyin yoziladi. Shunday qilib, try-catch-finally shaklida konstruktsiya quyidagicha bo‘ladi (kalit so‘zlar ajratilgan):

try {
   // Nazorat qilinadigan kod
}
catch(XatoTuri e) {
   // Xatoni qayta ishlash
}
finally {
   // Har holda bajariladigan kod
}

Bu konstruktsiyada bir nechta catch-bloklar bo‘lishi mumkin.  
Finally-blokdagi buyruqlar har qanday holatda bajariladi — try-blokda xato yuz bersa ham, yuz bermasa ham.  

Uchta asosiy vaziyat bo‘lishi mumkin:  
1. Try-blokda xato yuz bermadi. Catch-bloklar bajarilmaydi, faqat finally-blok bajariladi va undan keyin konstruktsiyadan keyingi kod bajariladi.
2. Try-blokda nazorat qilinadigan kod bajarilayotganda xato yuz berdi va u xato catch-bloklardan birida ushlanib qayta ishlanadi.  
   Bu holda xato qayta ishlangach, finally-blokdagi kod bajariladi, undan keyin konstruktsiyadan keyingi kod bajariladi.  

3. Try-blok bajarilayotganda xato yuz berdi, ammo catch-bloklarda bu turdagi xato uchun mos qayta ishlovchi yo‘q.  
   Bunday vaziyatda xato tashqaridagi try-catch konstruktsiyasiga uzatiladi.  
   Lekin uzatishdan oldin finally-blokdagi kod baribir bajariladi. 

Istisnolarni generatsiya qilish
— Tormoz beeer!  
— Qanday tormoz beraman, sen butun tormoz suyuqligini ichib qo‘ygan bo‘lsang?  
(“Kin-dza-dza” filmidan)

Ba’zan istisnolarni ataylab generatsiya qilish kerak bo‘ladi. Gap xato chiqaradigan noto‘g‘ri buyruq yozishda emas, balki maxsus `throw` operatoridan foydalanishda. Uning bajarilishi haqiqiy xato chiqqandagi kabi oqibatlarga olib keladi.

**Qanday ishlaydi:**  
- Istisno generatsiya qilish uchun `throw` kalit so‘zi yoziladi va undan keyin istisno obyekti ko‘rsatiladi.  
- Istisno obyekti xuddi oddiy klass obyekti kabi `new` operatori bilan yaratiladi.  
- Catch-blok ichida ham istisno qayta generatsiya qilinishi mumkin. Bunda ikkita usul bor:
  1. Avtomatik yaratilgan istisno obyektini qayta `throw ex;` bilan tashlash.
  2. Yoki shunchaki `throw;` yozish kifoya — bunda obyektni qayta ko‘rsatish shart emas.  

**Eslatma:**  
Faqatgina istisno klassi asosida obyekt yaratishning o‘zi yetarli emas. Uni haqiqatan ham istisno sifatida “otish” uchun `throw` ishlatilishi kerak.  

Foydalanuvchi istisno klasslari
— Ratsiyamiz yo‘q, uni tashlab yubordik.  
(“Kin-dza-dza” filmidan)

Biz o‘zimizning istisno klasslarimizni yaratishimiz mumkin. Buning sxemasi juda oddiy va klasslarni meros olish mexanizmiga asoslanadi.  

Odatda foydalanuvchi istisno klassi `ApplicationException` yoki bevosita `Exception` klassidan meros qilib olinadi.  
Bunday klass obyektlari qo‘shimcha xususiyatlar va metodlarga ega bo‘lishi mumkin, ular muayyan amaliy vazifalarni yechishga mo‘ljallanadi.  

Foydalanuvchi istisno klasslari ham odatdagidek **sun’iy ravishda generatsiya qilinadi** (`throw` yordamida), va ular ham xuddi boshqa istisnolar kabi **catch-bloklarda ushlanib va qayta ishlanadi**.  


Instruksiyalar checked va unchecked
— Yigitlar! Gugurt bilan hazillashgandik. Sizlarga quvonch ulashmoqchi edik!  
(“Kin-dza-dza” filmidan)

Ba’zi hollarda `checked` va `unchecked` operatorlaridan foydalanish qulay bo‘ladi.  

- **checked** → ifoda yoki kod blokini nazorat qilish uchun ishlatiladi.  
  Agar qiymat ruxsat etilgan chegaradan chiqib ketsa (overflow), `OverflowException` istisnosi generatsiya qilinadi.  

Shablon (blok uchun):  
checked {  
   // nazorat qilinadigan kod  
}  

Shablon (ifoda uchun):  
checked(ifoda)  

- **unchecked** → aksincha, qiymat to‘lishida ham istisno chiqarilishini xohlamasak ishlatiladi.  
  Bu holda xato yuz bersa ham `OverflowException` tashlanmaydi.  

Shablon (blok uchun):  
unchecked {  
   // nazorat qilinadigan kod  
}  

Shablon (ifoda uchun):  
unchecked(ifoda)  

**Eslatma:**  
Odatiy rejimda C# da overflow yuz bersa istisno chiqarilmaydi.  
Shu sababli `checked` va `unchecked` ishlatish foydali, chunki:  
- Turli global sozlamalarda xatolarga qanday munosabat bo‘lishi aniq belgilanadi.  
- Dasturchi qiymatlar chegaradan chiqqanda dasturning o‘zini qanday tutishini boshqaradi.  


Istisnolarni qo‘llash  
— Bizning uezdda bir kotib bor edi. Pasportda tug‘ilgan yilni bitta raqam bilan yozardi — siyohni tejardi-da, qursog‘i!  
(“Formulа lyubvi” filmidan)

Bu bo‘limda istisnolarni qayta ishlatish bo‘yicha bir nechta misollarni ko‘rib chiqamiz.  

Avvalo, quyidagi ko‘rinishdagi chiziqli tenglamani yechish dasturini olaylik:  
**A·x = B**

Umumiy holda uning yechimi:  
**x = B / A**

Lekin bu formula faqat **A ≠ 0** bo‘lganda to‘g‘ri.  
Agar **A = 0** bo‘lsa, ikki holat mavjud:  
- Agar **B ≠ 0** bo‘lsa → tenglama **yechimga ega emas**.  
- Agar **B = 0** bo‘lsa → yechim sifatida **istalgan son** qabul qilinadi.  



________________________________________________________

REZYUME
— Bu sendagi oxirgi so'zmi?
— Oxirgi so'z bo'lmaydi!
kinofilmdan «Kin-dza-dza»

• Dastur bajarilayotganda xatolik yuzaga kelsa, dastur ishini tugatadi. Bunday holatlarni boshqarish imkoni mavjud. Buning uchun try-catch konstruktsiyasidan foydalaniladi.

• Agar try blokida kod bajarilayotganda xato sodir bo'lmasa, catch bloki e'tiborga olinmaydi. Agar try blokida xato yuzaga kelsa, ushbu try bilan bog'langan barcha catch bloklari tekshiriladi. Har bir catch bloki ma'lum turdagi xatolarni qayta ishlash uchun mo'ljallangan. Mos keladigan catch bloki topilsa, uning ichidagi kod bajariladi. Agar mos catch bloki topilmasa, xato tashqi try-catch konstruktsiyasiga uzatiladi (agar mavjud bo'lsa). Agar xato ushlanmagan bo'lsa, dastur ishini tugatadi.

• Catch blokida qayta ishlanadigan xatoning klassi ko'rsatiladi. Blok shu klassga tegishli hamda uning barcha voris klasslariga tegishli xatolarni qayta ishlaydi. Kerak bo'lganda, catch blokida xato obyekti e'lon qilinishi va ishlatilishi mumkin. Xato obyekti xatolik sodir bo'lganda avtomatik ravishda yaratiladi.

• Xatolar (istisnolar) klasslari meros qoldirish ierarxiyasini tashkil qiladi. Ushbu ierarxiyaning tepasida Exception klassi turadi. Uni SystemException va ApplicationException kabi voris klasslari voris oladi (oxirgisi odatda dasturchi tomonidan yaratiladigan istisno klasslari uchun ishlatiladi).

• Try-catch konstruktsiyalari ichma-ich joylashtirilishi mumkin. Bunday holda, agar istisno ichki konstruktsiyada qayta ishlanmasa, u tashqi try-catch konstruktsiyasiga uzatiladi. Shuningdek, finally blokidan foydalanish ham mumkin. Finally bloki xatolik yuzaga kelsa ham, kelmagan bo'lsa ham albatta bajariladi.

• Istisnolar qo'lda ham yaratilishi mumkin. Buning uchun throw kalit so'zidan foydalaniladi, undan keyin istisno obyektining nomi ko'rsatiladi. Istisno obyektini o'zingiz yaratishingiz yoki xatolik sodir bo'lganda avtomatik yaratilgan obyektdan foydalanishingiz mumkin. Catch blokida istisnoni qayta tashlash uchun throw kalit so'zi ishlatiladi, bunda istisno obyekti ko'rsatilmaydi.

• O'zingizning istisno klasslaringizni yaratish ham mumkin. Bunday klasslarni Exception yoki ApplicationException klasslaridan meros olib yaratish orqali hosil qilinadi.

• checked va unchecked kalit so'zlari arifmetik amallar bajarilayotganda qiymatning chegarasidan chiqishini nazorat qilish rejimiga o'tish yoki undan chiqish imkonini beradi.
 


