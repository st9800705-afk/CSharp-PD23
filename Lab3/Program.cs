using System.Text;
using Lab3;

Console.OutputEncoding = Encoding.UTF8;

while (true)
{
    Console.WriteLine("1. Один мисливець   2. Змагання мисливців   0. Вихід");
    string? mode = Console.ReadLine()?.Trim();
    if (mode is null or "0") return;
    if (mode is "1" or "2")
    {
        var first = new Hunter("Артем");
        var second = mode == "2" ? new Hunter("Максим") : null;
        new Game(first, second).Run();
        return;
    }
    Console.WriteLine("Виберіть 1, 2 або 0.");
}
