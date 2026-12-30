using System;

class Program
{
    static void Main()
    {
        int marks = 82;
        double wide = marks;
        double average = 82.9;
        int whole = (int)average;
        const int PassMark = 50;
        int age = int.Parse("25");
        bool ok = int.TryParse("7x", out int n);

        var city = "Karur";
        String Name = "John";
        marks = 90;

        Console.WriteLine(marks);
        Console.WriteLine(PassMark);
        Console.WriteLine(city);
        Console.WriteLine(Name);
        Console.WriteLine(age);
        Console.WriteLine(whole);

    }
}