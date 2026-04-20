Console.WriteLine("FieldDesignDemo10");
Console.WriteLine("-----------------");

Console.WriteLine("1. BadUser with public fields");
BadUser badUser = new();
badUser.Name = "";
badUser.Email = "not-an-email";
badUser.LoginCount = -3;
badUser.CreatedAt = DateTime.MinValue;

Console.WriteLine($"Name: '{badUser.Name}'");
Console.WriteLine($"Email: {badUser.Email}");
Console.WriteLine($"Login Count: {badUser.LoginCount}");
Console.WriteLine($"Created At: {badUser.CreatedAt}");

Console.WriteLine();
Console.WriteLine("2. BetterUser with private fields and validation");
BetterUser betterUser = new("Ava Lopez", "ava@example.com");
betterUser.RecordLogin();
betterUser.RecordLogin();
Console.WriteLine(betterUser.GetSummary());

Console.WriteLine();
Console.WriteLine("3. StrongUser with readonly identity field");
StrongUser strongUser = new("Noah Kim", "noah@example.com");
strongUser.RecordLogin();
strongUser.ChangeEmail("noah.kim@example.com");
strongUser.PrintInfo();

Console.WriteLine();
Console.WriteLine("Why public fields are risky");
Console.WriteLine("Anyone can change them directly and store invalid values.");

Console.WriteLine();
Console.WriteLine("Why private fields are safer");
Console.WriteLine("The class can validate data before it changes the object state.");

Console.WriteLine();
Console.WriteLine("Why readonly fields are useful");
Console.WriteLine("They protect identity data that should never change after construction.");

public class BadUser
{
    public string Name = string.Empty;
    public string Email = string.Empty;
    public int LoginCount;
    public DateTime CreatedAt;
}

public class BetterUser
{
    private string _name;
    private string _email;
    private int _loginCount;
    private DateTime _createdAt;

    public BetterUser(string name, string email)
    {
        ValidateName(name);
        ValidateEmail(email);

        _name = name;
        _email = email;
        _loginCount = 0;
        _createdAt = DateTime.Now;
    }

    public void RecordLogin()
    {
        _loginCount++;
    }

    public string GetSummary()
    {
        return $"Name: {_name} | Email: {_email} | Login Count: {_loginCount} | Created At: {_createdAt}";
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required.");
        }
    }

    private static void ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            throw new ArgumentException("A valid email is required.");
        }
    }
}

public class StrongUser
{
    private readonly Guid _id;
    private readonly DateTime _createdAt;
    private string _name;
    private string _email;
    private int _loginCount;

    public StrongUser(string name, string email)
    {
        ValidateName(name);
        ValidateEmail(email);

        _id = Guid.NewGuid();
        _createdAt = DateTime.Now;
        _name = name;
        _email = email;
        _loginCount = 0;
    }

    public void ChangeEmail(string newEmail)
    {
        ValidateEmail(newEmail);
        _email = newEmail;
    }

    public void Rename(string newName)
    {
        ValidateName(newName);
        _name = newName;
    }

    public void RecordLogin()
    {
        _loginCount++;
    }

    public void PrintInfo()
    {
        Console.WriteLine($"Id: {_id}");
        Console.WriteLine($"Created At: {_createdAt}");
        Console.WriteLine($"Name: {_name}");
        Console.WriteLine($"Email: {_email}");
        Console.WriteLine($"Login Count: {_loginCount}");
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Name is required.");
        }
    }

    private static void ValidateEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
        {
            throw new ArgumentException("A valid email is required.");
        }
    }
}
