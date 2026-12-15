namespace Module1;

public abstract class Transport
{
    public string Name { get; }
    public decimal Capacity { get; }
    public bool IsBusy { get; private set; }

    protected Transport(string name, decimal capacity)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (capacity <= 0) throw new ArgumentOutOfRangeException(nameof(capacity));
        Name = name;
        Capacity = capacity;
    }

    internal void Reserve() => IsBusy = true;
    internal void Release() => IsBusy = false;
    public virtual bool CanTake(Order order) => !IsBusy && order.Weight <= Capacity;
    public abstract decimal CalculateCost(Order order);
}

public sealed class Bike : Transport
{
    public Bike(string name, decimal capacity) : base(name, capacity) { }
    public override bool CanTake(Order order) => base.CanTake(order) && order.Distance <= 10;
    public override decimal CalculateCost(Order order) => 20 + 5 * order.Distance;
}

public sealed class Car : Transport
{
    public Car(string name, decimal capacity) : base(name, capacity) { }
    public override decimal CalculateCost(Order order) => 50 + 8 * order.Distance + order.Weight;
}

public sealed class Truck : Transport
{
    public Truck(string name, decimal capacity) : base(name, capacity) { }
    public override decimal CalculateCost(Order order) => 200 + 15 * order.Distance + 0.5m * order.Weight;
}
