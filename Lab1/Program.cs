using System.Globalization;
using System.Text;

namespace Lab1;

internal static class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.WriteLine("Введіть три сторони через пробіл.");
        string[] parts = (Console.ReadLine() ?? "").Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 3 || !TrySide(parts[0], out double a)
            || !TrySide(parts[1], out double b) || !TrySide(parts[2], out double c))
        {
            Console.WriteLine("Потрібні три додатні скінченні числа.");
            return;
        }

        double[] sides = { a, b, c };
        Array.Sort(sides);
        var triangle = new Triangle(sides[0], sides[1], sides[2]);
        if (!triangle.Exists())
        {
            Console.WriteLine("Трикутник з такими сторонами не існує.");
            return;
        }

        Console.WriteLine($"Периметр: {Format(triangle.Perimeter())}");
        Console.WriteLine($"Площа: {Format(triangle.Area())}");
        Console.WriteLine($"Вид: {triangle.Kind()}");
    }

    static bool TrySide(string input, out double side) =>
        double.TryParse(input.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out side)
        && double.IsFinite(side) && side > 0;

    static string Format(double value) => double.IsFinite(value) && value > 0
        ? value.ToString("G12", CultureInfo.InvariantCulture)
        : "поза діапазоном обчислення";
}
