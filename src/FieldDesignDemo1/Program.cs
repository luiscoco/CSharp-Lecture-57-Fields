Console.WriteLine("FieldDesignDemo1");
Console.WriteLine("----------------");
Console.WriteLine("BAD EXAMPLE: public fields");
Console.WriteLine();

// Public fields are risky because any code can change them directly.
// That means invalid data can be stored inside the object.
PersonBad badPerson = new();
badPerson.Name = "   ";
badPerson.Age = -4;

Console.WriteLine("The object accepts invalid values:");
Console.WriteLine($"Name: '{badPerson.Name}'");
Console.WriteLine($"Age: {badPerson.Age}");

Console.WriteLine();
Console.WriteLine("GOOD EXAMPLE: private fields + constructor validation");
Console.WriteLine();

Person goodPerson = new("Ava", 20);

Console.WriteLine("Before birthday:");
Console.WriteLine(goodPerson.GetSummary());

goodPerson.HaveBirthday();

Console.WriteLine();
Console.WriteLine("After birthday:");
Console.WriteLine(goodPerson.GetSummary());

public class PersonBad
{
    // These public fields can be changed by anyone at any time.
    public string Name = string.Empty;
    public int Age;
}

public class Person
{
    private string _name;
    private int _age;

    public Person(string name, int age)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name cannot be empty.");
        }

        if (age < 0)
        {
            throw new ArgumentException("Age cannot be negative.");
        }

        _name = name;
        _age = age;
    }

    public string GetSummary()
    {
        return $"{_name} is {_age} years old.";
    }

    public void HaveBirthday()
    {
        _age++;
    }
}
