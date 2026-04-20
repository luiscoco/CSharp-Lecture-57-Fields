Console.WriteLine("FieldDesignDemo4");
Console.WriteLine("----------------");

Employee employee = new("Nora Patel", 42000m);

Console.WriteLine("Employee created:");
employee.PrintDetails();

Console.WriteLine();
Console.WriteLine("Changing allowed state:");
employee.ChangeName("Nora Singh");
employee.IncreaseSalary(3500m);
employee.PrintDetails();

public class Employee
{
    // Readonly fields are assigned once in the constructor.
    // They represent identity or creation data that should never change later.
    private readonly Guid _id;
    private readonly DateTime _createdAt;

    // Normal private fields can change through methods when needed.
    private string _name;
    private decimal _salary;

    public Employee(string name, decimal salary)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required.");
        }

        if (salary < 0)
        {
            throw new ArgumentException("Salary cannot be negative.");
        }

        _id = Guid.NewGuid();
        _createdAt = DateTime.Now;
        _name = name;
        _salary = salary;
    }

    public void ChangeName(string newName)
    {
        if (string.IsNullOrWhiteSpace(newName))
        {
            throw new ArgumentException("New name is required.");
        }

        _name = newName;
    }

    public void IncreaseSalary(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Increase amount must be greater than 0.");
        }

        _salary += amount;
    }

    public void PrintDetails()
    {
        Console.WriteLine($"Id: {_id}");
        Console.WriteLine($"Created At: {_createdAt}");
        Console.WriteLine($"Name: {_name}");
        Console.WriteLine($"Salary: {_salary:C}");
    }
}
