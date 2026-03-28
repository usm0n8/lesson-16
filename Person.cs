using System;

namespace Practice;

public class Person
{
    protected int age;
    public void SetAge(int age)
    {
        this.age = age;
    }
    public void Greet()
    {
        System.Console.WriteLine("Hello");
    }
}
