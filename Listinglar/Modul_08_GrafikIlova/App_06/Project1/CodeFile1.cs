using System;
using System.Windows.Forms;
using System.Drawing;
class MyButton : Button
{
    public MyButton(string name) : base()
    {
        this.Text = name;
        this.Click += (x, y) =>
        {
            Application.Exit();
        };
    }
}
class MyForm : Form
{
    private string[] animals =
    {
        "Bo'ri",
        "Tulki",
        "Ayiq",
        "Tipratikon"
    };
    private string[] files =
    {
        "buri.jpg",
        "tulki.jpg",
        "ayiq.jpg",
        "tipratikon.jpg"
    };
    private string path =
        "D:/my_projects/Vasilev_2/Listinglar/Modul_08_GrafikIlova/Resourses/App06/";
    private int index = 0;
    private Label pict;
    private RadioButton[] radio;
    public MyForm() : base()
    {
        this.Width = 310;
        this.Height = 200;
        this.StartPosition = FormStartPosition.Manual;
        this.Location = new Point( 400, 300);
        this.Text = "Hayvonlar Dunyosi";
        this.MaximizeBox = false;
        Panel pnl = new Panel();
        pnl.Width = this.ClientSize.Width - 10;
        pnl.Height = this.ClientSize.Height - 10;
        pnl.Left = 5;
        pnl.Top = 5;
        pnl.BorderStyle = BorderStyle.FixedSingle;
        pict = new Label();
        pict.SetBounds(5, 5, 154, 104);
        pict.BorderStyle = BorderStyle.FixedSingle;
        pict.Image = Image.FromFile(path+files[index]);
        pnl.Controls.Add( pict );
        radio = new RadioButton[animals.Length];
        GroupBox gb = new GroupBox();
        gb.Left = pict.Right + 5;
        gb.Top = pict.Top;
        gb.Width = 115;
        gb.Height = pict.Height;
        gb.Text = "Sizning tanloviz";
        gb.Font = new Font("Courier New",12,FontStyle.Bold);
        int h = 17;
        for(int i = 0; i < radio.Length; i++)
        {
            radio[i] = new RadioButton();
            radio[i].Text = animals[i];
            radio[i].Checked = (i == index);
            radio[i].SetBounds(10, 20 + i * (h + 4), 100, h);
            radio[i].CheckedChanged += OnRadioClick;
            gb.Controls.Add(radio[i]);
        }
        pnl.Controls.Add(gb);
        MyButton btn = new MyButton("Ok");
        btn.Height = 30;
        btn.Width = pnl.Width / 3;
        btn.Left = pnl.Width / 3;
        btn.Top = pict.Bottom + 5;
        btn.Font = gb.Font;
        pnl.Controls.Add(btn);
        this.Controls.Add(pnl);
    }
    private void OnRadioClick(object obj, EventArgs eventArgs)
    {
        for(int i =0; i < radio.Length;i++)
        {
            if (radio[i].Checked)
            {
                pict.Image = Image.FromFile(path + files[i]);
                return;
            }
        }
    }
}
class RadioButtonDemo
{
    [STAThread]
    static void Main()
    {
        Application.Run(new MyForm());
    }
}