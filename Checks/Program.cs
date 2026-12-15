using Lab1;
using Lab4;
using Module1;

int count = 0;
void Check(bool ok, string message)
{
    if (!ok) throw new InvalidOperationException(message);
    count++;
}

var triangle = new Triangle(3, 4, 5);
Check(triangle.Exists(), "3, 4, 5");
Check(triangle.Perimeter() == 12, "Периметр");
Check(Math.Abs(triangle.Area() - 6) < 1e-10, "Площа");
Check(triangle.Kind() == "прямокутний", "Прямий кут");
Check(!new Triangle(1, 2, 3).Exists(), "Вироджений трикутник");
Check(new Triangle(2, 2, 2).Kind() == "рівносторонній", "Рівні сторони");
Check(new Triangle(2, 2, 3).Kind() == "рівнобедрений", "Дві рівні сторони");
Check(new Triangle(3, 4, 6).Kind() == "довільний", "Довільний трикутник");

var lib = new Library();
var book = new Book(1, "Місто", "В. Підмогильний");
Check(lib.AddBook(book) && !lib.AddBook(book), "Унікальність книг");
Check(lib.AddReader(1, "Артем") && !lib.AddReader(1, "Інна"), "Унікальність читачів");
Check(lib.AddReader(2, "Олена"), "Другий читач");
Check(!lib.Lend(2, 1) && !lib.Lend(1, 3), "Невідомий номер");
Check(lib.Lend(1, 1) && !lib.IsAvailable(1), "Видача");
Check(!lib.Lend(1, 2), "Повторна видача");
Check(!lib.Return(1, 2) && !lib.IsAvailable(1), "Чужа книга");
Check(lib.Return(1, 1) && lib.IsAvailable(1), "Повернення");
Check(!lib.Return(1, 1) && lib.Lend(1, 2), "Повторне використання");

var service = new DeliveryService();
var bike = new Bike("Б", 10);
var car = new Car("А", 400);
var truck = new Truck("В", 5000);
var order = new Order(1, "Тест", 10, 10);
Check(bike.CalculateCost(order) == 70, "Велосипед");
Check(car.CalculateCost(order) == 140, "Автомобіль");
Check(truck.CalculateCost(order) == 355, "Вантажівка");
Check(bike.CanTake(order) && !bike.CanTake(order with { Distance = 10.01m }), "Відстань");
foreach (var vehicle in new Transport[] { bike, car, truck })
{
    Check(vehicle.CanTake(order with { Weight = vehicle.Capacity }), "Гранична вага");
    Check(!vehicle.CanTake(order with { Weight = vehicle.Capacity + 1 }), "Перевантаження");
    Check(service.AddTransport(vehicle), "Додавання транспорту");
}
Check(service.AddOrder(order) && !service.AddOrder(order), "Повтор номера");
Check(service.AddOrder(order with { Number = 2 }), "Друге замовлення");
Check(service.Assign(1, "Б") && bike.IsBusy, "Бронювання");
Check(!service.Assign(2, "Б") && !service.Assign(1, "А"), "Подвійне призначення");
Check(service.Deliver(1, new CardPayment()) && !bike.IsBusy, "Оплата карткою");
Check(!service.Deliver(1, new CashPayment()), "Повторна оплата");
Check(service.Assign(2, "Б") && service.Deliver(2, new CashPayment()), "Оплата готівкою");
Check(service.Active.Count == 0 && service.History.Count == 2, "Історія");
Check(service.History[0].PaymentType == "картка" && service.History[1].PaymentType == "готівка", "Типи оплати");
Check(!service.AddOrder(order), "Номер з історії");
Console.WriteLine($"Пройдено перевірок: {count}");
