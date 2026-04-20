Console.WriteLine("FieldDesignDemo2");
Console.WriteLine("----------------");

BankAccount account = new("Daniel", 250m);

Console.WriteLine("Starting account state:");
Console.WriteLine(account.GetAccountInfo());
Console.WriteLine();

Console.WriteLine("Valid deposit:");
account.Deposit(125m);
Console.WriteLine(account.GetAccountInfo());
Console.WriteLine();

Console.WriteLine("Valid withdrawal:");
account.Withdraw(75m);
Console.WriteLine(account.GetAccountInfo());
Console.WriteLine();

Console.WriteLine("Invalid withdrawal:");
try
{
    account.Withdraw(1000m);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

Console.WriteLine();
Console.WriteLine("Invalid deposit:");
try
{
    account.Deposit(-20m);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

Console.WriteLine();
Console.WriteLine("Final balance:");
Console.WriteLine($"{account.GetBalance():C}");

public class BankAccount
{
    private string _ownerName;
    private decimal _balance;

    public BankAccount(string ownerName, decimal initialBalance)
    {
        if (string.IsNullOrWhiteSpace(ownerName))
        {
            throw new ArgumentException("Owner name is required.");
        }

        if (initialBalance < 0)
        {
            throw new ArgumentException("Initial balance cannot be negative.");
        }

        _ownerName = ownerName;
        _balance = initialBalance;
    }

    public void Deposit(decimal amount)
    {
        // The field stores the balance, but this method protects it.
        if (amount <= 0)
        {
            throw new ArgumentException("Deposit amount must be greater than 0.");
        }

        _balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        // Only this method is allowed to reduce the balance.
        if (amount <= 0)
        {
            throw new ArgumentException("Withdrawal amount must be greater than 0.");
        }

        if (amount > _balance)
        {
            throw new InvalidOperationException("You cannot withdraw more than the current balance.");
        }

        _balance -= amount;
    }

    public decimal GetBalance()
    {
        return _balance;
    }

    public string GetAccountInfo()
    {
        return $"Owner: {_ownerName} | Balance: {_balance:C}";
    }
}
