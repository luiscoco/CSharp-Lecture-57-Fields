Console.WriteLine("FieldDesignDemo5");
Console.WriteLine("----------------");

TemperatureSensor sensor = new();

Console.WriteLine("Starting value:");
Console.WriteLine($"{sensor.GetTemperature():F2} C");
Console.WriteLine($"{sensor.GetTemperatureInFahrenheit():F2} F");

Console.WriteLine();
Console.WriteLine("Setting a valid temperature:");
sensor.SetTemperature(21.5);
Console.WriteLine($"{sensor.GetTemperature():F2} C");
Console.WriteLine($"{sensor.GetTemperatureInFahrenheit():F2} F");

Console.WriteLine();
Console.WriteLine("Trying an invalid temperature:");
try
{
    sensor.SetTemperature(-300);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

Console.WriteLine();
Console.WriteLine("Final stored value:");
Console.WriteLine($"{sensor.GetTemperature():F2} C");

public class TemperatureSensor
{
    // _celsius is the internal backing field that stores the real temperature value.
    // Other code should not change this field directly.
    private double _celsius;

    public TemperatureSensor()
    {
        _celsius = 0;
    }

    public void SetTemperature(double value)
    {
        if (value < -273.15)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "Temperature cannot go below absolute zero (-273.15 C).");
        }

        _celsius = value;
    }

    public double GetTemperature()
    {
        return _celsius;
    }

    public double GetTemperatureInFahrenheit()
    {
        return (_celsius * 9 / 5) + 32;
    }
}
