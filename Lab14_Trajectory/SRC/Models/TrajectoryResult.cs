namespace TrajectoryRepositoryLab.Models;

/// <summary>Итоговые характеристики рассчитанного движения.</summary>
public sealed record TrajectoryResult(
    string ModelName,
    double FlightTime,
    double MaximumHeight,
    double Range,
    IReadOnlyList<TrajectoryPoint> Points);
