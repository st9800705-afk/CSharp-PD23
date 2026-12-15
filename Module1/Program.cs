using System.Text;

namespace Module1;

internal static class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        var service = new DeliveryService();
        var card = new CardPayment();
        var cash = new CashPayment();

        service.AddTransport(new Bike("Велосипед", 10));
        service.AddTransport(new Car("Автомобіль", 400));
        service.AddTransport(new Truck("Вантажівка", 5000));
        service.ShowActive();
        service.ShowHistory();

        service.AddOrder(new Order(1, "Книги", 10, 10));
        service.AddOrder(new Order(2, "Лист", 0.1m, 12));
        service.AddOrder(new Order(3, "Верстат", 800, 25));
        service.AddOrder(new Order(4, "Квіти", 2, 3));
        service.AddOrder(new Order(5, "Великий вантаж", 5100, 4));
        service.AddOrder(new Order(6, "Тест", -1, 4));
        service.AddOrder(new Order(1, "Дублікат", 2, 2));

        service.ShowPrices(1);
        service.ShowPrices(2);
        service.ShowPrices(3);
        service.ShowPrices(5);
        service.Assign(2, "Велосипед");
        service.Assign(3, "Автомобіль");
        service.Assign(5, "Вантажівка");
        service.Assign(1, "Велосипед");
        service.Assign(1, "Автомобіль");
        service.Assign(4, "Велосипед");
        service.Assign(2, "Автомобіль");
        service.Assign(3, "Вантажівка");
        service.ShowActive();

        service.Deliver(1, card);
        service.Deliver(1, cash);
        service.Assign(4, "Велосипед");
        service.Deliver(2, cash);
        service.Deliver(3, card);
        service.Deliver(4, cash);
        service.Assign(99, "Автомобіль");
        service.Assign(5, "Мотоцикл");
        service.ShowActive();
        service.ShowHistory();
    }
}
