// Kerakli nomlar fazolarini ulash

using System;                   // object, string, int kabi asosiy turlar uchun
using System.Windows.Forms;     // Form, TextBox, CheckBox, Button, Label, Application — GUI elementlari uchun
using System.Drawing;           // Color, Point, Size, Font, Image — grafik tuzilmalar uchun

// Asosiy kirish oynasi — foydalanuvchidan ma'lumot so'raydi
class MyInputBox : Form
{
    // === ICHKI KLAS: MyForm (Natijani ko'rsatadigan oyna) ===

    // ❓ "Klass ichida klassmi?" — HA, BUNAQA MUMKIN!
    // Bu — ichki (nested) klass. Faqat MyInputBox ichida ishlatiladi.
    private class MyForm : Form
    {
        // Hayvonlarning namo yozuvi (foydalanuvchiga ko'rinadi)
        private string[] animals =
        {
            "Bo'ri",
            "Tulki",
            "Ayiq",
            "Tipratikon"
        };

        // Rasm fayllarining nomlari (ichki ishlatiladi)
        private string[] files =
        {
            "buri.jpg",
            "tulki.jpg",
            "ayiq.jpg",
            "tipratikon.jpg"
        };

        // Rasmlar saqlangan papkaning to'liq yo'li
        private string path = "D:/my_projects/Vasilev_2/Listinglar/Modul_08_GrafikIlova/Resourses/App07/";

        // Konstruktor: hayvon nomi (t) va ro'yxatdan topish usuli (state) qabul qiladi
        public MyForm(string t, bool state) : base()
        {
            // Dastlab jirafa tanlangan deb hisoblaymiz (topilmasa)
            string txt = "Jirafa";
            string file = "jirafa.jpg";

            // Hayvonlarni qidirish
            for (int i = 0; i < animals.Length; i++)
            {
                if (t == animals[i] ||
                    ((t.ToLower() == animals[i].ToLower()) & state))
                {
                    // To'g'ri topildi:
                    // 1. Aniq mos kelishi
                    // 2. Yoki registr farqi befarq bo'lsa (state=true)
                    txt = animals[i];
                    file = files[i];
                    break;
                }
            }

            // Oynaning sarlavhasi — topilgan hayvon nomi
            this.Text = txt;

            // Shrift sozlamalari
            this.Font = new Font("Courier New", 12, FontStyle.Bold);

            // Ramka turini belgilash
            this.FormBorderStyle = FormBorderStyle.Fixed3D;

            // "Kengaytirish" tugmasini o'chirish
            this.MaximizeBox = false;

            // Rasmni yuklash
            Image img = Image.FromFile(path + file);
            int h = img.Height;
            int w = img.Width;

            // Rasmni ko'rsatadigan matn maydoni
            Label lbl = new Label();
            lbl.Image = img;
            lbl.SetBounds(20, 20, w + 4, h + 4); // Chetkalar uchun +4
            lbl.BorderStyle = BorderStyle.FixedSingle;
            this.Controls.Add(lbl);

            // "OK" tugmasi
            Button btn = new Button();
            btn.Text = "OK";
            btn.SetBounds(w / 4 + 10, lbl.Bottom + 5, w / 2, 30);
            btn.Click += (x, y) => Application.Exit(); // Dasturni yopish
            this.Controls.Add(btn);

            // Oynaning yakuniy o'lchami
            this.Size = new Size(w + 40, btn.Bottom + 50);

            // Markazda ochilsin
            this.StartPosition = FormStartPosition.CenterScreen;
        }
    }

    // === MAYDONLAR (GUI ELEMENTLARI) ===

    private CheckBox option;   // Registr hisobga olinmaydigan qidiruv
    private Button ok;         // OK tugmasi
    private Button cancel;     // Bekor qilish tugmasi
    private TextBox tb;        // Matn kiritish maydoni

    // === KONSTRUKTOR ===
    public MyInputBox() : base()
    {
        // Asosiy oyna sozlamalari
        this.Size = new Size(250, 190);
        this.Text = "Hayvon nomi";
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.Font = new Font("Times New Roman", 13, FontStyle.Regular);

        // === LABEL (yo'riqnoma) ===
        Label lbl = new Label();
        lbl.Text = "Hayvonni nomini tanlang";
        lbl.Height = 30;
        lbl.Width = this.Width - 30;
        lbl.Left = 10;
        lbl.Top = 10;
        this.Controls.Add(lbl);

        // === TEXTBOX (matn kiritish) ===
        tb = new TextBox();
        tb.Width = this.Width - 30;
        tb.Left = lbl.Left;
        tb.Top = lbl.Bottom + 5;
        this.Controls.Add(tb);

        // === CHECKBOX (registrni e'tiborsiz qoldirish) ===
        option = new CheckBox();
        option.Text = "Registir hisobga olinmagan";
        option.Left = tb.Left;
        option.Top = tb.Bottom + 5;
        option.Height = 30;
        option.Width = tb.Width;
        option.Checked = true; // Dastlab tekshirilgan
        this.Controls.Add(option);

        // === TUGMALAR ===

        // OK tugmasi
        ok = new Button();
        ok.Text = "OK";
        ok.Width = this.Width / 2 - 20;
        ok.Height = 30;
        ok.Left = tb.Left;
        ok.Top = option.Bottom + 5;
        ok.Click += OnBtnsClick; // Hodisa ulanadi
        this.Controls.Add(ok);

        // BEKOR QILISH tugmasi
        cancel = new Button();
        cancel.Text = "Bekor qilish";
        cancel.Size = ok.Size;
        cancel.Top = ok.Top;
        cancel.Left = tb.Right - cancel.Width; // O'ng tomondan joylashtirish
        cancel.Click += OnBtnsClick;
        this.Controls.Add(cancel);
    }

    // === STATIK METOD (dasturni boshlash uchun) ===
    public static void ShowInputBox()
    {
        // Yangi MyInputBox yaratiladi va ishga tushiriladi
        Application.Run(new MyInputBox());
    }

    // === HODISA METODI ===
    private void OnBtnsClick(object obj, EventArgs ea)
    {
        // Qaysi tugma bosilganligini aniqlash
        Button btn = (Button)obj;

        if (btn == ok)
        {
            // OK bosilganda: joriy oyna yashiriladi
            this.Visible = false;

            // Yangi natija oynasi ochiladi
            new MyForm(tb.Text, option.Checked).ShowDialog();
            // ShowDialog() — modal oyna (asosiy oynaga qaytguncha bloklaydi)
        }
        else
        {
            // Bekor qilish bosilganda: dastur to'xtaydi
            Application.Exit();
        }
    }
}
// Asosiy dastur klassi
class TextBoxCheckBoxDemo
{
    // [STAThread] - WINDOWS FORMS UCHUN MUHIM!
    // Barcha GUI ilovalar "Single Threaded Apartment" rejimida ishlaydi
    [STAThread]
    static void Main()
    {
        // Statik metod orqali dastur ishga tushiriladi
        MyInputBox.ShowInputBox();
        // Bu yerda:
        // - Foydalanuvchi matn kiritadi
        // - Registir sozlamasi tanlanadi
        // - OK → natija oynasi
        // - Bekor qilish → dastur yopiladi
    }
}