namespace Lab3;

public sealed class Hunter
{
    public const int ArrowPrice = 3;
    public string Name { get; }
    public int Health { get; private set; } = 100;
    public int Gold { get; private set; } = 12;
    public int Arrows { get; private set; } = 3;
    public int Loot { get; private set; }
    public bool CanContinue => Health > 0 && (Arrows > 0 || Gold >= ArrowPrice);

    public Hunter(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        Name = name;
    }

    public string Hunt(Random random)
    {
        if (Health == 0) return "Недостатньо здоров’я.";
        if (Arrows == 0) return "Немає стріл. Спочатку придбайте їх.";

        Arrows--;
        bool success = random.Next(100) < 60;
        int damage = Math.Min(Health, random.Next(5, 16));
        Health -= damage;

        if (!success) return $"Промах. Втрачено {damage} здоров’я.";

        Loot++;
        Gold += 5;
        return $"Успіх! Отримано 1 здобич і 5 золота. Втрачено {damage} здоров’я.";
    }

    public string BuyArrows(int count)
    {
        if (Health == 0) return "Мисливець завершив гру.";
        if (count <= 0) return "Кількість має бути додатною.";
        if (count > Gold / ArrowPrice) return "Недостатньо золота.";

        int cost = count * ArrowPrice;
        Gold -= cost;
        Arrows += count;
        return $"Придбано стріл: {count}. Витрачено золота: {cost}.";
    }

    public override string ToString() =>
        $"{Name} | Здоров’я: {Health} | Золото: {Gold} | Стріли: {Arrows} | Здобич: {Loot}";
}
