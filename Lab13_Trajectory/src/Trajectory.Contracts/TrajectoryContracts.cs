namespace Trajectory.Contracts;

/// <summary>Параметры запроса к удалённому сервису расчёта движения.</summary>
public sealed record TrajectoryRequest(
    string Name,
    double StartX,
    double StartY,
    double InitialSpeed,
    double LaunchAngleDeg,
    double Gravity,
    double TimeStep,
    double WindSpeed = 0.0);

/// <summary>Одна координатная точка рассчитанной траектории.</summary>
public sealed record TrajectoryPointDto(double Time, double X, double Y);

/// <summary>Сериализуемый ответ удалённого сервиса.</summary>
public sealed record TrajectoryResponse(
    string ModelName,
    double FlightTime,
    double MaximumHeight,
    double Range,
    IReadOnlyList<TrajectoryPointDto> Points);
