using System;
interface First
{
    void show();
}
interface Second
{
    void show();
}
class MyClass : First, Second
{
    public void show()
    {
        Console.WriteLine("MyClass klassi obyekti");
    }

}
class ImplInterfaceDemo
{
    static void Main()
    {
        MyClass obj = new MyClass();
        First A = obj;
        Second B = obj;
        obj.show();
        A.show();
        B.show();
    }
}
/*
 * First va Second degan ikki interfeys bor,
 * ikkalasida ham bir xil nomdagi show() metodi bor.
MyClass klassi ikkala interfeysni ham meros olgan va
show() metodini oddiy usulda (ya'ni explicit emas) amalga oshirgan.
 */