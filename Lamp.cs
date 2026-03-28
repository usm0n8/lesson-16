using System;

namespace Practice;

public class Lamp : IDevice
{
    bool TurnedOn;
    public void TurnOff()
    {
        TurnedOn = false;
        System.Console.WriteLine("Lamp is turned of");
    }

    public void TurnOn()
    {
        TurnedOn = true;
        System.Console.WriteLine("Lamp is turned on");
    }
}
