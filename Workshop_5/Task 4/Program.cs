using Task_4;

public class Program
{
    static void Main(String[] args)
    {
        Car car = new Car();
        Bike bike = new Bike();

        car.Display();
        car.StartEngine();
        car.StopEngine();
        
        Console.WriteLine();
        
        bike.Display();
        bike.StartEngine();
        bike.StopEngine();
    }
}