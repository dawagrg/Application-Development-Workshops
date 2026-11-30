using Task_1;

class Program
{
    static void Main(string[] args)
    {
        BankAccount account = new BankAccount(123456789, 5000);
        Console.WriteLine("Account Number: " + account.AccountNumber);
        
        account.Deposit(5000);
        account.Withdraw(3000);
        Console.WriteLine("Remaining Balance: " + account.Balance);
    }
}