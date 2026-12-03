using TrajectoryRepositoryLab.Models;

namespace TrajectoryRepositoryLab.Repository;

/// <summary>Абстракция хранилища сценариев без привязки к формату хранения.</summary>
public interface ITrajectoryRepository
{
    Task SaveAsync(TrajectoryScenario scenario, CancellationToken cancellationToken = default);
    Task<TrajectoryScenario?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TrajectoryScenario>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
