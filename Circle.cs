using System;

namespace Practice;

public class Circle : Shape
{
    public double Radius { get; set; }
    public Circle(double rad)
    {
        Radius = rad;
    }
    public override double Area()
    {
        return 3.14 * (Radius * Radius);
    }

    public override double Perimetr()
    {
        return 2 * 3.14 * Radius;
    }
}
