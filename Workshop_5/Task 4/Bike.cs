namespace Task_4;

public class Bike : Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("Bike engine start");
    }
    
    public override void StopEngine()
    {
        Console.WriteLine("Bike engine stop");
    }
}