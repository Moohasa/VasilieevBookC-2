// Kerakli nomlar fazolarini ulash

using System;                   // object, string, int kabi asosiy turlar uchun
using System.Drawing;           // Pen, Graphics, Color, Point, Size — grafik chizish uchun
using System.Windows.Forms;     // Form, Label, Panel, Cursor, Application — GUI elementlari uchun
// Asosiy forma — sichqoncha koordinatalarini ko'rsatadi va ular orqali chizadi
using System.Drawing;
using System.Windows.Forms;

class MyForm : Form
{
    // === MAYDONLAR ===

    private Pen p;   // Chizish uchun "qalam"
    private Graphics g; // Chizish konteksti (grafik sath)

    // === KONSTRUKTOR ===
    public MyForm() : base()
    {
        // Oynaning ramka turini belgilash: kichikroq, faqat sarlavha bor
        this.FormBorderStyle = FormBorderStyle.FixedToolWindow;

        // Oynaning sarlavhasi
        this.Text = "Ko'rsatkich koordinatorlari";

        // === LABEL (ma'lumotni ko'rsatadigan soha) ===

        Label lbl = new Label();
        lbl.Width = 300;
        lbl.Height = 30;
        lbl.Location = new Point(5, 5);
        lbl.BorderStyle = BorderStyle.Fixed3D;
        lbl.Font = new Font("Arial", 10, FontStyle.Bold);
        lbl.TextAlign = ContentAlignment.MiddleCenter; // Matnni markazlashtirish
        this.Controls.Add(lbl);

        // === PANEL (asosiy chizish maydoni) ===

        Panel pn = new Panel();
        pn.Width = lbl.Width;                            // Bir xil kenglik
        pn.Height = 300;                                 // Balandligi
        pn.Top = lbl.Bottom + 5;                         // Pastroq
        pn.Left = lbl.Left;                              // Chapdan bir xil
        pn.BorderStyle = BorderStyle.Fixed3D;
        pn.BackColor = Color.Yellow;                     // Fon rangi — saryog'
        pn.Cursor = Cursors.Hand;                        // Sichqoncha ko'rsatkichi "qo'l" bo'ladi

        // Chizish uchun "qalam" yaratish
        p = new Pen(Color.Blue, 3);                      // Ko'k rang, 3px qalinlik

        // Panelga tegishli grafik kontekstni olish
        g = pn.CreateGraphics();

        // === HODISA: Sichqoncha harakatlantirilganda ===

        pn.MouseMove += (obj, ea) =>
        {
            // Panelni tozalash (avvalgi chiziqlarni o'chirish)
            pn.Refresh();

            // Yangi koordinatalarni labelga chiqarish
            lbl.Text = "Gorizontal:  " + ea.X;
            lbl.Text += "      ";                        // Bo'sh joy
            lbl.Text += "Vertikal:   " + ea.Y;

            // GORIZONTAL chiziq: Y o'qida, X bo'yicha uzun
            g.DrawLine(p,
                new Point(0, ea.Y),                       // Chap chekka
                new Point(pn.ClientSize.Width, ea.Y));   // O'ng chekka

            // VERTIKAL chiziq: X o'qida, Y bo'yicha uzun
            g.DrawLine(p,
                new Point(ea.X, 0),                       // Yuqori chekka
                new Point(ea.X, pn.ClientSize.Height));  // Pastki chekka
        };

        // === HODISA: Sichqoncha paneldan chiqqanda ===

        pn.MouseLeave += (obj, ae) =>
        {
            // Ma'lumotni tozalash
            lbl.Text = "";

            // Panelni tozalash
            pn.Refresh();
        };

        // Panelni formaga qo'shish
        this.Controls.Add(pn);
    }

    // === DESTRUCTOR (xotirani tozalash) ===
    ~MyForm()
    {
        // Graphics obyektini tozalash
        // Lekin bu yerda xato: ikki marta Dispose() chaqirilmoqda
        g?.Dispose(); // ? — agar g null bo'lmasa
        p?.Dispose();
        // Eslatma: Destructor odatda ishlatilmaydi — Finalize() avtomatik chaqiriladi
    }
}

// Asosiy dastur klassi
class CoursorDemo
{
    // [STAThread] - WINDOWS FORMS UCHUN MUHIM!
    // Barcha GUI ilovalar "Single Threaded Apartment" rejimida ishlaydi
    [STAThread]
    static void Main()
    {
        // Yangi forma yaratish va ishga tushirish
        Application.Run(new MyForm());
        // Bu yerda:
        // - Oyna ochiladi
        // - Foydalanuvchi sichqonchasini harakatlantiradi
        // - Koordinatalar ko'rinadi
        // - Kesuvchi chiziqlar hosil bo'ladi
    }
}