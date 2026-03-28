using System;

namespace Practice;

public class Student : Person
{
    public void Study()
    {
        System.Console.WriteLine("I'm studying");
    }
    public void ShowAge()
    {
        System.Console.WriteLine($"I'm {age} years old");
    }
}
