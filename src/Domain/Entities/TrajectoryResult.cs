namespace TrajectoryMovementLab.Domain.Entities;

/// <summary>Результат доменного расчёта движения.</summary>
public sealed record TrajectoryResult(
    string ModelName,
    double FlightTime,
    double MaximumHeight,
    double Range,
    IReadOnlyList<TrajectoryPoint> Points);
