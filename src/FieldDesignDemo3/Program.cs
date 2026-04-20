Console.WriteLine("FieldDesignDemo3");
Console.WriteLine("----------------");

Console.WriteLine("Creating a valid product:");
Product notebook = new("Notebook", 4.99m, 10);
notebook.DisplayInfo();

Console.WriteLine();
Console.WriteLine("Selling 3 notebooks:");
notebook.Sell(3);
notebook.DisplayInfo();

Console.WriteLine();
Console.WriteLine("Restocking 5 notebooks:");
notebook.Restock(5);
notebook.DisplayInfo();

Console.WriteLine();
Console.WriteLine("Trying invalid products:");

try
{
    Product invalidName = new("", 10m, 5);
}
catch (Exception ex)
{
    Console.WriteLine($"Invalid product 1: {ex.Message}");
}

try
{
    Product invalidPrice = new("Pen", 0m, 5);
}
catch (Exception ex)
{
    Console.WriteLine($"Invalid product 2: {ex.Message}");
}

try
{
    Product invalidStock = new("Marker", 2.50m, -1);
}
catch (Exception ex)
{
    Console.WriteLine($"Invalid product 3: {ex.Message}");
}

public class Product
{
    private string _name;
    private decimal _price;
    private int _stock;

    public Product(string name, decimal price, int stock)
    {
        // Fields should start in a valid state.
        // If we allow invalid values here, the whole object becomes unreliable.
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Product name is required.");
        }

        if (price <= 0)
        {
            throw new ArgumentException("Price must be greater than 0.");
        }

        if (stock < 0)
        {
            throw new ArgumentException("Stock cannot be negative.");
        }

        _name = name;
        _price = price;
        _stock = stock;
    }

    public void Sell(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Sell quantity must be greater than 0.");
        }

        if (quantity > _stock)
        {
            throw new InvalidOperationException("Not enough stock to complete the sale.");
        }

        _stock -= quantity;
    }

    public void Restock(int quantity)
    {
        if (quantity <= 0)
        {
            throw new ArgumentException("Restock quantity must be greater than 0.");
        }

        _stock += quantity;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Name: {_name}");
        Console.WriteLine($"Price: {_price:C}");
        Console.WriteLine($"Stock: {_stock}");
    }
}
