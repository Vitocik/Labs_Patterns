using TrajectoryMovementLab.Models;
using TrajectoryMovementLab.Strategies;

namespace TrajectoryMovementLab.Reports;

/// <summary>Concrete Class: полный отчёт со сводкой и таблицей координат.</summary>
public sealed class DetailedTrajectoryReport : TrajectoryReportTemplate
{
    public DetailedTrajectoryReport(ITrajectoryCalculationStrategy strategy) : base(strategy) { }

    protected override void PrintHeader(TrajectoryParameters p, TrajectoryResult r) =>
        Console.WriteLine($"\n--- ПОДРОБНЫЙ ОТЧЁТ: {p.Name} ---\nАлгоритм: {r.StrategyName}");

    protected override void PrintSummary(TrajectoryResult r)
    {
        Console.WriteLine($"Время: {r.FlightTime:F3} с | Высота: {r.MaximumHeight:F3} м | Дальность: {r.Range:F3} м");
    }

    protected override void PrintAdditionalInformation(TrajectoryResult r)
    {
        Console.WriteLine("   t, с |      x, м |      y, м");
        Console.WriteLine("--------+-----------+----------");
        foreach (TrajectoryPoint point in r.Points)
            Console.WriteLine($"{point.Time,7:F2} | {point.X,9:F3} | {point.Y,8:F3}");
    }
}
