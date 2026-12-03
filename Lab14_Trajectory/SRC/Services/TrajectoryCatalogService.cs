using TrajectoryRepositoryLab.Models;
using TrajectoryRepositoryLab.Repository;
using TrajectoryRepositoryLab.Validation;

namespace TrajectoryRepositoryLab.Services;

/// <summary>Прикладной сервис сценариев: координирует Repository и расчётную модель.</summary>
public sealed class TrajectoryCatalogService(
    ITrajectoryRepository repository,
    TrajectoryCalculator calculator)
{
    public async Task SaveScenarioAsync(TrajectoryScenario scenario, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        TrajectoryValidator.Validate(scenario.Parameters);
        await repository.SaveAsync(scenario, cancellationToken);
    }

    public Task<TrajectoryScenario?> GetScenarioAsync(Guid id, CancellationToken cancellationToken = default)
        => repository.GetByIdAsync(id, cancellationToken);

    public Task<IReadOnlyList<TrajectoryScenario>> GetAllScenariosAsync(CancellationToken cancellationToken = default)
        => repository.GetAllAsync(cancellationToken);

    public Task<bool> DeleteScenarioAsync(Guid id, CancellationToken cancellationToken = default)
        => repository.DeleteAsync(id, cancellationToken);

    public async Task<TrajectoryResult?> CalculateSavedScenarioAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var scenario = await repository.GetByIdAsync(id, cancellationToken);
        return scenario is null ? null : calculator.Calculate(scenario.Parameters);
    }
}
