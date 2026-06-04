using InterviewBankApp;

class Program
{
    static void Main()
    {
        var account1 = new BankAccount("10001", AccountType.Saving, 8000);
        var account2 = new BankAccount("10002", AccountType.Current, 1000);

        account1.Deposit(200);
        account2.Withdraw(3000);
        account1.Withdraw(8000);
        account2.Withdraw(200);
        account1.Transfer(account2, 2000);
        Console.WriteLine($"Account 1 Info: {account1.Balance} {account1.Number} {account1.AccountType}");
        Console.WriteLine($"Account 2 Info: {account2.Balance} {account2.Number}");

    }
}