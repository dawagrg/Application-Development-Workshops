namespace Task_2;

public class Car : Vehicle
{
    private int seats;

    public int Seats
    {
        get
        {
            return seats;
        }
        set
        {
            seats = value;
        }
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Seats: " + Seats);
    }
}