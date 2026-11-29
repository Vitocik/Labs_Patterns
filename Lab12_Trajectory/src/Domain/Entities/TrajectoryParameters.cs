namespace TrajectoryMovementLab.Domain.Entities;

/// <summary>Входные данные одного сценария движения.</summary>
public sealed record TrajectoryParameters(
    string Name,
    double StartX,
    double StartY,
    double InitialSpeed,
    double LaunchAngleDeg,
    double Gravity,
    double TimeStep,
    double WindSpeed = 0.0);
