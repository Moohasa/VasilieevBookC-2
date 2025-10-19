// Kerakli nomlar fazolarini ulash

using System;                   // object, string, int kabi asosiy turlar uchun
using System.Drawing;           // Color, Point, Size, Font, Image — grafik tuzilmalar uchun
using System.Windows.Forms;     // Form, TextBox, CheckBox, Button, Label, Application — GUI elementlari uchun
// Asosiy forma — foydalanuvchidan hayvon nomini so'raydi
// Asosiy forma — matn kiritish orqali hayvon rasmini ko'rsatadi
class MyForm : Form
{
    // === GUI ELEMENTLARI MAYDONLARI ===

    private TextBox tb;  // Matn kiritish maydoni
    private Label lbl;   // Rasmini ko'rsatadigan joy

    // === YORDAMCHI METODLAR ===

    // Metod: Berilgan nom mavjud hayvonmi? Tekshirish
    private bool checkIt(string name)
    {
        switch (name)
        {
            case "Bo'ri":
            case "Tulki":
            case "Ayiq":
            case "Tipratikon":
            case "JIrafa":  // Eslatma: "Jirafa" emas, balki "JIrafa" (katta J) — e'tibor bering
                return true;
            default:
                return false;
        }
        // Bu yerda: agar nom ro'yxatdagi birortasiga mos kelsa → true
    }

    // Metod: Hayvon nomi bo'yicha fayl yo'lini qaytarish
    private string getFile(string name)
    {
        string path = "D:/my_projects/Vasilev_2/Listinglar/Modul_08_GrafikIlova/Resourses/App09/";
        string res = "";

        switch (name)
        {
            case "Bo'ri":
                res = "buri.jpg";
                break;
            case "Tulki":
                res = "tulki.jpg";
                break;
            case "Ayiq":
                res = "ayiq.jpg";
                break;
            case "Tipratikon":
                res = "tipratikon.jpg";
                break;
            case "JIrafa":
                res = "jirafa.jpg";
                break;
                // Boshqa hollarda — res = "" (bo'sh)
        }

        return path + res;  // To'liq fayl yo'lini qaytaradi
    }

    // === KONSTRUKTOR ===
    public MyForm() : base()
    {
        int H = 104;  // Rasm balandligi
        int W = 154;  // Rasm kengligi

        // Oynaning o'lchami
        this.Width = W + 25;
        this.Height = 240;

        // Umumiy shrift
        this.Font = new Font("Arial", 9, FontStyle.Bold);

        // Ramka turini belgilash: kichikroq, faqat sarlavha bor
        this.FormBorderStyle = FormBorderStyle.FixedToolWindow;

        // Markazda ochilsin
        this.StartPosition = FormStartPosition.CenterScreen;

        // === TEXTBOX (matn kiritish) ===

        tb = new TextBox();
        tb.Location = new Point(5, 5);          // Joylashuvi
        tb.Width = W;                           // Kengligi
        tb.Font = new Font("Courier New", 12, FontStyle.Bold); // Shrift
        tb.KeyUp += (x, y) =>                  // Klaviatura tugmasi chiqqanda
        {
            if (checkIt(tb.Text))               // Agar hayvon nomi to'g'ri bo'lsa
            {
                this.Text = tb.Text;            // Oyna sarlavhasini yangilash
                lbl.Image = Image.FromFile(getFile(tb.Text)); // Rasmda ko'rsatish
            }
        };
        this.Controls.Add(tb);

        // === LABEL (rasm uchun) ===

        lbl = new Label();
        lbl.Top = tb.Bottom + 5;                // Pastroq
        lbl.Left = 5;                           // Chapdan
        lbl.Size = new Size(W, H);              // O'lchami
        lbl.BorderStyle = BorderStyle.FixedSingle; // Chetka
        this.Controls.Add(lbl);

        // === CHECKBOX (maydonni qulflash) ===

        CheckBox option = new CheckBox();
        option.Width = W;
        option.Height = 20;
        option.Left = 5;
        option.Top = lbl.Bottom + 5;
        option.Text = "Mydonni qulflash";       // Tugmani bloklash
        option.CheckedChanged += (x, y) =>
        {
            tb.Enabled = !option.Checked;       // Agar belgilangan bo'lsa — textbox o'chadi
            if (option.Checked)
                tb.Text = "";                   // Bo'shatish
        };
        this.Controls.Add(option);

        // === CONTEXT MENYUSI (o'ng tugma menyusi) ===

        ContextMenuStrip menu = new ContextMenuStrip();

        // Menyuga hayvonlarni qo'shish
        menu.Items.Add("Bo'ri");
        menu.Items.Add("Tulki");
        menu.Items.Add("Ayiq");
        menu.Items.Add("Tipratikon");
        menu.Items.Add("Jirafa");

        // Har bir menyuga hodisa ulash
        for (int i = 0; i < menu.Items.Count; i++)
        {
            menu.Items[i].Click += (x, y) =>
            {
                // Qaysi band bosilganligini aniqlash
                string txt = ((ToolStripMenuItem)x).Text;

                // Rasmda ko'rsatish
                lbl.Image = Image.FromFile(getFile(txt));

                // Oyna sarlavhasini yangilash
                this.Text = txt;

                // Checkboxni faollashtirish
                option.Checked = true;
            };
        }

        // Kontekst menyusini labelga bog'lash
        lbl.ContextMenuStrip = menu;
        // Endi foydalanuvchi labellarga o'ng tugma bosganda menyusi chiqadi

        // === BUTTON (OK tugmasi) ===

        Button btn = new Button();
        btn.Text = "OK";
        btn.SetBounds(5, option.Bottom + 5, W, 30);
        btn.Click += (x, y) =>
        {
            Application.Exit(); // Dasturni yopish
        };
        this.Controls.Add(btn);

        // === DASTLABKI HOLATNI SOZLASH ===

        // Dastlab "Bo'ri" tanlanadi (menyu bandi simulyatsiya qilinadi)
        menu.Items[0].PerformClick();
        // Bu "Bo'ri" ni tanlaydi → rasm, sarlavha yangilanadi, checkbox belgilanadi
    }
}
// Asosiy dastur klassi
class ContextMenuDemo
{
    // [STAThread] kerak, lekin siz unutmadingiz
    // Visual Studio ba'zi hollarda avtomatik qo'shadi
    static void Main()
    {
        // Yangi forma yaratish va ishga tushirish
        Application.Run(new MyForm());
        // Bu yerda:
        // - Oyna ochiladi
        // - Foydalanuvchi matn kiritadi yoki kontekst menyudan tanlaydi
        // - Rasmda ko'rsatiladi
        // - "OK" bosilganda dastur yopiladi
    }
}