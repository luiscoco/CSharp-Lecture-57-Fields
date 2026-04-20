Console.WriteLine("Water Tank Invariant Demo");
Console.WriteLine("-------------------------");
Console.WriteLine("Teaching concept: class invariants with private fields");
Console.WriteLine();

WaterTank tank = new(200, 80);

Console.WriteLine("Initial state:");
tank.PrintStatus();

Console.WriteLine();
Console.WriteLine("Filling 40 liters...");
tank.Fill(40);
tank.PrintStatus();

Console.WriteLine();
Console.WriteLine("Using 50 liters...");
tank.UseWater(50);
tank.PrintStatus();

Console.WriteLine();
Console.WriteLine("Trying to overfill the tank...");
try
{
    tank.Fill(500);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

Console.WriteLine();
Console.WriteLine("Trying to use too much water...");
try
{
    tank.UseWater(500);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

Console.WriteLine();
Console.WriteLine("Final state:");
tank.PrintStatus();

public class WaterTank
{
    private readonly double _capacityLiters;
    private double _currentLiters;

    public WaterTank(double capacityLiters, double currentLiters)
    {
        if (capacityLiters <= 0)
        {
            throw new ArgumentException("Capacity must be greater than 0.");
        }

        if (currentLiters < 0 || currentLiters > capacityLiters)
        {
            throw new ArgumentException("Current water must stay between 0 and the tank capacity.");
        }

        _capacityLiters = capacityLiters;
        _currentLiters = currentLiters;
    }

    public void Fill(double liters)
    {
        if (liters <= 0)
        {
            throw new ArgumentException("Fill amount must be greater than 0.");
        }

        if (_currentLiters + liters > _capacityLiters)
        {
            throw new InvalidOperationException("The tank cannot hold more than its capacity.");
        }

        _currentLiters += liters;
    }

    public void UseWater(double liters)
    {
        if (liters <= 0)
        {
            throw new ArgumentException("Usage amount must be greater than 0.");
        }

        if (liters > _currentLiters)
        {
            throw new InvalidOperationException("You cannot use more water than the tank currently has.");
        }

        _currentLiters -= liters;
    }

    public void PrintStatus()
    {
        Console.WriteLine($"Capacity: {_capacityLiters} liters");
        Console.WriteLine($"Current Water: {_currentLiters} liters");
    }
}
