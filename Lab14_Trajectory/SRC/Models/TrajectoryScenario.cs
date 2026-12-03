namespace TrajectoryRepositoryLab.Models;

/// <summary>Сохранённый пользовательский сценарий движения.</summary>
public sealed record TrajectoryScenario(
    Guid Id,
    string Name,
    TrajectoryParameters Parameters,
    DateTimeOffset CreatedAtUtc);
