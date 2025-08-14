
class BankAccount
{
    // Create a BankAccount class (remember, this should be in a separate file to Program.cs) which includes the following properties:
    // FirstName, LastName, DateOfBirth, AccountNumber and Balance (use a decimal)

    private AccountHolder _accountHolder;
    private decimal _balance;

    public BankAccount(AccountHolder accountHolder)
    {
        // Balance should start at zero (you could set this in the constructor: Balance = 0; instead of assigning a value passed in as an argument).
        _balance = 0;
        _accountHolder = accountHolder;  // Amend your BankAccount class so that it now has a property of AccountHolder

    }

    // Getters
    public decimal getBalance()
    {
        return _balance;
    }

    // Create a method called Deposit() that takes in an amount and updates the Balance.
    public void Deposit(decimal amount)
    {
        if (amount < 0) // Add an if statement to Deposit() to check whether the amount is a positive number
        {
            return;
        }
        _balance += amount;
    }

    // Create a method called Withdraw() that takes in an amount and update the Balance.
    public void Withdraw(decimal amount)
    {
        if (amount < 0)     // Add an if statement to Withdrawal() to check whether the amount is a positive number 
        {
            return;         // End func execution as check failed
        }

        var newBalance = _balance -= amount; // Calculate new balance

        if (newBalance < 0) // and only allow a Withdrawal if there are sufficient funds in the account.
        {
            return;         // End func execution as check failed
        }

        // newBalance must be over or equal to 0, therefore withdrawal allowed
        _balance = newBalance;
    }

    // Create a PayInterest() method that adds interest to the balance (e.g. 5%).
    // EXAMPLE PARAM: 0.05 = 5% interest to be added to balance
    public void PayInterest(decimal interestPercentage)
    {
        var interest = _balance * interestPercentage;
        _balance += interest;
    }

}