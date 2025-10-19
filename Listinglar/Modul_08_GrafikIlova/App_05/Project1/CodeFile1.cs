using System;
using System.Drawing;
using System.Windows.Forms;
// O'Z KLASINGIZ: MyForm → Form dan meros oladi
class MyForm : Form
{
    // === KONSTRUKTOR ===
    // Uchta argument qabul qiladi:
    // 1. data: ikkita o'lchovli matritsa (hayvon nomlari va rasm fayllari)
    // 2. title: forma sarlavhasi
    // 3. path: rasmlar saqlangan papkaning to'liq yo'li
    public MyForm(string[,] data, string title, string path) : base()
    {
        // === FORMA SOZLAMALARI ===

        // Oynaning sarlavhasi
        this.Text = title;

        // Oynaning o'lchami: 295x155 piksel
        this.Size = new Size(295, 155);

        // Oyna ekranning markazida ochilsin
        this.StartPosition = FormStartPosition.CenterScreen;

        // Ramka turini belgilash: o'zgarmas chetka
        this.FormBorderStyle = FormBorderStyle.FixedSingle;

        // "Kengaytirish" tugmasini o'chirish
        this.MaximizeBox = false;
        // Foydalanuvchi oynani kattalashtira olmaydi

        // Umumiy shrift sozlamalari
        this.Font = new Font("Times New Roman", 12, FontStyle.Italic | FontStyle.Bold);
        // Barcha matnlar (agar alohida belgilanmasa) ushbu shriftda bo'ladi

        // === LABEL (RASM UCHUN) ===

        // Yangi matn maydoni yaratish (rasmni ko'rsatish uchun)
        Label pict = new Label();

        // Joylashuv va o'lcham: X=5, Y=5, Width=154, Height=104
        pict.SetBounds(5, 5, 154, 104);
        // SetBounds() — Location + Size ni bitta usulda o'rnatish

        // Chetkaga doimiy ramka qo'shish
        pict.BorderStyle = BorderStyle.FixedSingle;

        // Dastlabki holati: hech qanday rasm yo'q
        // Rasm faqat `list` da tanlov qilinganda o'rnatiladi

        // Rasmni formaga qo'shish
        this.Controls.Add(pict);

        // === LISTBOX (TANLASH RO'YXATI) ===

        // Yangi ro'yxat yaratish
        ListBox list = new ListBox();

        // O'lchami
        list.Size = new Size(110, 80);

        // Joylashuv: rasmning o'ng tomonidan 5px oraliq
        list.Left = pict.Right + 5; // pict.Right = 5+154 = 159 → Left = 164
        list.Top = pict.Top;        // Yuqoridan bir xil balandlikda

        // Ro'yxatga hayvonlarni qo'shish
        for (int i = 0; i < data.GetLength(1); i++)
        {
            list.Items.Add(data[0, i]);
            // data[0,i] — birinchi qator: hayvon nomlari
        }

        // Hodisa: agar tanlov o'zgargan bo'lsa, nima sodir bo'ladi?
        list.SelectedIndexChanged += (x, y) =>
        {
            // Tanlangan element indeksini olish
            int index = list.SelectedIndex;

            // Yangi rasmni yuklash: tanlangan hayvonning rasmi
            pict.Image = Image.FromFile(path + data[1, index]);
            // data[1,index] — ikkinchi qator: rasm fayl nomlari
        };
        // Lambda ifodasi — zamonaviy, aniq usul

        // ListBoxni formaga qo'shish
        this.Controls.Add(list);

        // === BUTTON (TUGMA) ===

        // Yangi tugma yaratish
        Button btn = new Button();

        // O'lchamlari
        btn.Width = list.Width;     // Bir xil kenglik
        btn.Height = 25;            // Balandligi

        // Joylashuvi: ro'yxatdan yuqorida
        btn.Left = list.Left;       // Chapdan bir xil
        btn.Top = pict.Top - btn.Height; // Pastroq emas, balki yuqorida

        // Hodisa: Tugmaga bosilganda nima sodir bo'ladi?
        btn.Click += (x, y) =>
        {
            // Dasturni butunlay to'xtatish
            Application.Exit();
        };

        // Tugmani formaga qo'shish
        this.Controls.Add(btn);

        // === DASTLABKI HOLATNI SOZLASH ===

        // Oxirgi elementni avtomatik tanlash
        list.SetSelected(list.Items.Count - 1, true);
        // list.Items.Count = 4 → index = 3 → "Tipratikon"
        // Shu sababli dastlab oxirgi hayvonning rasmi ko'rinadi
    }
}
// ASOSIY DASTUR KLASI
class ListDemo
{
    // [STAThread] - WINDOWS FORMS UCHUN MUHIM!
    // Barcha GUI ilovalar "Single Threaded Apartment" rejimida ishlaydi
    [STAThread]
    static void Main()
    {
        // Ikki o'lchovli matritsa: 2 qator, 4 ustun
        string[,] data =
        {
            // 1-qator: hayvonlarning namo yozuvi (foydalanuvchiga ko'rinadi)
            {
                "Bo'ri",
                "Tulki",
                "Ayiq",
                "Tipratikon"
            },
            // 2-qator: rasm fayllarining nomlari (ichki ishlatiladi)
            {
                "buri.jpg",
                "tulki.jpg",
                "ayiq.jpg",
                "tipratikon.jpg"
            }
        };

        // Forma sarlavhasi
        string title = "Hayvonlar olami";

        // Rasmlar saqlangan papkaning to'liq yo'li
        string path =
            "D:/my_projects/Vasilev_2/Listinglar/Modul_08_GrafikIlova/Resourses/App05/";

        // Yangi forma yaratish
        MyForm wnd = new MyForm(data, title, path);

        // Dasturni ishga tushirish
        Application.Run(wnd);
        // Bu yerda:
        // - Oyna ochiladi
        // - Foydalanuvchi bilan muloqot boshlanadi
        // - ListBox yoki tugma orqali hodisalar sodir bo'ladi
        // - Application.Exit() chaqirilsa — dastur to'xtaydi
    }
}