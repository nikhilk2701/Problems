public class BankAccount
{
    public int Id { get; set; }
    private decimal _balance { get; set; }

    public decimal Balance
    {
        get { return _balance; }
    }

    public BankAccount(decimal initialBalance)
    {
        if (initialBalance < 0)
        {
            throw new ArgumentException("Initial balance can't be negative.");
        }
        _balance = initialBalance;
    }

    public decimal Withdraw(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException("Amount to withdraw can't be negative.");
        }
        if (amount > _balance)
        {
            throw new InvalidOperationException("Insufficient funds.");
        }
        _balance -= amount;
        return _balance;
    }

    public decimal Deposit(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentOutOfRangeException("Amount to deposit can't be negative.");
        }
        _balance += amount;
        return _balance;
    }


}


public class Robot
{
    public virtual void work()
    {
        Console.WriteLine("Robot is working.");
    }
}

public class CleaningRobot : Robot
{
    public override void work()
    {
        base.work();
        Console.WriteLine("Cleaning robot is cleaning.");
    }
}

public abstract class Machine
{
    public string Brand { get; set; }

    public void PowerOn() => Console.WriteLine("Machine is powering on.");

    public abstract void PerformTask();
}

public class WashingMachine : Machine
{
    public override void PerformTask()
    {
        Console.WriteLine("Washing machine is washing clothes.");
    }
}

public interface Iautomated
{
    void ScheduleTask(string task);
}

public class smartDrill : Machine, Iautomated
{

    public override void PerformTask()
    {
        throw new NotImplementedException();
    }

    public void ScheduleTask(string task)
    {
        throw new NotImplementedException();
    }
}

