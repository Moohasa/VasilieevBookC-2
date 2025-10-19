// Kerakli nomlar fazolarini ulash

using System;                   // object, string, int kabi asosiy turlar uchun
using System.Windows.Forms;     // Form, Application, Button, Color klaslari uchun
using System.Drawing;           // Color, Point, Size, Font — grafik tuzilmalar uchun
// O'Z KLASINGIZ: MyForm → Form dan meros oladi
class MyForm : Form
{
    // Xususiy maydon: oynaning boshlang'ich fon rangi saqlanadi
    private Color baseColor;

    // Konstruktor: foydalanuvchi tomonidan sarlavha beriladi
    public MyForm(string txt) : base()
    {
        // Sarlavha (oyna tepasidagi matn)
        Text = txt;

        // Oynaning o'lchamlari
        Height = 400;   // Balandligi
        Width = 600;    // Kengligi

        // Oyna ramkasi turini belgilash
        FormBorderStyle = FormBorderStyle.Fixed3D;
        // Foydalanuvchi oynani hajmini o'zgartira olmaydi (Fixed)
        // Ramka 3D ko'rinishga ega

        // Boshlang'ich fon rangini saqlash
        baseColor = BackColor;
        // BackColor — Form klassining xususiyati, standart qiymat — oq yoki tizim rangi

        // Hodisa: foydalanuvchi oynaga kirganda (mouse enter)
        MouseEnter += (a, b) =>
        {
            // Fon rangini qizilga o'zgartirish
            BackColor = Color.Red;
        };

        // ⚠️ Eslatma: MouseLeave hodisasi yo'q → rang qaytmaydi!
        // Agar kerak bo'lsa:
        // MouseLeave += (a, b) => BackColor = baseColor;
    }

    // Statik metod: yangi forma ochish uchun
    public static void show(string txt)
    {
        // Yangi MyForm obyekti yaratiladi va ishga tushiriladi
        Application.Run(new MyForm(txt));
        // Application.Run() — dasturni "UI loop" rejimiga o'tkazadi
        // Oyna yopilgunga qadar ushbu metod tugamaydi
    }
}
// Asosiy dastur klassi
class MoreSimpleFormDemo
{
    // [STAThread] - WINDOWS FORMS UCHUN MUHIM!
    // UI ilovalar bir thread rejimida ishlaydi (STA)
    [STAThread]
    static void Main()
    {
        // Birinchi oyna ochiladi
        MyForm.show("Birinchi oyna");
        // Dastur shu joyda to'xtaydi, birinchi oyna yopilguncha keyingi qatorga o'tmaydi

        // Ikkinchi oyna ochiladi — faqat birinchi yopilgandan keyin
        MyForm.show("Ikkinchi oyna");
        // Shunday qilib, ikki oyna bir vaqtda emas, ketma-ket ochiladi
    }
}