class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public bool IsBorrowed { get; set; }
}
class User
{
    public int Id { get; set; }
    public string Name { get; set; }
}

class BorrowRecord
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int BookId { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime? ReturnDate { get; set; }
}
class LibraryService
{
    private List<Book> _books = new List<Book>();
    private List<User> _users = new List<User>();
    private List<BorrowRecord> _records = new List<BorrowRecord>();

    public LibraryService()
    {
        _books.Add(new Book { Id = 1, Title = "C# Basics" });
        _books.Add(new Book { Id = 1, Title = "SQL Basics" });
        _users.Add(new User { Id = 1, Name = "Nikhil" });
    }

    public void BorrowBook(int bookId, int userId)
    {
        int activeBooks = _records.Count(r => r.UserId == userId && r.ReturnDate == null);
        if (activeBooks >= 3)
        {
            Console.WriteLine("Cannot borrow more that 3 books");
            return;
        }
        var book = _books.FirstOrDefault(b => b.Id == bookId);
        if (book == null || book.IsBorrowed)
        {
            return;
        }
        book.IsBorrowed = true;
        _records.Add(new BorrowRecord
        {
            UserId = userId,
            BookId = bookId,
            BorrowDate = DateTime.Now
        });

        return;
    }

}