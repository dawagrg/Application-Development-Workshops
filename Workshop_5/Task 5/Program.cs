using Task_5;

public class Program
{
    public static void Main()
    {
        ElectronicsStore store = new ElectronicsStore();


        Laptop laptop = new Laptop("Acer", 150000);
        Smartphone phone = new Smartphone("Apple", 100000);


        store.AddDevice(laptop);
        store.AddDevice(phone);


        store.ShowAllDeviceDetails();
    }
}