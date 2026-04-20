Console.WriteLine("FieldDesignDemo6");
Console.WriteLine("----------------");
Console.WriteLine("BAD DESIGN");
Console.WriteLine();

CarBad badCar = new();
badCar.Brand = "";
badCar.Model = "   ";
badCar.Fuel = -8;

Console.WriteLine("Invalid values were assigned directly:");
Console.WriteLine($"Brand: '{badCar.Brand}'");
Console.WriteLine($"Model: '{badCar.Model}'");
Console.WriteLine($"Fuel: {badCar.Fuel}");

Console.WriteLine();
Console.WriteLine("CLEAN DESIGN");
Console.WriteLine();

Car car = new("Toyota", "Yaris", 18);
car.PrintStatus();

Console.WriteLine();
Console.WriteLine("Driving 50 km...");
car.Drive(50);
car.PrintStatus();

Console.WriteLine();
Console.WriteLine("Refueling 10 liters...");
car.Refuel(10);
car.PrintStatus();

Console.WriteLine();
Console.WriteLine("LESSON LEARNED");
Console.WriteLine("Public fields make it easy to break an object.");
Console.WriteLine("Private fields let the class validate data before changing state.");
Console.WriteLine("Methods such as Drive and Refuel protect the object from bad values.");

public class CarBad
{
    public string Brand = string.Empty;
    public string Model = string.Empty;
    public double Fuel;
}

public class Car
{
    private string _brand;
    private string _model;
    private double _fuel;

    public Car(string brand, string model, double fuel)
    {
        if (string.IsNullOrWhiteSpace(brand))
        {
            throw new ArgumentException("Brand is required.");
        }

        if (string.IsNullOrWhiteSpace(model))
        {
            throw new ArgumentException("Model is required.");
        }

        if (fuel < 0)
        {
            throw new ArgumentException("Fuel cannot be negative.");
        }

        _brand = brand;
        _model = model;
        _fuel = fuel;
    }

    public void Drive(double km)
    {
        if (km <= 0)
        {
            throw new ArgumentException("Distance must be greater than 0.");
        }

        double fuelNeeded = km * 0.08;

        if (fuelNeeded > _fuel)
        {
            throw new InvalidOperationException("Not enough fuel for that drive.");
        }

        _fuel -= fuelNeeded;
    }

    public void Refuel(double liters)
    {
        if (liters <= 0)
        {
            throw new ArgumentException("Refuel amount must be greater than 0.");
        }

        _fuel += liters;
    }

    public void PrintStatus()
    {
        Console.WriteLine($"Brand: {_brand}");
        Console.WriteLine($"Model: {_model}");
        Console.WriteLine($"Fuel: {_fuel:F2} liters");
    }
}
