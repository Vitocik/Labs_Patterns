namespace TrajectoryMovementLab.Models;

/// <summary>Параметры запуска тела. Угол задаётся в градусах, ветер — в м/с.</summary>
public sealed record TrajectoryParameters(
    string Name,
    double StartX,
    double StartY,
    double InitialSpeed,
    double LaunchAngleDeg,
    double Gravity,
    double TimeStep,
    double WindSpeed = 0.0);
