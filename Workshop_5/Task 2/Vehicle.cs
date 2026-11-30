public class Vehicle
{
    private string brand = "";
    private int speed;


    public string Brand
    {
        get
        {
            return brand;
        }
        set
        {
            brand = value;
        }
    }


    public int Speed
    {
        get
        { 
            return speed;
        }
        set
        {
            speed = value;
        }
    }


    public void Start()
    {
        Console.WriteLine(Brand + " has started.");
    }


    public void Stop()
    {
        Console.WriteLine(Brand + " has stopped.");
    }


    public virtual void DisplayInfo()
    {
        Console.WriteLine("Brand: " + Brand + ", Speed: " + Speed + " km/h");
    }
}