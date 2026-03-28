using System;

namespace Practice;

public class Rectangle : Shape
{
    public double Side1 { get; set; }
    public double Side2 { get; set; }
    public Rectangle(double s1, double s2)
    {
        Side1 = s1;
        Side2 = s2;
    }
    public override double Area()
    {
        return Side1 * Side2;
    }

    public override double Perimetr()
    {
        return 2 * (Side1 + Side2);
    }
}
