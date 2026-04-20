Console.WriteLine("FieldDesignChallenge");
Console.WriteLine("--------------------");
Console.WriteLine("This project is a student exercise.");
Console.WriteLine("Read the TODO comments in Program.cs and complete the Wallet class.");

public class Wallet
{
    // TODO: Decide if this field should be readonly after construction.
    private string _ownerName;

    // TODO: This field stores changing state. Should it be readonly?
    private decimal _balance;

    public Wallet(string ownerName, decimal startingBalance)
    {
        // TODO: Validate ownerName.
        // TODO: Validate startingBalance so the wallet never starts invalid.
        _ownerName = ownerName;
        _balance = startingBalance;
    }

    public void AddMoney(decimal amount)
    {
        // TODO: Reject zero or negative amounts.
        // TODO: Add the amount to _balance only when valid.
    }

    public void SpendMoney(decimal amount)
    {
        // TODO: Reject zero or negative amounts.
        // TODO: Prevent spending more than the wallet currently has.
        // TODO: Subtract the amount from _balance only when valid.
    }

    public void PrintWalletInfo()
    {
        Console.WriteLine($"Owner: {_ownerName}");
        Console.WriteLine($"Balance: {_balance:C}");
    }
}
