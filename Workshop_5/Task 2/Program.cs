using Task_2;

public class Program
{
    public static void Main(String[] args)
    {
        Car car = new Car();
        car.Brand = "BMW";
        car.Speed = 220;
        car.Seats = 4;
        
        Motorcycle bike = new Motorcycle();
        bike.Brand = "Yamaha";
        bike.Speed = 220;
        bike.EngineCC = 250;
        
        car.Start();
        car.DisplayInfo();
        car.Stop();

        Console.WriteLine();
        
        bike.Start();
        bike.DisplayInfo();
        bike.Stop();
    }
}