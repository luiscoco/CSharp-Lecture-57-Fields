Console.WriteLine("FieldDesignDemo7");
Console.WriteLine("----------------");

Rectangle rectangle = new(5, 3);

Console.WriteLine("Valid rectangle created:");
rectangle.PrintInfo();
Console.WriteLine($"Area: {rectangle.GetArea()}");
Console.WriteLine($"Perimeter: {rectangle.GetPerimeter()}");

Console.WriteLine();
Console.WriteLine("Trying an invalid resize:");
try
{
    rectangle.Resize(-2, 10);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

Console.WriteLine();
Console.WriteLine("The object is still valid after the failed resize:");
rectangle.PrintInfo();

public class Rectangle
{
    // An invariant is a rule that must always stay true for the object.
    // In this class, width and height must always be greater than 0.
    private double _width;
    private double _height;

    public Rectangle(double width, double height)
    {
        ValidateSize(width, height);
        _width = width;
        _height = height;
    }

    public void Resize(double newWidth, double newHeight)
    {
        // We validate first, so the object does not enter an invalid state.
        ValidateSize(newWidth, newHeight);
        _width = newWidth;
        _height = newHeight;
    }

    public double GetArea()
    {
        return _width * _height;
    }

    public double GetPerimeter()
    {
        return 2 * (_width + _height);
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Width: {_width}");
        Console.WriteLine($"Height: {_height}");
    }

    private static void ValidateSize(double width, double height)
    {
        if (width <= 0 || height <= 0)
        {
            throw new ArgumentException("Width and height must both be greater than 0.");
        }
    }
}
