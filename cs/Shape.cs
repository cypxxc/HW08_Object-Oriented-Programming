abstract class Shape
{
    public string Name { get; set; }

    public Shape(string name)
    {
        this.Name = name;
    }

    public virtual double Area()
    {
        return 0;
    }

    public virtual void ShapeInfo()
    {
        System.Console.WriteLine($"Shape: {Name}, Area: {Area():n2}");
    }
}

class Circle : Shape
{
    public double Radius { get; set; }

    public Circle(string name, double Radius) : base(name)
    {
        this.Radius = Radius;
    }

    public override double Area()
    {
        return Math.PI * Math.Pow(Radius, 2);
    }

    public override void ShapeInfo()
    {
        System.Console.WriteLine($"Shape: {Name}, Radius: {Radius}, Area: {Area():n2}");
    }
}

class Cylinder : Circle
{
    public double Length { get; set; }

    public Cylinder(string name, double radius, double length) : base(name, radius)
    {
        this.Length = length;
    }

    public double Volume()
    {
        return Area() * Length;
    }

    public override void ShapeInfo()
    {
        System.Console.WriteLine($"shape {Name}, radius: {Radius}, length: {Length}, volume: {Volume():n2}");
    }
}
class Rectangle : Shape
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(string name, double Width, double Height) : base(name)
    {
        this.Width = Width;
        this.Height = Height;
    }

    public override double Area()
    {
        return Width * Height;
    }

    public override void ShapeInfo()
    {
        System.Console.WriteLine($"Shape: {Name}, Width: {Width}, Height: {Height}, Area: {Area():n2}");
    }
}


class Polygon : Rectangle
{
    public int N { get; set; }

    public Polygon(string name, double Width, double Height, int N) : base(name, Width, Height)
    {
        this.N = N;
    }

    public double Volume()
    {
        return Area() * N * 0.5;
    }

    public override void ShapeInfo()
    {
        System.Console.WriteLine($"shape {Name}, width: {Width}, height: {Height}, n: {N}, volume: {Volume():n2}");
    }
}