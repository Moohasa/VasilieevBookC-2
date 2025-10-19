// Kerakli nomlar fazosini ulash
using System;                    // object, string, int kabi asosiy turlar uchun
using System.Windows.Forms;      // Form, Application klasslari uchun

namespace Project1
{
    class SimpleFormDemo
    {
        // [STAThread] - WINDOWS FORMS UCHUN MUHIM!
        // Barcha UI dasturlari "Single Threaded Apartment" rejimida ishlaydi
        [STAThread]
        static void Main()
        {
            // Yangi forma (oyna) yaratish
            Form mf = new Form();

            // Formaning sarlavhasini o'rnatish
            mf.Text = "Oddiy oyna";

            // Formaning balandligi (piksel)
            mf.Height = 400;

            // Formaning kengligi (piksel)
            mf.Width = 600;

            // Dasturni ishga tushirish
            // Application.Run() - boshqaruvni Windows Forms ilovasiga uzatadi
            // mf oynasi yopilgunga qadar dastur ishlab turadi
            Application.Run(mf);
            // ⚠️ Agar xato bo'lsa — sababi:
            // 1. System.Windows.Forms.dll ulanmagan
            // 2. System.Drawing.dll ulanmagan (Height/Width uchun kerak emas, lekin ko'pincha kerak)
            // 3. Empty Project da System.dll ham ulanmagan bo'lishi mumkin
        }
    }
}