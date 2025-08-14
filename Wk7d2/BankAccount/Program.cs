namespace BankAccount;

public class BankAccount2
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string DateOfBirth { get; set; } //could be DateTime
    public int AccountNumber { get; set; }
    public decimal Balance { get; private set; }

    public BankAccount2(string firstName, string lastName, string dateOfBirth, int accountNumber)
    {
        FirstName = firstName;
        LastName = lastName;
        DateOfBirth = dateOfBirth;
        AccountNumber = accountNumber;
        Balance = 0;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            Balance += amount;
        }
    }

    public void Withdrawal(decimal amount)
    {
        if (amount > 0 && amount <= Balance)
        {
            Balance -= amount;
        }
    }

    public void PayInterest(decimal interestRate)
    {
        Balance += Balance * interestRate;
    }

}