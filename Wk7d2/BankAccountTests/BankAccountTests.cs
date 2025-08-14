using BankAccount;

namespace BankAccountTests;

public class BankAccountTests
{
    [Fact]
    public void Deposit_ShouldIncreaseBalance()
    {
        // Range
        BankAccount2 account = new BankAccount2("Jack", "Laing", "2025-04-15", 0);

        // Act
        account.Deposit(150);

        // Assert
        Assert.Equal(150, account.Balance);

    }
}