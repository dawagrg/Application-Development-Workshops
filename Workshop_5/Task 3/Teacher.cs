namespace Task_3;

public class Teacher
{
    public string Name { get; set; } = "";


    public virtual void Teaching()
    {
        Console.WriteLine("Teacher teaches in English.");
    }
    
    public void SalaryInfo()
    {
        Console.WriteLine($"{Name} receives a monthly salary.");
    }
}