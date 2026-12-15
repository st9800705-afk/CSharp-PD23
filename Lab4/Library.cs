namespace Lab4;

public sealed class Library
{
    private readonly Dictionary<int, Book> books = new();
    private readonly Dictionary<int, Reader> readers = new();

    public bool AddBook(Book book)
    {
        if (book.Id <= 0 || string.IsNullOrWhiteSpace(book.Title) || string.IsNullOrWhiteSpace(book.Author))
            return Error("Некоректні дані книги.");
        if (!books.TryAdd(book.Id, book)) return Error("Номер книги вже існує.");
        Console.WriteLine($"Додано книгу {book}.");
        return true;
    }

    public bool AddReader(int id, string name)
    {
        if (id <= 0 || string.IsNullOrWhiteSpace(name)) return Error("Некоректні дані читача.");
        if (!readers.TryAdd(id, new Reader(id, name))) return Error("Номер читача вже існує.");
        Console.WriteLine($"Зареєстровано читача {readers[id]}.");
        return true;
    }

    private Reader? Holder(Book book) => readers.Values.FirstOrDefault(r => r.Books.Contains(book));
    public bool IsAvailable(int id) => books.TryGetValue(id, out var book) && Holder(book) is null;

    public bool Lend(int bookId, int readerId)
    {
        if (!books.TryGetValue(bookId, out var book)) return Error("Книги немає в каталозі.");
        if (!readers.TryGetValue(readerId, out var reader)) return Error("Читача не знайдено.");
        if (!IsAvailable(bookId)) return Error($"Книгу «{book.Title}» уже видано.");
        reader.Borrow(book);
        Console.WriteLine($"Видано «{book.Title}». Читач: {reader.Name}.");
        return true;
    }

    public bool Return(int bookId, int readerId)
    {
        if (!books.TryGetValue(bookId, out var book)) return Error("Книги немає в каталозі.");
        if (!readers.TryGetValue(readerId, out var reader)) return Error("Читача не знайдено.");
        if (Holder(book) != reader) return Error($"{reader.Name} не має книги «{book.Title}».");
        reader.Return(book);
        Console.WriteLine($"Повернено «{book.Title}». Читач: {reader.Name}.");
        return true;
    }

    public void ShowReaders()
    {
        Console.WriteLine("\nЧитачі та їхні книги");
        foreach (var reader in readers.Values)
        {
            string titles = string.Join(", ", reader.Books.Select(b => b.Title));
            Console.WriteLine($"{reader}: {(reader.Books.Count == 0 ? "немає книг" : titles)}");
        }
    }

    public void ShowBooks(bool? available = null)
    {
        Console.WriteLine(available switch { true => "\nДоступні книги", false => "\nВидані книги", null => "\nКаталог" });
        int count = 0;
        foreach (var book in books.Values)
        {
            var reader = Holder(book);
            if (available.HasValue && available.Value != (reader is null)) continue;
            Console.WriteLine($"{book} — {reader?.Name ?? "доступна"}");
            count++;
        }
        if (count == 0) Console.WriteLine("Список порожній.");
    }

    private static bool Error(string text)
    {
        Console.WriteLine($"Помилка: {text}");
        return false;
    }
}
