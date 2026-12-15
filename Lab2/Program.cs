using System.Text;

Console.OutputEncoding = Encoding.UTF8;

int[][] groups =
{
    new[] { 85, 90, 72, 95, 68, 88, 79, 91, 84, 76 },
    new[] { 62, 73, 81, 95, 87, 78, 90, 74, 82, 67, 98, 86 },
    new[] { 88, 92, 75, 80, 66, 89, 94, 100, 83, 77, 61, 79, 90, 85, 96 }
};

for (int i = 0; i < groups.Length; i++)
{
    ShowStatistics($"Група {i + 1}", groups[i]);
}

ShowStatistics("Потік", groups.SelectMany(group => group).ToArray());

static void ShowStatistics(string name, int[] grades)
{
    Console.WriteLine($"{name} (студентів: {grades.Length})");
    Console.WriteLine($"Середній бал: {grades.Average():F2}");
    Console.WriteLine($"Мінімальна оцінка: {grades.Min()}");
    Console.WriteLine($"Максимальна оцінка: {grades.Max()}");
    Console.WriteLine();
}
