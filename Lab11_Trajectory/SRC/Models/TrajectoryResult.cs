namespace TrajectoryMovementLab.Models;

/// <summary>Итоговые характеристики и набор точек траектории.</summary>
public sealed record TrajectoryResult(
    string StrategyName,
    double FlightTime,
    double MaximumHeight,
    double Range,
    IReadOnlyList<TrajectoryPoint> Points);
