// Kerakli nomlar fazolarini ulash

using System;                   // object, string, int kabi asosiy turlar uchun
using System.Windows.Forms;     // Form, TextBox, CheckBox, Button, Label, Application — GUI elementlari uchun
using System.Drawing;           // Color, Point, Size, Font, Image — grafik tuzilmalar uchun
// Asosiy forma — foydalanuvchidan hayvon nomini so'raydi
// Asosiy forma — menyu, toolbar, rasm va tugma orqali hayvonni ko'rsatadi
class MyForm : Form
{
    // Rasmlar saqlangan papkaning to'liq yo'li
    private string path =
        "D:/my_projects/Vasilev_2/Listinglar/Modul_08_GrafikIlova/Resourses/App08/";

    // === GUI ELEMENTLAR MAYDONLARI ===

    private Label pict;  // Rasmni ko'rsatadigan matn maydoni
    private Button btn;  // "Chiqish" tugmasi

    // === KONSTRUKTOR ===
    public MyForm() : base()
    {
        // === FORMA SOZLAMALARI ===

        this.Size = new Size(400, 600);                    // Oynaning hajmi
        this.StartPosition = FormStartPosition.CenterScreen; // Markazda ochilsin
        this.Text = "Hayvonlar olami";                     // Sarlavha
        this.FormBorderStyle = FormBorderStyle.FixedSingle; // O'zgarmas ramka
        this.MaximizeBox = false;                          // Kengaytirish tugmasi o'chirilgan

        // === MENYU (MainMenu) ===

        // Yangi menyu yaratish
        MainMenu menu = new MainMenu();

        // "Dastur" menyusi
        MenuItem prog = new MenuItem("Dastur");
        // "Chiqish" buyrug'i → OnButtonClick chaqiriladi
        prog.MenuItems.Add("Chiqish", OnButtonClick);

        // "Chiroyli" hayvonlar guruhu
        MenuItem beatiful = new MenuItem("Chiroyli");

        // "Kuchli" hayvonlar guruhu
        MenuItem strong = new MenuItem("Kuchli");

        // === HAYVONLAR MENYUSI ===

        // Tulki
        MenuItem tulki = new MenuItem("Tulki");
        tulki.Click += (x, y) => set("Tulki", "tulki.jpg"); // Lambda orqali hodisa

        // Bo'ri
        MenuItem buri = new MenuItem("Bo'ri");
        buri.Click += (x, y) => set("Bo'ri", "buri.jpg");

        // Ayiq
        MenuItem ayiq = new MenuItem("Ayiq");
        ayiq.Click += (x, y) => set("Ayiq", "ayiq.jpg");

        // Tipratikon
        MenuItem tipratikon = new MenuItem("Tipratikon");
        tipratikon.Click += (x, y) => set("Tipratikon", "tipratikon.jpg");

        // Jirafa
        MenuItem jirafa = new MenuItem("Jirafa");
        jirafa.Click += (x, y) => set("Jirafa", "jirafa.jpg");

        // === MENYUGA GURUHLARNI QO'SHISH ===

        // "Chiroyli" guruhiga hayvonlar qo'shiladi
        beatiful.MenuItems.Add(jirafa);
        beatiful.MenuItems.Add(tulki);
        beatiful.MenuItems.Add(tipratikon);

        // "Kuchli" guruhiga hayvonlar qo'shiladi
        strong.MenuItems.Add(buri);
        strong.MenuItems.Add(ayiq);

        // Asosiy menyuga barcha bo'limlar qo'shiladi
        menu.MenuItems.Add(prog);       // Dastur
        menu.MenuItems.Add(beatiful);   // Chiroyli
        menu.MenuItems.Add(strong);     // Kuchli

        // Formaga menyuni ulash
        this.Menu = menu;

        // === TOOLBAR (ToolStrip) ===

        // Qurollar paneli yaratish
        ToolStrip ts = new ToolStrip();

        // Toolbar tugmalari (rasmli)
        ToolStripButton tsb1 = new ToolStripButton(Image.FromFile(path + "tulki.jpg"));
        ToolStripButton tsb2 = new ToolStripButton(Image.FromFile(path + "buri.jpg"));
        ToolStripButton tsb3 = new ToolStripButton(Image.FromFile(path + "tipratikon.jpg"));
        ToolStripButton tsb4 = new ToolStripButton(Image.FromFile(path + "ayiq.jpg"));
        ToolStripButton tsb5 = new ToolStripButton(Image.FromFile(path + "jirafa.jpg"));

        // Har bir tugmaga so'zlovchi matn (Tooltip)
        tsb1.ToolTipText = "Tulki";
        tsb2.ToolTipText = "Bo'ri";
        tsb3.ToolTipText = "Tipratikon";
        tsb4.ToolTipText = "Ayiq";
        tsb5.ToolTipText = "Jirafa";

        // Tugmalarga hodisalar ulash:
        // Har bir toolbar tugmasi mos menyuga bosilganidek ishlaydi
        tsb1.Click += (x, y) => tulki.PerformClick();      // Menyudagi "Tulki" ni simulyatsiya qilish
        tsb2.Click += (x, y) => buri.PerformClick();
        tsb3.Click += (x, y) => tipratikon.PerformClick();
        tsb4.Click += (x, y) => ayiq.PerformClick();
        tsb5.Click += (x, y) => jirafa.PerformClick();

        // Barcha toolbar tugmalarini qurol paneliga qo'shish
        ts.Items.Add(tsb1);
        ts.Items.Add(tsb2);
        ts.Items.Add(tsb3);
        ts.Items.Add(tsb4);
        ts.Items.Add(tsb5);

        // Qurol panelini formaga qo'shish
        this.Controls.Add(ts);

        // === LABEL (RASM UCHUN) ===

        // Rasmni ko'rsatadigan matn maydoni
        pict = new Label();
        pict.SetBounds(35, 25, 154, 104);                  // Joylashuv va o'lcham
        pict.BorderStyle = BorderStyle.FixedSingle;        // Chetka
        this.Controls.Add(pict);

        // === BUTTON (TUGMA) ===

        // "Chiqish" tugmasi
        btn = new Button();
        btn.Left = pict.Left + 20;                         // Chapdan 20px
        btn.Top = pict.Bottom + 10;                        // Pastdan 10px
        btn.Width = pict.Width - 40;                       // Kengligi
        btn.Height = 30;                                   // Balandligi
        btn.Font = new Font("Courier New", 12, FontStyle.Bold); // Shrift
        btn.Click += OnButtonClick;                        // Hodisa: dasturni yopish
        this.Controls.Add(btn);

        // === DASTLABKI HOLATNI SOZLASH ===

        // Dastlab "Bo'ri" tanlanadi (menyu tugmasi bosiladi)
        buri.PerformClick();
        // Bu "set" metodini chaqiradi → rasm va tugma yangilanadi
    }

    // === YORDAMCHI METOD ===
    // Hayvon nomi va rasmini o'rnatish
    private void set(string name, string file)
    {
        btn.Text = name;                                   // Tugmaga hayvon nomi
        pict.Image = Image.FromFile(path + file);          // Rasmda hayvon tasviri
    }

    // === HODISA METODI ===
    // "Chiqish" tugmasi yoki menyudagi "Chiqish" bosilganda
    private void OnButtonClick(object obj, EventArgs e)
    {
        Application.Exit();                                // Dasturni butunlay yopish
    }
}

// Asosiy dastur klassi
class MainMenuDemo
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
        // - Menyu, toolbar, rasm mavjud
        // - Foydalanuvchi menyuni yoki toolbarni ishlatadi
        // - "Chiqish" bosilganda dastur yopiladi
    }
}