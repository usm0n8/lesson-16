using System;

namespace Practice;

public class Lock1 : IDevice
{
    bool TurnedOn;
    public void TurnOff()
    {
        TurnedOn = false;
        System.Console.WriteLine("Opened");
    }

    public void TurnOn()
    {
        TurnedOn = true;
        System.Console.WriteLine("Locked");
    }
}
