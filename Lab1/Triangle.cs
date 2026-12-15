namespace Lab1;

public sealed record Triangle(double A, double B, double C)
{
    public bool Exists() => A > C - B;

    public double Perimeter() => A + B + C;

    public double Area()
    {
        double difference = C - B;
        double first = Math.Sqrt(C) * Math.Sqrt(1 + B / C + A / C);
        double second = Math.Sqrt(A - difference);
        double third = Math.Sqrt(A) * Math.Sqrt(1 + difference / A);
        double fourth = Math.Sqrt(C) * Math.Sqrt(1 + (B - A) / C);
        return (first * 0.5 * second) * (fourth * 0.5 * third);
    }

    private bool IsRight()
    {
        double x = A / C;
        double expected = Math.Sqrt((C - B) / C * (1 + B / C));
        return expected > 0 && Math.Abs(x - expected) <= 1e-12 * expected;
    }

    public string Kind()
    {
        if (A == C) return "рівносторонній";
        bool isosceles = A == B || B == C;
        if (IsRight()) return isosceles ? "прямокутний рівнобедрений" : "прямокутний";
        return isosceles ? "рівнобедрений" : "довільний";
    }
}
