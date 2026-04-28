using System;
abstract class Shape
{
    public abstract double Area();
    public abstract double Perimeter();
}
class Circle : Shape
{
    private double radius;
    public double Radius
    {
        get { return radius; }
        set { radius = value; }
    }
    public Circle (double radius)
    {
        this.radius = radius;
    }
    public override double Area()
    {
       double area = Math.PI * radius * radius;
        Console.WriteLine($"Area of Circle: {area}");
        return area;
    }
    public override double Perimeter()
    {
        double perimeter = 2 * Math.PI * radius;
        Console.WriteLine($"Perimeter of Circle: {perimeter}");
        return perimeter;
    }
}
class Rectangle : Shape
{
    private double length;
    public double Length

    {
        get { return length; }
        set { length = value; }
    }
    private double width;
    public double Width
    {
        get { return width; }
        set { width = value; }
    }
    public Rectangle(double length,double width)
    {
        this.length = length;
        this.width = width;
    }
    public override double Area()
    {
        double area = length * width;
        Console.WriteLine($"Area of Rectangle : {area} ");
        return area;
    }
    public override double Perimeter()
    {
        double perimeter = 2 * (length + width);
        Console.WriteLine($"Perimeter of Rectangle: {perimeter}");
        return perimeter;
    }
}
class Calculation
{
    static void Main()
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine("---Circle---");
        Console.ForegroundColor = ConsoleColor.Red;
        Console.Write("Enter the radius of the circle: ");
        double enterradius=double.Parse(Console.ReadLine());
        Circle circle = new Circle(enterradius);
        circle.Area();
        circle.Perimeter();
        Console.ForegroundColor = ConsoleColor.Magenta;
        Console.WriteLine("---Rectangle---");
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.Write("Enter the length of the rectangle: ");
        double enterlength = double.Parse(Console.ReadLine());
        Console.Write("Enter the width of the rectangle: ");
        double enterwidth = double.Parse(Console.ReadLine());
        Rectangle rectangle = new Rectangle(enterlength, enterwidth);
        rectangle.Area();
        rectangle.Perimeter();
        Console.ResetColor();
    }
}