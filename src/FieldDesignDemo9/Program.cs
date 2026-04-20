Console.WriteLine("FieldDesignDemo9");
Console.WriteLine("----------------");

// Fields should always describe a valid reservation.
Reservation reservation = new("Elena Cruz", 204, 3);

Console.WriteLine("Initial reservation:");
reservation.PrintReservation();
Console.WriteLine($"Total cost at $120 per night: {reservation.GetTotalCost(120m):C}");

Console.WriteLine();
Console.WriteLine("Extending stay by 2 nights...");
reservation.ExtendStay(2);
reservation.PrintReservation();
Console.WriteLine($"Updated total cost at $120 per night: {reservation.GetTotalCost(120m):C}");

Console.WriteLine();
Console.WriteLine("Cancelling reservation...");
reservation.Cancel();
reservation.PrintReservation();

Console.WriteLine();
Console.WriteLine("Trying to extend a cancelled reservation...");
try
{
    reservation.ExtendStay(1);
}
catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}

public class Reservation
{
    private string _guestName;
    private int _roomNumber;
    private int _nights;
    private bool _isCancelled;

    public Reservation(string guestName, int roomNumber, int nights)
    {
        if (string.IsNullOrWhiteSpace(guestName))
        {
            throw new ArgumentException("Guest name is required.");
        }

        if (roomNumber <= 0)
        {
            throw new ArgumentException("Room number must be greater than 0.");
        }

        if (nights <= 0)
        {
            throw new ArgumentException("Nights must be greater than 0.");
        }

        _guestName = guestName;
        _roomNumber = roomNumber;
        _nights = nights;
        _isCancelled = false;
    }

    public void Cancel()
    {
        _isCancelled = true;
    }

    public void ExtendStay(int extraNights)
    {
        if (_isCancelled)
        {
            throw new InvalidOperationException("A cancelled reservation cannot be extended.");
        }

        if (extraNights <= 0)
        {
            throw new ArgumentException("Extra nights must be greater than 0.");
        }

        _nights += extraNights;
    }

    public decimal GetTotalCost(decimal pricePerNight)
    {
        if (pricePerNight <= 0)
        {
            throw new ArgumentException("Price per night must be greater than 0.");
        }

        return _nights * pricePerNight;
    }

    public void PrintReservation()
    {
        Console.WriteLine($"Guest: {_guestName}");
        Console.WriteLine($"Room Number: {_roomNumber}");
        Console.WriteLine($"Nights: {_nights}");
        Console.WriteLine($"Cancelled: {_isCancelled}");
    }
}
