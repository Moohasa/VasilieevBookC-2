// Kerakli nomlar fazolarini ulash

using System;                   // object, string, int kabi asosiy turlar uchun
using System.Drawing;           // Color, Point, Size, Font, Icon — grafik tuzilmalar uchun
using System.Windows.Forms;     // Form, Label, Button, Application — GUI elementlari uchun
// O'Z KLASINGIZ: MyForm → Form dan meros oladi
class MyForm : Form
{
    // Konstruktor: foydalanuvchi tomonidan xabar (msg) va sarlavha (title) beriladi
    public MyForm(string msg, string title) : base()
    {
        // === FORMA SOZLAMALARI ===

        // Oynaning sarlavhasi (tepasidagi matn)
        this.Text = title;

        // Oynaning o'lchami: 300x140 piksel
        this.Size = new Size(300, 140);

        // Oyna ramkasi turini belgilash: o'zgarmas, oddiy chetka
        this.FormBorderStyle = FormBorderStyle.FixedSingle;

        // "Kengaytirish" (Maximize) tugmasini o'chirish
        this.MaximizeBox = false;
        // Foydalanuvchi oynani kattalashtira olmaydi

        // Oynaning ikonkasini o'rnatish
        string file = "D:/Books/pictures/csharp/penguin.ico";
        // .ico formatidagi rasm faylining to'liq yo'lini ko'rsatadi
        this.Icon = new Icon(file);
        // Eslatma: Fayl mavjudligiga ishonch hosil qiling!

        // === LABEL (MATN MAYDONI) ===

        // Yangi matn maydoni yaratish
        Label lbl = new Label();

        // Labelga matn berish
        lbl.Text = msg; // Masalan: "Hammaga Salom!!"

        // Labelning ekrandagi joylashuvi (X=10, Y=10)
        lbl.Location = new Point(10, 10);

        // Labelning kengligi
        lbl.Width = 265;

        // Labelning balandligi
        lbl.Height = 50;

        // Matnni markazlashtirish
        lbl.TextAlign = ContentAlignment.MiddleCenter;

        // Label atrofiga doimiy chetka (ramka) qo'shish
        lbl.BorderStyle = BorderStyle.Fixed3D;

        // Shrift yaratish
        Font F = new Font("Arial", 15, FontStyle.Italic);
        // Arial shrifti, 15 o'lcham, kursiv uslub

        // Labelga yangi shriftni belgilash
        lbl.Font = F;

        // Matn rangini ko'k qilish
        lbl.ForeColor = Color.Blue;

        // Labelni formaga qo'shish
        this.Controls.Add(lbl);
        // Bunda label forma ichida namoyon bo'ladi

        // === BUTTON (TUGMA) ===

        // Yangi tugma yaratish
        Button btn = new Button();

        // Tugmaga matn berish
        btn.Text = "Yopish";

        // Tugmaning joylashuvi va o'lchami: X=100, Y=60, Width=90, Height=30
        btn.Bounds = new Rectangle(100, 60, 90, 30);

        // Tugma shriftini o'zgartirish:
        // Asl shrift nomi + o'lchamni 3 taga oshirish + qalin + tagi chizilgan
        btn.Font = new Font(
            btn.Font.Name,           // Joriy shrift nomi (masalan: Segoe UI)
            btn.Font.Size + 3,       // Hozirgisidan 3 taga katta
            FontStyle.Underline | FontStyle.Bold  // Qalin va tagi chizilgan
        );

        // Hodisa: Tugmaga bosilganda nima sodir bo'ladi?
        btn.Click += delegate (Object a, EventArgs b)
        {
            // Dasturni butunlay to'xtatish
            Application.Exit();
        };
        // delegate(...) — anonim metod (lambda emas, lekin xuddi shunday)

        // Tugmani formaga qo'shish
        this.Controls.Add(btn);

        // Endi forma quyidagilarga ega:
        // - Sarlavha
        // - Ikonka
        // - Markazlashtirilgan ko'k matn
        // - "Yopish" tugmasi
        // - Ramka chegarasi, kattalashtirish taqiqlangan
    }
}
// ASOSIY DASTUR KLASI
class ButtonAndLabelDemo
{
    // [STAThread] - WINDOWS FORMS UCHUN MUHIM!
    // Barcha GUI ilovalar "Single Threaded Apartment" rejimida ishlaydi
    [STAThread]
    static void Main()
    {
        // Yangi forma yaratish: xabar va sarlavha beriladi
        MyForm mf = new MyForm("Hammaga Salom!!", "Tugmali oyna");

        // Dasturni ishga tushirish
        Application.Run(mf);
        // Bu yerda:
        // - Oyna ochiladi
        // - Foydalanuvchi bilan muloqot boshlanadi
        // - "Yopish" tugmasi bosilguncha ishlab turadi
        // - Application.Exit() chaqirilsa — dastur to'xtaydi
    }
}