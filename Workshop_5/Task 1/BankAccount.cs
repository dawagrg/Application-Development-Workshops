namespace Task_1;

public class BankAccount
{
    private double accountNumber;
    private double balance;

    public BankAccount(double accountNumber, double balance)
    {
        this.accountNumber = accountNumber;
        Balance = balance;
    }

    public double AccountNumber
    {
        get
        {
            return accountNumber;
        }
    }

    public double Balance
    {
        get
        {
            return balance;
        }
        private set
        {
            if (value > 0)
            {
                balance = value;
            }
            else
            {
                Console.WriteLine("Balance must be greater than 0.");
            }
        }
    }

    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            Balance = balance + amount;
            Console.WriteLine("Deposit successful!");
        }
        else
        {
            Console.WriteLine("Deposit amount must be greater than 0.");
        }
    }
    
    public void Withdraw(double amount)
    {
        if (amount > 0 && amount < balance)
        {
            Balance = balance - amount;
            Console.WriteLine("Withdrawal successful!");
        }
        else
        {
            Console.WriteLine("Invalid withdrawal amount or insufficient balance.");
        }
    }
}
        