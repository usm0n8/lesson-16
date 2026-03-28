using System;

namespace Practice;

public class Thermostat : IDevice
{
    bool TurnedOn;
    public void TurnOff()
    {
        TurnedOn = false;
        System.Console.WriteLine("Thermostat is turned of");
    }

    public void TurnOn()
    {
        TurnedOn = true;
        System.Console.WriteLine("Thermostat is turned on");
    }
}
