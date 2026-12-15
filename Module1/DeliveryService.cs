namespace Module1;

public sealed class DeliveryService
{
    private readonly Dictionary<string, Transport> fleet = new(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<int, Order> pending = new();
    private readonly Dictionary<int, Delivery> active = new();
    private readonly List<Receipt> history = new();

    public IReadOnlyCollection<Delivery> Active => active.Values;
    public IReadOnlyList<Receipt> History => history.AsReadOnly();

    public bool AddTransport(Transport vehicle)
    {
        if (!fleet.TryAdd(vehicle.Name, vehicle)) return Reject("Транспорт уже зареєстровано.");
        Console.WriteLine($"{vehicle.Name}: до {vehicle.Capacity} кг.");
        return true;
    }

    public bool AddOrder(Order order)
    {
        if (order.Number <= 0 || string.IsNullOrWhiteSpace(order.Description)
            || order.Weight <= 0 || order.Distance <= 0)
            return Reject("Перевірте номер, опис, вагу та відстань.");
        int id = order.Number;
        if (active.ContainsKey(id) || history.Any(r => r.Delivery.Order.Number == id)
            || !pending.TryAdd(id, order)) return Reject($"Номер {id} вже використано.");
        Console.WriteLine($"№{id} {order.Description}, {order.Weight} кг, {order.Distance} км.");
        return true;
    }

    private static decimal Price(Transport vehicle, Order order) =>
        Math.Round(vehicle.CalculateCost(order), 2, MidpointRounding.AwayFromZero);

    public void ShowPrices(int number)
    {
        if (!pending.TryGetValue(number, out var order))
        {
            Reject($"№{number} відсутнє в черзі.");
            return;
        }
        Console.WriteLine($"\nВаріанти доставки №{number}");
        var options = fleet.Values.Where(v => v.CanTake(order)).ToList();
        if (options.Count == 0) Console.WriteLine("Немає відповідного вільного транспорту.");
        foreach (var vehicle in options)
            Console.WriteLine($"{vehicle.Name}: {Price(vehicle, order):F2} грн");
    }

    public bool Assign(int number, string name)
    {
        if (!pending.TryGetValue(number, out var order)) return Reject($"№{number} відсутнє в черзі.");
        if (!fleet.TryGetValue(name, out var vehicle)) return Reject("Транспорт не знайдено.");
        if (vehicle.IsBusy) return Reject($"{name} зайнятий.");
        if (!vehicle.CanTake(order)) return Reject($"{name}: перевищено ліміт ваги або відстані.");
        var delivery = new Delivery(order, vehicle, Price(vehicle, order));
        vehicle.Reserve();
        pending.Remove(number);
        active.Add(number, delivery);
        Console.WriteLine($"Призначено №{number}: {name}.");
        return true;
    }

    public bool Deliver(int number, IPayment payment)
    {
        if (!active.TryGetValue(number, out var delivery)) return Reject($"№{number} не є активним.");
        Console.WriteLine($"Доставка №{number}");
        payment.Pay(delivery.Price);
        history.Add(new Receipt(delivery, payment.Name));
        active.Remove(number);
        delivery.Vehicle.Release();
        return true;
    }

    public void ShowActive()
    {
        Console.WriteLine("\nАктивні замовлення");
        if (active.Count == 0) Console.WriteLine("Немає активних замовлень.");
        foreach (var item in active.Values) Console.WriteLine(Describe(item));
    }

    public void ShowHistory()
    {
        Console.WriteLine("\nІсторія доставок");
        if (history.Count == 0) Console.WriteLine("Історія порожня.");
        foreach (var item in history)
            Console.WriteLine($"{Describe(item.Delivery)}, оплата: {item.PaymentType}");
    }

    private static string Describe(Delivery d) =>
        $"№{d.Order.Number} {d.Order.Description}, {d.Vehicle.Name}, {d.Price:F2} грн";

    private static bool Reject(string reason)
    {
        Console.WriteLine($"Відмова: {reason}");
        return false;
    }
}
