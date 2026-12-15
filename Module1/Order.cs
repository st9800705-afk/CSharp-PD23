namespace Module1;

public sealed record Order(int Number, string Description, decimal Weight, decimal Distance);
public sealed record Delivery(Order Order, Transport Vehicle, decimal Price);
public sealed record Receipt(Delivery Delivery, string PaymentType);
