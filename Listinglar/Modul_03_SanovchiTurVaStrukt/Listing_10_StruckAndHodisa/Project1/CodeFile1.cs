// Kerakli nom fazoni ulash: Console, delegate, string kabi asosiy turlar uchun
using System;

// MyDelegate nomli delegat e'lon qilinmoqda
// Bu delegat bitta matn qabul qiladi, hech narsa qaytarmaydi (void)
// Bu voqea (event) orqali xabar uzatish uchun ishlatiladi
delegate void MyDelegate(string t);// Alpha nomli struktura e'lon qilinmoqda
// Bu struktura o'z ichida voqea (event) boshqarish mexanizmini o'z qo'lida saqlaydi
struct Alpha
{
    // Ommaviy maydon — ob'ekt nomi
    public string name;

    // Maxfiy maydon — voqea uchun delegat (event handlerlar ro'yxati)
    private MyDelegate myevent;

    // Ommaviy voqea — tashqaridan obuna qilish mumkin
    // Lekin qo'shish (+) va o'chirish (-) boshqariladi
    public event MyDelegate MeEvent
    {
        // add — obuna bo'lganda chaqiriladi
        add
        {
            myevent += value; // yangi handler qo'shiladi
        }
        // remove — obunani bekor qilganda chaqiriladi
        remove
        {
            myevent -= value; // handler o'chiriladi
        }
    }

    // Konstruktor — yangi Alpha yaratish uchun
    public Alpha(string t)
    {
        name = t;           // kiruvchi matn name maydoniga beriladi
        myevent = null;     // voqea uchun delegat boshlang'ich qiymatga ega
    }

    // Metod — voqea yuzaga keltirish (raise event)
    public void RaiseMyEvent()
    {
        // Agar birorta ham obuna bo'lmagan bo'lsa, myevent == null
        if (myevent != null)
            myevent("Alpha:  " + name); // barcha ulangan handlerlarga xabar yuboriladi
    }
}// Bravo nomli struktura e'lon qilinmoqda
// Bu struktura standart voqea mexanizmidan foydalanadi
struct Bravo
{
    // Ommaviy maydon — ob'ekt nomi
    public string name;

    // Ommaviy voqea — C# avtomatik ravishda boshqaradi
    // myevent kabi maxfiy maydon avtomatik yaratiladi
    public event MyDelegate MyEvent;

    // Metod — voqea yuzaga keltirish
    public void RaiseMyEvent()
    {
        // Agar birorta ham handler ulanmagan bo'lsa, MyEvent == null
        if (MyEvent != null)
            MyEvent("Bravo: " + name); // barcha ulangan handlerlarga xabar yuboriladi
    }
}
// Asosiy klass — dastur shu klass ichida boshlanadi
class StructAndEventDemo
{
    // Voqea yuzaga keldi paytida chaqiriladigan metod
    // MyDelegate bilan mos keladi
    static void show(string t)
    {
        Console.WriteLine("Hodisa sodir bo'ldi!");
        Console.WriteLine(t); // xabarni ekranga chiqarish
        Console.WriteLine("_____________________");
    }

    // Dasturning kirish nuqtasi
    static void Main()
    {
        // 'A' nomli Alpha struktura yaratilmoqda
        // name = "Egzemolyer A"
        Alpha A = new Alpha("Egzemolyer A");

        // A.MeEvent ga show metodi ulanmoqda
        // Voqea yuzaga kelsa, show chaqiriladi
        A.MeEvent += show;

        // Voqea yuzaga keltirilmoqda
        // Barcha ulangan handlerlar (show) ishlaydi
        A.RaiseMyEvent();

        // 'B' nomli Bravo struktura yaratilmoqda
        Bravo B = new Bravo();

        // B ning nomi berilmoqda
        B.name = "Ekzemplar B";

        // B.MyEvent ga show metodi ulanmoqda
        B.MyEvent += show;

        // Voqea yuzaga keltirilmoqda
        B.RaiseMyEvent();
    }
}