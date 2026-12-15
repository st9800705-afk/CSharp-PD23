namespace Lab3;

public sealed class Game
{
    private readonly Hunter[] players;

    public Game(Hunter first, Hunter? second = null)
    {
        if (ReferenceEquals(first, second))
            throw new ArgumentException("Потрібні два різні мисливці.");
        players = second is null ? [first] : [first, second];
    }

    public void Run()
    {
        ShowPlayers();
        while (players.Any(player => player.CanContinue))
        {
            foreach (var player in players)
            {
                if (player.CanContinue && !PlayTurn(player))
                {
                    Finish();
                    return;
                }
            }
        }
        Finish();
    }

    private bool PlayTurn(Hunter player)
    {
        while (true)
        {
            Console.WriteLine($"\nХід: {player.Name}");
            Console.WriteLine($"1. Полювання   2. Купити стріли (по {Hunter.ArrowPrice} золота)");
            Console.WriteLine("3. Стан мисливців   0. Завершити гру");
            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    int arrowsBefore = player.Arrows;
                    Console.WriteLine(player.Hunt(Random.Shared));
                    if (player.Arrows == arrowsBefore) break;
                    Console.WriteLine(player);
                    if (!player.CanContinue) Console.WriteLine($"{player.Name} завершив полювання.");
                    return true;
                case "2":
                    Console.Write("Кількість стріл: ");
                    string? input = Console.ReadLine();
                    if (input is null) return false;
                    Console.WriteLine(int.TryParse(input, out int count)
                        ? player.BuyArrows(count)
                        : "Введіть ціле число.");
                    Console.WriteLine(player);
                    break;
                case "3":
                    ShowPlayers();
                    break;
                case "0":
                case null:
                    return false;
                default:
                    Console.WriteLine("Оберіть пункт від 0 до 3.");
                    break;
            }
        }
    }

    private void ShowPlayers()
    {
        foreach (var player in players) Console.WriteLine(player);
    }

    private void Finish()
    {
        Console.WriteLine("\nПідсумки гри");
        ShowPlayers();
        if (players.Length == 1) return;

        var first = players[0];
        var second = players[1];
        if (first.Loot == second.Loot)
            Console.WriteLine("Нічия!");
        else
            Console.WriteLine($"Переможець: {(first.Loot > second.Loot ? first.Name : second.Name)}");
    }
}
