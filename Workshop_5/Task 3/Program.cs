using Task_3;

public class Program
{
    public static void Main(string[] args)
    {
        Printer printer = new Printer();
        printer.Print("Hello");
        printer.Print(42);
        printer.Print("Repeat", 3);

        Console.WriteLine();

        NepaliTeacher nepali = new NepaliTeacher { Name = "Ram" };
        EnglishTeacher english = new EnglishTeacher { Name = "Sita" };


        nepali.Teaching();
        nepali.SalaryInfo();


        english.Teaching();
        english.SalaryInfo();
    }
}