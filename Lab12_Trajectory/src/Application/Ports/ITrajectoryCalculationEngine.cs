using TrajectoryMovementLab.Domain.Entities;

namespace TrajectoryMovementLab.Application.Ports;

/// <summary>Порт приложения для получения результата расчёта от внешнего адаптера.</summary>
public interface ITrajectoryCalculationEngine
{
    TrajectoryResult Calculate(TrajectoryParameters parameters);
}
