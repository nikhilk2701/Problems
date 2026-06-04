using System.Net.Http.Headers;

namespace InterviewBankApp
{
    public enum AccountType
    {
        Saving,
        Current
    }

    public class BankAccount
    {
        public string Number { get; set; }
        public AccountType AccountType { get; set; }
        public decimal Balance { get; set; }

        public BankAccount(string number, AccountType accountType, decimal balance)
        {
            Number = number;
            AccountType = accountType;
            Balance = balance;
        }

        public void Withdraw(decimal amountToWithdraw)
        {
            try
            {
                if (Balance < 0)
                {
                    throw new ArgumentNullException("Amount should be greater tha 0");
                }
                decimal minimumBalanceToMaintain = AccountType == AccountType.Saving ? 1000 : 0;
                if (Balance - amountToWithdraw < minimumBalanceToMaintain)
                {
                    throw new InvalidOperationException("Invalid operation");
                }

                Balance -= amountToWithdraw;
            }
            catch(Exception ex)
            {
                Console.WriteLine("Withdrawal failed: " + ex.Message);
            }
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Amount should be greater");
            }
            Balance += amount;
            Console.WriteLine("Deposit successful");
        }

        public void Transfer(BankAccount account, decimal amount)
        {
            if (account == null || amount == 0)
            {
                throw new ArgumentException("Wrong aguments");
            }
            Withdraw(amount);
            account.Deposit(amount);
            Console.WriteLine($"Transfer to {account.Number} successful");
        }
    }
}