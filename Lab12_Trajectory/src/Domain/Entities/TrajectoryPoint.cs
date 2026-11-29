namespace TrajectoryMovementLab.Domain.Entities;

/// <summary>Координата тела в момент времени t.</summary>
public sealed record TrajectoryPoint(double Time, double X, double Y);
