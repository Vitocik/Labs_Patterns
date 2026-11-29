using TrajectoryMovementLab.Models;
using TrajectoryMovementLab.Strategies;

namespace TrajectoryMovementLab.Reports;

/// <summary>Concrete Class: краткий отчёт без таблицы координат.</summary>
public sealed class SummaryTrajectoryReport : TrajectoryReportTemplate
{
    public SummaryTrajectoryReport(ITrajectoryCalculationStrategy strategy) : base(strategy) { }

    protected override void PrintHeader(TrajectoryParameters p, TrajectoryResult r) =>
        Console.WriteLine($"\n--- КРАТКИЙ ОТЧЁТ: {p.Name} ---\nАлгоритм: {r.StrategyName}");

    protected override void PrintSummary(TrajectoryResult r)
    {
        Console.WriteLine($"Время полёта: {r.FlightTime:F3} с");
        Console.WriteLine($"Максимальная высота: {r.MaximumHeight:F3} м");
        Console.WriteLine($"Дальность: {r.Range:F3} м");
        Console.WriteLine($"Рассчитано точек: {r.Points.Count}");
    }
}
