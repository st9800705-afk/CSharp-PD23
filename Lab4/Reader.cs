namespace Lab4;

public sealed class Reader
{
    private readonly List<Book> loans = new();
    public int Id { get; }
    public string Name { get; }
    public IReadOnlyList<Book> Books => loans.AsReadOnly();

    internal Reader(int id, string name)
    {
        Id = id;
        Name = name;
    }

    internal void Borrow(Book book) => loans.Add(book);
    internal void Return(Book book) => loans.Remove(book);
    public override string ToString() => $"№{Id} {Name}";
}
