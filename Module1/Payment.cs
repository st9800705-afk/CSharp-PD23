namespace Module1;

public interface IPayment
{
    string Name { get; }
    void Pay(decimal amount);
}

public sealed class CardPayment : IPayment
{
    public string Name => "картка";
    public void Pay(decimal amount) => Console.WriteLine($"Оплачено карткою: {amount:F2} грн.");
}

public sealed class CashPayment : IPayment
{
    public string Name => "готівка";
    public void Pay(decimal amount) => Console.WriteLine($"Отримано готівкою: {amount:F2} грн.");
}
