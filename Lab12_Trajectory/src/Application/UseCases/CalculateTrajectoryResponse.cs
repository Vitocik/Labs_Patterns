namespace TrajectoryMovementLab.Application.UseCases;

/// <summary>DTO результата для внешнего представления.</summary>
public sealed record CalculateTrajectoryResponse(
    string ScenarioName,
    string ModelName,
    double FlightTime,
    double MaximumHeight,
    double Range,
    IReadOnlyList<TrajectoryPointResponse> Points);

public sealed record TrajectoryPointResponse(double Time, double X, double Y);
