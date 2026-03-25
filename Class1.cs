using System;

class Person
{
    public string Name;

    public override string ToString()
    {
        return "Person Name: " + Name;
    }
}

class Program
{
    static void Main()
    {
        Person p = new Person();
        p.Name = "An";

        Console.WriteLine(p.ToString());
    }
}