namespace Task_5;

public class ElectronicsStore
{
    private List<ElectronicDevice> devices = new List<ElectronicDevice>();


    public void AddDevice(ElectronicDevice device)
    {
        devices.Add(device);
    }


    public void RemoveDevice(ElectronicDevice device)
    {
        devices.Remove(device);
    }


    public void ShowAllDeviceDetails()
    {
        foreach (ElectronicDevice device in devices)
        {
            device.ShowInfo();


            if (device is Laptop)
            {
                Laptop laptop = (Laptop)device;
                laptop.TurnOnBattery();
            }
            else if (device is Smartphone)
            {
                Smartphone phone = (Smartphone)device;
                phone.EnableCamera();
            }


            Console.WriteLine();
        }
    }
}