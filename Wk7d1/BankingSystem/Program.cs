namespace BankingSystem;

class Program
{
    static void Main(string[] args)
    {
        // Write some code in Main() to check that Deposit() and Withdrawal() and PayInterest() are working as you expect.
        AccountHolder accountHolder = new AccountHolder("Jack", "Laing", "2002-15-04");
        BankAccount account = new BankAccount(accountHolder);

        Console.WriteLine($"Congrats on opening your bank account!");
        Console.WriteLine($"Currently, your balance is: {account.getBalance()}");

        Console.WriteLine($"Lets try depositing 100!");
        account.Deposit(100);
        Console.WriteLine($"Your balance is now: {account.getBalance()}");

        Console.WriteLine($"Lets try withdrawing 25.9!");
        account.Withdraw(25);
        Console.WriteLine($"Your balance is now: {account.getBalance()}");

        Console.WriteLine($"Great, lets try adding 0.05 (5%) interest!");
        account.PayInterest(0.05m);
        Console.WriteLine($"Your balance is now: {account.getBalance()}");
        
    }
}
