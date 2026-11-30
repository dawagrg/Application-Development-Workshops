namespace Task_2;

public class Motorcycle : Vehicle
{
    private int engineCC;
    
    public int EngineCC
    {
        get
        {
            return engineCC;
        }
        set
        {
            engineCC = value;
        }
    }

    public override void DisplayInfo()
    {
        base.DisplayInfo();
        Console.WriteLine($"Engine: " + engineCC + " CC");
    }
}