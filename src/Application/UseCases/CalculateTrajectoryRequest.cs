namespace TrajectoryMovementLab.Application.UseCases;

/// <summary>DTO входного запроса на расчёт траектории.</summary>
public sealed record CalculateTrajectoryRequest(
    string Name,
    double StartX,
    double StartY,
    double InitialSpeed,
    double LaunchAngleDeg,
    double Gravity,
    double TimeStep,
    double WindSpeed);
