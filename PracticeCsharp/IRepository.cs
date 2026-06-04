public interface IRepository<T>
{
    T? GetById(int id);
    void Add(T item);
    void Update(T item);
    void Delete(int id);
    List<T> GetAll();
}

//////////////////////////////////////////////////////////

public class AccountRepository : IRepository<BankAccount>
{
    private List<BankAccount> _accounts = new();

    void IRepository<BankAccount>.Add(BankAccount item) => _accounts.Add(item);

    void IRepository<BankAccount>.Delete(int id) => _accounts.RemoveAll(a => a.Id == id);
    List<BankAccount> IRepository<BankAccount>.GetAll() => _accounts;

    BankAccount IRepository<BankAccount>.GetById(int id)
    {
        return _accounts.FirstOrDefault(a => a.Id == id)!;
    }

    void IRepository<BankAccount>.Update(BankAccount item)
    {
        var index = _accounts.FindIndex(a => a.Id == item.Id);
        if (index != -1)
        {
            _accounts[index] = item;
        }
    }
}

public class AccountService
{
    private readonly IRepository<BankAccount> _repo;

    public AccountService(IRepository<BankAccount> repo)
    {
        _repo = repo;
    }
    public BankAccount? GetAccount(int id)
    {
        return _repo.GetById(id);
    }
}