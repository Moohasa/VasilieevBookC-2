using System;
using System.Windows.Forms;
using System.Drawing;

// O'Z KLASINGIZ: MyForms → Form dan meros oladi
class MyForms : Form
{
    // === MA'LUMOTLAR MASSIVLARI ===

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
    private string path = "D:/my_projects/Vasilev_2/Listinglar/Modul_08_GrafikIlova/Resourses/App04/";

    // Joriy tanlangan indeksni saqlash (dastlab 0)
    private int index = 0;

    // === GUI ELEMENTLAR MAYDONLARI ===

    // Rasmni ko'rsatadigan matn maydoni (Labelga rasm qo'yish mumkin)
    private Label pict;

    // Tanlash uchun ro'yxat (ComboBox)
    private ComboBox list;

    // === KONSTRUKTOR ===
    public MyForms() : base()
    {
        // === FORMA SOZLAMALARI ===

        // Oynaning sarlavhasi
        this.Text = "Hayvonlar dunyosi";

        // Oynaning o'lchami: 300x155 piksel
        this.Size = new Size(300, 155);

        // Ramka turini belgilash: o'zgarmas chetka
        this.FormBorderStyle = FormBorderStyle.FixedSingle;

        // "Kengaytirish" tugmasini o'chirish
        this.MaximizeBox = false;
        // Foydalanuvchi oynani kattalashtira olmaydi

        // === LABEL (RASM UCHUN) ===

        // Yangi matn maydoni yaratish
        pict = new Label();

        // Joylashuv va o'lcham: X=5, Y=5, Width=154, Height=104
        pict.SetBounds(5, 5, 154, 104);
        // SetBounds() — Location + Size ni bitta usulda o'rnatish

        // Chetkaga doimiy ramka qo'shish
        pict.BorderStyle = BorderStyle.FixedSingle;

        // Dastlabki rasmda "Bo'ri" ko'rsatiladi
        pict.Image = Image.FromFile(path + files[index]);
        // Image.FromFile() — fayldan rasm yuklaydi
        // Eslatma: Fayl mavjudligiga ishonch hosil qiling!

        // Rasmni formaga qo'shish
        this.Controls.Add(pict);

        // === COMBOBOX (TANLASH RO'YXATI) ===

        // Yangi tanlash ro'yxati yaratish
        list = new ComboBox();

        // Ro'yxatga hayvonlarni qo'shish
        list.Items.AddRange(animals);
        // animals massividagi barcha elementlar ComboBoxga joylashtiriladi

        // Foydalanuvchi yangi qiymat kiritolmaydi, faqat tanlaydi
        list.DropDownStyle = ComboBoxStyle.DropDownList;
        // Agar Simple yoki DropDown bo'lsa — foydalanuvchi yozishi mumkin

        // Dastlab "Bo'ri" tanlangan (index=0)
        list.SelectedIndex = index;

        // Joylashuv: rasmning o'ng tomonidan 5px oraliq
        list.Left = pict.Right + 5; // pict.Right = 5+154 = 159 → Left = 164
        list.Top = pict.Top;        // Yuqoridan bir xil balandlikda

        // O'lchami
        list.Size = new Size(110, 55);

        // Shrift sozlamalari
        list.Font = new Font("Courier New", 12, FontStyle.Bold);
        // Courier New shrifti, 12 o'lcham, qalin

        // Hodisa: agar tanlov o'zgargan bo'lsa, nima sodir bo'ladi?
        list.SelectedIndexChanged += OnItemChanged;
        // Har safar boshqa hayvon tanlanganda OnItemChanged chaqiriladi

        // ComboBoxni formaga qo'shish
        this.Controls.Add(list);

        // === BUTTON (TUGMA) ===

        // Yangi tugma yaratish
        Button btn = new Button();

        // Tugmaga matn berish
        btn.Text = "OK";

        // Joylashuv: ComboBox ostida
        btn.Left = list.Left;       // Chapdan bir xil
        btn.Top = list.Bottom + 10; // Pastroq, 10px oraliq
        // list.Bottom = Top + Height = 5 + 55 = 60 → btn.Top = 70

        // O'lchami
        btn.Width = list.Width;     // Bir xil kenglik
        btn.Height = 30;            // Balandligi

        // Shriftini ComboBoxdek qilish
        btn.Font = list.Font;

        // Hodisa: Tugmaga bosilganda nima sodir bo'ladi?
        btn.Click += OnButtonClick;
        // OnButtonClick metodi chaqiriladi

        // Tugmani formaga qo'shish
        this.Controls.Add(btn);

        // Endi forma quyidagilarga ega:
        // - Sarlavha
        // - Rasm (Label orqali)
        // - Tanlash ro'yxati (ComboBox)
        // - "OK" tugmasi
        // - Maximal o'lcham o'zgartirish taqiqlangan
    }

    // === HODISA METODLARI ===

    // Metod: Tanlangan element o'zgarganda chaqiriladi
    private void OnItemChanged(object obj, EventArgs ea)
    {
        // ComboBoxning joriy tanlangan indeksini olish
        int index = list.SelectedIndex;

        // Yangi rasmni yuklash: tanlangan hayvonning rasmi
        pict.Image = Image.FromFile(path + files[index]);
        // Misol: "Tulki" tanlanganda → path + "tulki.jpg"
    }

    // Metod: Tugmaga bosilganda chaqiriladi
    private void OnButtonClick(object obj, EventArgs ea)
    {
        // Dasturni butunlay to'xtatish
        Application.Exit();
    }
}
// ASOSIY DASTUR KLASI
class ComboBoxDemo
{
    // [STAThread] - WINDOWS FORMS UCHUN MUHIM!
    // Barcha GUI ilovalar "Single Threaded Apartment" rejimida ishlaydi
    [STAThread]
    static void Main()
    {
        // Yangi forma yaratish
        MyForms mf = new MyForms();

        // Dasturni ishga tushirish
        Application.Run(mf);
        // Bu yerda:
        // - Oyna ochiladi
        // - Foydalanuvchi bilan muloqot boshlanadi
        // - ComboBox yoki tugma orqali hodisalar sodir bo'ladi
        // - Application.Exit() chaqirilsa — dastur to'xtaydi
    }
}