namespace Task_4;

public class Car : Vehicle
{
    public override void StartEngine()
    {
        Console.WriteLine("Car engine start");
    }
    
    public override void StopEngine()
    {
        Console.WriteLine("Car engine stop");
    }
}