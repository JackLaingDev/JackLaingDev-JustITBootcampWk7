
// Create another class called AccountHolder. 
// Extract out the relevant properties from BankAccount (firstName etc) add them to your new class.
class AccountHolder
{
    public string _firstName;
    public string _lastName;
    public string _dateOfBirth;

    public AccountHolder(string firstName, string lastName, string dateOfBirth)
    {
        
        _firstName = firstName;
        _lastName = lastName;
        _dateOfBirth = dateOfBirth;
    }
}