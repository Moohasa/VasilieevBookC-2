using System;
delegate void Text(string t);
class MyClass
{
    public string text;
    public MyClass(string t)
    {
        text = t;
    }
    public event Text eventHabar;
    public void triggerHabar()
    {
        if(eventHabar != null)
        {
            text +=("  Matn hodisa habari");
            eventHabar(text);
        }
    }

}
class HodisaClass 
{
 
    public void habar(string  t)
    {
        Console.WriteLine("Hodisa: " + t);
    }
}
class Progrma
{
    static void Main()
    {
        MyClass obj1 = new MyClass("1-Matn");
        MyClass obj2 = new MyClass("2-Matn");
        HodisaClass hodisa = new HodisaClass();

        obj1.eventHabar += hodisa.habar;
        obj2.eventHabar += hodisa.habar;

        obj1.triggerHabar();
        obj2.triggerHabar();
    }
}
