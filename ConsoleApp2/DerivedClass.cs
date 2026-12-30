public class DerivedClass : BasicClass
{
    public void ShowDerivedMessage()
    {
        Console.WriteLine("Hello from the derived class");
        ShowMessage();
    }
}
