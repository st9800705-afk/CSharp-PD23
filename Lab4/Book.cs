namespace Lab4;

public sealed record Book(int Id, string Title, string Author)
{
    public override string ToString() => $"№{Id} «{Title}», {Author}";
}
